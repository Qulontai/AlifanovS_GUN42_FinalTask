using System.Text;
using FinalTask.CasinoLogic;

namespace FinalTask;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string saveDirectoryPath = Path.Combine(AppContext.BaseDirectory, "Saves");

        try
        {
            Casino casino = new(saveDirectoryPath);
            casino.StartGame();
        }
        catch (Exception exception)
        {
            Console.WriteLine($"A fatal error has occurred: {exception.Message}");
        }
    }
}
