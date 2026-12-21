namespace Task4;

public static class MoveNames
{
    public static readonly string[] Pool =
    [
        "Osiris", "Anubis", "Ra", "Isis", "Horus", "Thoth", "Bastet", "Sekhmet",
        "Zeus", "Athena", "Apollo", "Ares", "Hermes", "Poseidon", "Hades", "Artemis",
        "Odin", "Thor", "Loki", "Freya", "Tyr", "Heimdall", "Fenrir",
        "Fire", "Water", "Earth", "Air", "Lightning", "Ice", "Storm", "Lava", "Shadow", "Light",
        "Dragon", "Phoenix", "Griffin", "Kraken", "Hydra", "Basilisk", "Minotaur", "Chimera",
        "Unicorn", "Golem", "Wyvern", "Sphinx", "Cerberus", "Leviathan", "Pegasus", "Banshee",
        "Mercury", "Venus", "Mars", "Jupiter", "Saturn", "Neptune", "Pluto", "Titan", "Europa",
        "Comet", "Nebula", "Quasar", "Pulsar", "Eclipse", "Meteor", "Nova", "Supernova",
        "Borg", "Cyborg", "Robot", "Ninja", "Samurai", "Pirate", "Wizard", "Knight", "Viking",
        "Tiger", "Wolf", "Cobra", "Falcon", "Shark", "Bear", "Scorpion", "Eagle", "Panther",
        "Volcano", "Tornado", "Tsunami", "Avalanche", "Glacier", "Desert", "Jungle",
        "Sword", "Shield", "Hammer", "Arrow", "Spear", "Axe", "Dagger",
        "Diamond", "Emerald", "Ruby", "Obsidian", "Crystal", "Iron", "Gold"
    ];

    public static string Next(IEnumerable<string> taken)
    {
        var used = new HashSet<string>(taken.Select(t => t.Trim()), StringComparer.OrdinalIgnoreCase);
        for (var round = 1; ; round++)
        {
            var free = Pool.Select(n => round == 1 ? n : $"{n} {round}").Where(n => !used.Contains(n)).ToArray();
            if (free.Length > 0)
                return free[Random.Shared.Next(free.Length)];
        }
    }
}
