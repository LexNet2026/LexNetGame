using ConsoleGame.Extensions;
using ConsoleGame.UI;

namespace ConsoleGame;

internal class Game
{
    private Map _map = null!;
    private Creature _player = null!;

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
            GetCommand();

            //Act

            //Drawmap

            //EnemyAction

            //Drawmap

           // Console.ReadLine();

        }
        while (gameInProgress);
    }

    private void GetCommand()
    {
        ConsoleKey keyPressed = ConsoleUI.GetKey();

        switch (keyPressed)
        {
            case ConsoleKey.UpArrow:
                Move(Direction.North);
                break;
            case ConsoleKey.DownArrow:
                Move(Direction.South);
                break;
            case ConsoleKey.LeftArrow:
                Move(Direction.West);
                break;
            case ConsoleKey.RightArrow:
                Move(Direction.East);
                break;
           
        }
    }

    private void Move(Position movement)
    {
        //int x = 1;
        //int y = 1;
        //int res = x + y;

        //var r = new Position( _player.Cell.Position.X + movement.X, _player.Cell.Position.Y + movement.Y );
        Position newPosition = _player.Cell.Position + movement;
        Cell? newCell = _map.GetCell(newPosition);
        if (newCell is not null) 
            _player.Cell = newCell;

    }

    private void DrawMap()
    {
        Console.Clear();

        for (int y = 0; y < _map.Height; y++)
        {
            for (int x = 0; x < _map.Width; x++)
            {
               
                Cell? cell = _map.GetCell(y, x);
                ArgumentNullException.ThrowIfNull(cell, nameof(cell));

                IDrawable drawable = _map.Creatures.CreatureAt(cell);

                Console.ForegroundColor = drawable.Color;
                Console.Write(drawable.Symbol);
            }

            Console.WriteLine();
        }

        Console.ResetColor();
    }

    private void Init()
    {
        _map = new Map(height: 10, width: 10);
        Cell? playerCell = _map.GetCell(0, 0);
        _player = new Player(playerCell!);
        _map.Creatures.Add(_player);
    }
}