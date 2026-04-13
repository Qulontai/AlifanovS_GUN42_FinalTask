using FinalTask.DiceRolls;

namespace FinalTask.Games;

public class DiceGame : CasinoGameBase
{
    private readonly int _diceCount;
    private readonly int _minimumValue;
    private readonly int _maximumValue;
    private readonly List<Dice> _diceCollection;

    public DiceGame(int diceCount, int minimumValue, int maximumValue)
    {
        if (diceCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(diceCount), "The dice count must be greater than zero.");
        }

        _diceCount = diceCount;
        _minimumValue = minimumValue;
        _maximumValue = maximumValue;
        _diceCollection = new List<Dice>(_diceCount);

        FactoryMethod();
    }

    public override void PlayGame()
    {
        List<int> playerRolls = RollDice();
        List<int> computerRolls = RollDice();

        int playerTotal = playerRolls.Sum();
        int computerTotal = computerRolls.Sum();

        LastRoundDetails = string.Join(
            Environment.NewLine,
            "Dice round:",
            $"Player rolls: {string.Join(", ", playerRolls)}",
            $"Player total: {playerTotal}",
            $"Computer rolls: {string.Join(", ", computerRolls)}",
            $"Computer total: {computerTotal}");

        PrintGameResult();

        if (playerTotal > computerTotal)
        {
            OnWinInvoke();
            return;
        }

        if (playerTotal < computerTotal)
        {
            OnLooseInvoke();
            return;
        }

        OnDrawInvoke();
    }

    protected override void FactoryMethod()
    {
        _diceCollection.Clear();

        for (int index = 0; index < _diceCount; index++)
        {
            _diceCollection.Add(new Dice(_minimumValue, _maximumValue));
        }
    }

    private List<int> RollDice()
    {
        List<int> rolls = new(_diceCollection.Count);

        foreach (Dice dice in _diceCollection)
        {
            rolls.Add(dice.Number);
        }

        return rolls;
    }
}
