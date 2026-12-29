using ConsoleGame.Extensions;
using LimitedList;

namespace ConsoleGame;

internal class Program
{
    static void Main(string[] args)
    {
        var li = new List<int>();
        var li2 = new List<Creature>();
        var li3 = new LimitedList<Creature>(5);

        foreach ( var item in li3)
        {
            //..
        }

        foreach ( var item in li2)
        {
            //..
        }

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
