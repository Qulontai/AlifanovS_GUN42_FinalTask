namespace FinalTask.Games;

public abstract class CasinoGameBase
{
    public event Action? OnWin;

    public event Action? OnLoose;

    public event Action? OnDraw;

    public abstract void PlayGame();

    protected abstract void FactoryMethod();

    protected string LastRoundDetails { get; set; } = string.Empty;

    protected void OnWinInvoke()
    {
        OnWin?.Invoke();
    }

    protected void OnLooseInvoke()
    {
        OnLoose?.Invoke();
    }

    protected void OnDrawInvoke()
    {
        OnDraw?.Invoke();
    }

    protected void PrintGameResult()
    {
        if (!string.IsNullOrWhiteSpace(LastRoundDetails))
        {
            Console.WriteLine(LastRoundDetails);
        }
    }
}
