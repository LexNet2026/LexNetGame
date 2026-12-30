using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleGame.GameWorld;

internal class Direction
{
    public static Position North => new (y: -1, x: 0);
    public static Position South => new (1, 0);
    public static Position West => new Position(0, -1);
    public static Position East => new Position(0, 1);
}
