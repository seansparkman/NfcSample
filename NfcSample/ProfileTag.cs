using Plugin.NFC;
using Plugin.NFC.Utils;

namespace NfcSample;

/// <summary>
/// What the app writes to a tag: one NDEF MIME record whose payload is "ProfileId=3".
/// The custom MIME type lets Android open the app when a written tag is tapped.
/// </summary>
public static class ProfileTag
{
    public const string MimeType = "application/vnd.seansparkman.nfcsample";

    private const string Prefix = "ProfileId=";

    public static NFCNdefRecord CreateRecord(Profile profile) => new()
    {
        TypeFormat = NFCNdefTypeFormat.Mime,
        MimeType = MimeType,
        Payload = NFCUtils.EncodeToByteArray(Prefix + profile.Id),
    };

    public static bool TryReadProfileId(string? payload, out int id)
    {
        id = 0;
        return payload is not null
            && payload.StartsWith(Prefix, StringComparison.Ordinal)
            && int.TryParse(payload.AsSpan(Prefix.Length), out id);
    }
}
