namespace FinalTask.Exceptions;

public class WrongDiceNumberException : Exception
{
    public WrongDiceNumberException(int actualNumber, int minimumValue, int maximumValue)
        : base($"Wrong dice number: {actualNumber}. Valid range is from {minimumValue} to {maximumValue}.")
    {
        ActualNumber = actualNumber;
        MinimumValue = minimumValue;
        MaximumValue = maximumValue;
    }

    public int ActualNumber { get; }

    public int MinimumValue { get; }

    public int MaximumValue { get; }
}
