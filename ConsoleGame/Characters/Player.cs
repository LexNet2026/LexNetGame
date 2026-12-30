using ConsoleGame.GameWorld;

namespace ConsoleGame.Characters;

internal class Player : Creature
{
    public Player(Cell cell) : base(cell, "P ")
    {
        Color = ConsoleColor.White;
    }
}

