namespace Task4;

public static class MoveNames
{
    public static readonly string[] Zodiac =
    [
        "Aries", "Taurus", "Gemini", "Cancer", "Leo", "Virgo",
        "Libra", "Scorpio", "Sagittarius", "Capricorn", "Aquarius", "Pisces"
    ];

    public static readonly string[] Stars =
    [
        "Andromeda", "Aquila", "Auriga", "Bootes", "Carina", "Cassiopeia", "Centaurus", "Cepheus", "Cetus",
        "Columba", "Corvus", "Crux", "Cygnus", "Delphinus", "Dorado", "Draco", "Eridanus", "Fornax", "Grus",
        "Hercules", "Hydra", "Lacerta", "Lepus", "Lynx", "Lyra", "Monoceros", "Ophiuchus", "Orion", "Pavo",
        "Pegasus", "Perseus", "Phoenix", "Puppis", "Sagitta", "Scutum", "Serpens", "Tucana", "Ursa Major",
        "Ursa Minor", "Vela", "Volans", "Vulpecula",
        "Sirius", "Vega", "Rigel", "Betelgeuse", "Altair", "Antares", "Arcturus", "Aldebaran", "Polaris",
        "Spica", "Deneb", "Regulus", "Capella", "Procyon", "Canopus", "Bellatrix", "Mira", "Castor", "Pollux",
        "Algol", "Achernar", "Fomalhaut", "Mizar", "Alcor", "Alnitak", "Alnilam", "Mintaka", "Saiph",
        "Electra", "Maia", "Merope", "Atlas", "Alcyone", "Thuban", "Kochab", "Alphard", "Alpheratz", "Mirach",
        "Almach", "Rasalhague", "Denebola", "Izar", "Albireo", "Shaula", "Adhara"
    ];

    public static readonly string[] Pool = [.. Zodiac, .. Stars];

    public static string Next(IEnumerable<string> taken)
    {
        var used = new HashSet<string>(taken.Select(t => t.Trim()), StringComparer.OrdinalIgnoreCase);
        string[] Free(IEnumerable<string> names) => names.Where(n => !used.Contains(n)).ToArray();

        var free = Free(Zodiac);
        if (free.Length == 0)
            free = Free(Stars);
        for (var i = 2; free.Length == 0; i++)
            free = Free(Pool.Select(n => $"{n} {i}"));

        return free[Random.Shared.Next(free.Length)];
    }
}
