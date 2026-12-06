namespace NfcSample;

public static class ProfileService
{
    private static readonly List<Profile> Profiles =
    [
        new(1, "Yoda", "yoda.png"),
        new(2, "Ahsoka Tano", "ahsoka.png"),
        new(3, "Obi-Wan Kenobi", "obi_wan.png"),
        new(4, "Luminara Unduli", "luminara.png"),
        new(5, "Anakin Skywalker", "anakin.png"),
        new(6, "Aayla Secura", "aayla.png"),
    ];

    public static IReadOnlyList<Profile> GetProfiles() => Profiles;

    public static Profile? Get(int id) => Profiles.FirstOrDefault(p => p.Id == id);
}
