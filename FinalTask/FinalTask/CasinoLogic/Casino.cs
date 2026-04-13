using FinalTask.Games;
using FinalTask.Interfaces;
using FinalTask.Profiles;
using FinalTask.Services;

namespace FinalTask.CasinoLogic;

public class Casino : IGame
{
    private const string ProfileFileName = "player-profile.txt";
    private const long DefaultStartingBank = 1000;

    private readonly ISaveLoadService<string> _saveLoadService;
    private readonly Dictionary<int, CasinoGameBase> _games;
    private PlayerProfile? _playerProfile;
    private CasinoGameBase? _selectedGame;
    private long _currentBet;

    public Casino(string saveDirectoryPath)
    {
        if (string.IsNullOrWhiteSpace(saveDirectoryPath))
        {
            throw new ArgumentException("The save directory path cannot be null or empty.", nameof(saveDirectoryPath));
        }

        _saveLoadService = new FileSystemSaveLoadService(saveDirectoryPath);

        BlackJackGame blackJackGame = new(36);
        DiceGame diceGame = new(2, 1, 6);

        SubscribeToGame(blackJackGame);
        SubscribeToGame(diceGame);

        _games = new Dictionary<int, CasinoGameBase>
        {
            [1] = blackJackGame,
            [2] = diceGame
        };
    }

    public void StartGame()
    {
        Console.WriteLine("Welcome to Final Task Casino!");

        LoadOrCreateProfile();
        NormalizeOverflowedBank();

        _selectedGame = SelectGame();

        if (_playerProfile!.Bank <= 0)
        {
            Console.WriteLine("No money? Kicked!");
            FinishGame();
            return;
        }

        Console.WriteLine($"Your current bank: {_playerProfile.Bank}");
        _currentBet = ReadBet();

        _selectedGame.PlayGame();

        FinishGame();
    }

    private void CreateProfile()
    {
        Console.WriteLine("No profile was found. Let's create one.");
        Console.Write("Enter your player name: ");
        string playerName = ReadRequiredString();

        _playerProfile = new PlayerProfile(playerName, DefaultStartingBank);
        Console.WriteLine($"Profile created. Starting bank: {_playerProfile.Bank}");
    }

    private void FinishGame()
    {
        Console.WriteLine("Thanks for playing. See you next time!");
        SaveProfile();
        Console.WriteLine("Profile saved.");
    }

    private void HandleDraw()
    {
        Console.WriteLine("Result: Draw.");
        Console.WriteLine($"Your bank stays the same: {_playerProfile!.Bank}");
    }

    private void HandleLoss()
    {
        _playerProfile!.Bank -= _currentBet;

        Console.WriteLine($"Result: You lose {_currentBet}.");
        Console.WriteLine($"Your current bank: {_playerProfile.Bank}");
    }

    private void HandleWin()
    {
        long updatedBank = _playerProfile!.Bank + _currentBet;

        if (updatedBank > int.MaxValue)
        {
            long remainder = updatedBank - int.MaxValue;
            _playerProfile.Bank = int.MaxValue;

            Console.WriteLine($"Result: You win {_currentBet}.");
            Console.WriteLine(
                $"You bankrupted the casino. A new casino will be built here. Remainder: {remainder}.");
            Console.WriteLine($"Your current bank: {_playerProfile.Bank}");
            return;
        }

        _playerProfile.Bank = updatedBank;
        Console.WriteLine($"Result: You win {_currentBet}.");
        Console.WriteLine($"Your current bank: {_playerProfile.Bank}");
    }

    private void LoadOrCreateProfile()
    {
        try
        {
            string rawProfileData = _saveLoadService.LoadData(ProfileFileName);
            _playerProfile = PlayerProfileSerializer.Deserialize(rawProfileData);
            Console.WriteLine($"Profile loaded. Welcome back, {_playerProfile.Name}!");
        }
        catch (FileNotFoundException)
        {
            CreateProfile();
        }
        catch (InvalidDataException)
        {
            Console.WriteLine("The save file is corrupted. A new profile will be created.");
            CreateProfile();
        }
    }

    private void NormalizeOverflowedBank()
    {
        if (_playerProfile is null || _playerProfile.Bank <= int.MaxValue)
        {
            return;
        }

        _playerProfile.Bank /= 2;
        Console.WriteLine("You wasted half of your bank money in casino\u2019s bar");
        Console.WriteLine($"Your current bank after the bar bill: {_playerProfile.Bank}");
    }

    private long ReadBet()
    {
        while (true)
        {
            Console.Write("Place your bet: ");
            string? userInput = Console.ReadLine();

            if (!long.TryParse(userInput, out long betValue))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            if (betValue <= 0)
            {
                Console.WriteLine("The bet must be greater than zero.");
                continue;
            }

            if (betValue > _playerProfile!.Bank)
            {
                Console.WriteLine("The bet cannot be greater than your bank.");
                continue;
            }

            return betValue;
        }
    }

    private string ReadRequiredString()
    {
        while (true)
        {
            string? userInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(userInput))
            {
                return userInput.Trim();
            }

            Console.Write("Please enter a non-empty value: ");
        }
    }

    private void SaveProfile()
    {
        if (_playerProfile is null)
        {
            return;
        }

        string serializedProfile = PlayerProfileSerializer.Serialize(_playerProfile);
        _saveLoadService.SaveData(serializedProfile, ProfileFileName);
    }

    private CasinoGameBase SelectGame()
    {
        Console.WriteLine("Choose a game:");
        Console.WriteLine("1 - Blackjack");
        Console.WriteLine("2 - Dice");

        while (true)
        {
            Console.Write("Your choice: ");
            string? userInput = Console.ReadLine();

            if (int.TryParse(userInput, out int gameChoice) && _games.TryGetValue(gameChoice, out CasinoGameBase? selectedGame))
            {
                Console.WriteLine($"You selected: {(gameChoice == 1 ? "Blackjack" : "Dice")}");
                return selectedGame;
            }

            Console.WriteLine("Please enter 1 for Blackjack or 2 for Dice.");
        }
    }

    private void SubscribeToGame(CasinoGameBase game)
    {
        game.OnWin += HandleWin;
        game.OnLoose += HandleLoss;
        game.OnDraw += HandleDraw;
    }
}
