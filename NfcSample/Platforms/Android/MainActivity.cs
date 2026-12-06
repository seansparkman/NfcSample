using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Nfc;
using Android.OS;
using System.Text;

namespace NfcSample;

// The intent filter opens the app when a tag written by it is tapped while the app isn't reading
[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
[IntentFilter([NfcAdapter.ActionNdefDiscovered], Categories = [Intent.CategoryDefault], DataMimeType = ProfileTag.MimeType)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        HandleTagIntent(Intent);
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        HandleTagIntent(intent);
    }

    private static void HandleTagIntent(Intent? intent)
    {
        if (intent?.Action != NfcAdapter.ActionNdefDiscovered)
            return;

#pragma warning disable CA1422 // The typed overload needs API 33; this one works on every version
        var messages = intent.GetParcelableArrayExtra(NfcAdapter.ExtraNdefMessages);
#pragma warning restore CA1422

        foreach (var message in messages?.OfType<NdefMessage>() ?? [])
        {
            foreach (var record in message.GetRecords() ?? [])
            {
                if (record.ToMimeType() != ProfileTag.MimeType || record.GetPayload() is not { } payload)
                    continue;

                if (ProfileTag.TryReadProfileId(Encoding.UTF8.GetString(payload), out var id))
                {
                    LaunchedProfile.Request(id);
                    return;
                }
            }
        }
    }
}
