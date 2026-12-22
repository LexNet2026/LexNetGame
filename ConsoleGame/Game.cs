namespace ConsoleGame;

internal class Game
{
    private Map _map = null!;
    private Player _player = null!;

    public Game()
    {
    }

    internal void Run()
    {
        Init();
        Play();
    }

    private void Play()
    {
        bool gameInProgress = true;

        do
        {
            //Drawmap
             DrawMap();

            //GetCommand

            //Act

            //Drawmap

            //EnemyAction

            //Drawmap

        }
        while (gameInProgress);
    }

    private void DrawMap()
    {
        Console.Clear();

        for (int y = 0; y < _map.Height; y++)
        {
            for (int x = 0; x < _map.Width; x++)
            {
                Cell cell = _map.GetCell();
            }
        }
    }

    private void Init()
    {
        _map = new Map(height: 10, width: 10);
        _player = new Player();
    }
}