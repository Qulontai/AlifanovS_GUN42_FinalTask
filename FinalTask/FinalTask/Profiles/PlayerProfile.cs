namespace FinalTask.Profiles;

public class PlayerProfile
{
    public PlayerProfile()
    {
        Name = string.Empty;
    }

    public PlayerProfile(string name, long bank)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("The player name cannot be null or empty.", nameof(name));
        }

        if (bank < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bank), "The bank cannot be negative.");
        }

        Name = name;
        Bank = bank;
    }

    public string Name { get; set; }

    public long Bank { get; set; }
}
