namespace ConsoleGame;

internal class Program
{
    static void Main(string[] args)
    {
        var game = new Game();
        game.Run();

        Console.WriteLine("Game Over!");
    }
}
