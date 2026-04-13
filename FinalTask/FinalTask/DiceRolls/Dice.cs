using FinalTask.Exceptions;

namespace FinalTask.DiceRolls;

public readonly struct Dice
{
    private readonly int _min;
    private readonly int _max;

    public Dice(int min, int max)
    {
        if (min < 1)
        {
            throw new WrongDiceNumberException(min, 1, int.MaxValue);
        }

        if (max < 1)
        {
            throw new WrongDiceNumberException(max, 1, int.MaxValue);
        }

        if (max < min)
        {
            throw new ArgumentException("The maximum dice number cannot be less than the minimum dice number.");
        }

        _min = min;
        _max = max;
    }

    public int Number => (int)Random.Shared.NextInt64(_min, (long)_max + 1);
}
