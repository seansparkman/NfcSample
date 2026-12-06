using Plugin.NFC;

namespace NfcSample;

public partial class MainPage : ContentPage
{
    private readonly INFC _nfc;
    private Profile? _selected;

    public MainPage(INFC nfc)
    {
        InitializeComponent();
        _nfc = nfc;
        ProfileList.ItemsSource = ProfileService.GetProfiles();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _nfc.OnMessageReceived += OnMessageReceived;
        _nfc.OnTagDiscovered += OnTagDiscovered;
        _nfc.OnMessagePublished += OnMessagePublished;
        _nfc.OniOSReadingSessionCancelled += OnSessionCancelled;
        LaunchedProfile.Requested += ShowProfile;

        // A tag may have launched the app before this page was on screen (Android)
        if (LaunchedProfile.TakePending() is int id)
            ShowProfile(id);
    }

    protected override void OnDisappearing()
    {
        StopNfc();

        _nfc.OnMessageReceived -= OnMessageReceived;
        _nfc.OnTagDiscovered -= OnTagDiscovered;
        _nfc.OnMessagePublished -= OnMessagePublished;
        _nfc.OniOSReadingSessionCancelled -= OnSessionCancelled;
        LaunchedProfile.Requested -= ShowProfile;

        base.OnDisappearing();
    }

    private void OnProfileSelected(object? sender, SelectionChangedEventArgs e)
    {
        _selected = e.CurrentSelection.FirstOrDefault() as Profile;
        WriteButton.IsEnabled = _selected is not null;
    }

    // Reading and writing are started from a button, because on iOS
    // the NFC session has to come from a user action
    private void OnReadClicked(object? sender, EventArgs e)
    {
        if (!NfcReady())
            return;

        StopNfc();
        _nfc.StartListening();
        ShowStatus("Hold the top of your phone near a tag.");
    }

    private void OnWriteClicked(object? sender, EventArgs e)
    {
        if (_selected is null || !NfcReady())
            return;

        if (!_nfc.IsWritingTagSupported)
        {
            ShowStatus("This device can read tags but can't write them.");
            return;
        }

        StopNfc();

        // On Android a tag is only seen while listening. On iOS, StartPublishing opens its own session.
        if (DeviceInfo.Platform == DevicePlatform.Android)
            _nfc.StartListening();

        _nfc.StartPublishing();
        ShowStatus($"Hold your phone near a tag to write {_selected.Name}.");
    }

    private void OnMessageReceived(ITagInfo tagInfo)
    {
        var payload = tagInfo.IsEmpty
            ? null
            : tagInfo.Records.FirstOrDefault(r => r.TypeFormat == NFCNdefTypeFormat.Mime && r.MimeType == ProfileTag.MimeType)?.Message;

        MainThread.BeginInvokeOnMainThread(() =>
        {
            StopNfc();

            if (ProfileTag.TryReadProfileId(payload, out var id))
                ShowProfile(id);
            else if (tagInfo.IsEmpty)
                ShowStatus("That tag is empty. Choose a profile and write it to the tag.");
            else
                ShowStatus("That tag wasn't written by this app.");
        });
    }

    private void OnTagDiscovered(ITagInfo tagInfo, bool format)
    {
        if (_selected is null)
            return;

        if (!tagInfo.IsWritable)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                StopNfc();
                ShowStatus("That tag is read-only.");
            });
            return;
        }

        try
        {
            tagInfo.Records = [ProfileTag.CreateRecord(_selected)];
            _nfc.PublishMessage(tagInfo);
        }
        catch (Exception ex)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                StopNfc();
                ShowStatus($"Couldn't write the tag: {ex.Message}");
            });
        }
    }

    private void OnMessagePublished(ITagInfo tagInfo)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            StopNfc();
            ShowStatus($"Wrote {_selected?.Name} to the tag.");
        });
    }

    private void OnSessionCancelled(object? sender, EventArgs e) =>
        MainThread.BeginInvokeOnMainThread(() => ShowStatus("Scanning cancelled."));

    private void ShowProfile(int id)
    {
        var profile = ProfileService.Get(id);
        if (profile is null)
        {
            ShowStatus($"The tag has profile {id}, which this app doesn't know.");
            return;
        }

        ProfileName.Text = profile.Name;
        ProfilePicture.Source = profile.Image;
        SemanticProperties.SetDescription(ProfilePicture, profile.Name);
        ShowStatus($"Read {profile.Name} from the tag.");
    }

    private bool NfcReady()
    {
        if (!CrossNFC.IsSupported || !_nfc.IsAvailable)
        {
            ShowStatus("This device doesn't have NFC.");
            return false;
        }

        if (!_nfc.IsEnabled)
        {
            ShowStatus("NFC is turned off. Turn it on in Settings, then try again.");
            return false;
        }

        return true;
    }

    private void StopNfc()
    {
        _nfc.StopPublishing();
        _nfc.StopListening();
    }

    private void ShowStatus(string message)
    {
        StatusLabel.Text = message;
        StatusLabel.IsVisible = true;
        SemanticScreenReader.Default.Announce(message);
    }
}
