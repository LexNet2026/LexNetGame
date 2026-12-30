using ConsoleGame.Abstractions;
using ConsoleGame.Characters;
using ConsoleGame.Extensions;
using ConsoleGame.GameWorld;
using ConsoleGame.UI;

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
            case ConsoleKey.P:
                PickUp();
                break;
           
        }
    }

    private void PickUp()
    {
        if (_player.BackPack.IsFull)
        {
            Console.WriteLine("Backpack is full");
            return;
        }

        var items = _player.Cell.Items;
        Item? item = items.FirstOrDefault();

        if (item is null) return;

        if (_player.BackPack.Add(item))
        {
            Console.WriteLine($"Player pickup the {item}");
            items.Remove(item);
        }
    }

    private void Move(Position movement)
    {
        Position newPosition = _player.Cell.Position + movement;
        Cell? newCell = _map.GetCell(newPosition);
        if (newCell is not null) 
            _player.Cell = newCell;

    }

    private void DrawMap()
    {

        ConsoleUI.Draw(_map);

       
    }

    private void Init()
    {
        //ToDo: Read from config
        _map = new Map(height: 10, width: 10);
        Cell? playerCell = _map.GetCell(0, 0);
        _player = new Player(playerCell!);
        _map.Creatures.Add(_player);

        //ToDo: Random placement
        _map.GetCell(2, 6)?.Items.Add(Item.Coin());
        _map.GetCell(2, 6)?.Items.Add(Item.Stone());
        _map.GetCell(5, 2)?.Items.Add(Item.Coin());
        _map.GetCell(4, 4)?.Items.Add(Item.Stone());
    }
}