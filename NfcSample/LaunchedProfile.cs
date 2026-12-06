namespace NfcSample;

/// <summary>
/// Hands a profile from a tag that launched the app (Android) to the page.
/// The tag can arrive before the page is on screen, so the id is kept until the page asks for it.
/// </summary>
public static class LaunchedProfile
{
    private static int? _pending;

    public static event Action<int>? Requested;

    public static void Request(int id)
    {
        if (Requested is { } handler)
            handler(id);
        else
            _pending = id;
    }

    public static int? TakePending()
    {
        var id = _pending;
        _pending = null;
        return id;
    }
}
