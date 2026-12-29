using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleGame;

internal struct Position
{
    public int Y { get; }
    public int X { get; }
    public Position(int y, int x)
    {
        Y = y;
        X = x;
    }
}
