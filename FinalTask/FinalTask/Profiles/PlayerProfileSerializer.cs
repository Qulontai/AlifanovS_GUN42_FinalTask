using System.Text.Json;

namespace FinalTask.Profiles;

public static class PlayerProfileSerializer
{
    public static string Serialize(PlayerProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        return JsonSerializer.Serialize(profile, new JsonSerializerOptions
        {
            WriteIndented = true
        });
    }

    public static PlayerProfile Deserialize(string rawData)
    {
        if (string.IsNullOrWhiteSpace(rawData))
        {
            throw new InvalidDataException("The save file is empty.");
        }

        PlayerProfile? profile = JsonSerializer.Deserialize<PlayerProfile>(rawData);

        if (profile is null || string.IsNullOrWhiteSpace(profile.Name))
        {
            throw new InvalidDataException("The save file contains invalid player profile data.");
        }

        if (profile.Bank < 0)
        {
            profile.Bank = 0;
        }

        return profile;
    }
}
