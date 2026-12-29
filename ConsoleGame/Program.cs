using ConsoleGame.Extensions;

namespace ConsoleGame;

internal class Program
{
    static void Main(string[] args)
    {
        var li = new List<int>();
        var li2 = new List<Creature>();

        li.Demo();

        var arr = new int[4];

        arr.Demo();

        string str = "adsfafasfsfas";

        str.Demo();

        var game = new Game();
        game.Run();

        Console.WriteLine("Game Over!");
    }
}
