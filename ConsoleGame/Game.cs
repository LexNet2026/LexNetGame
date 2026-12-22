namespace ConsoleGame;

internal class Game
{
    private Map _map = null!;

    public Game()
    {
    }

    internal void Run()
    {
        Init();
    }

    private void Init()
    {
        _map = new Map(height: 10, width: 10);
    }
}