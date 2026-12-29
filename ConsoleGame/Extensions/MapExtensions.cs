using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleGame.Extensions;

internal static class MapExtensions
{
    public static IDrawable CreatureAt(this IEnumerable<Creature> creatures, Cell cell)
    {
        ArgumentNullException.ThrowIfNull(cell);
        IDrawable result = cell;

        foreach (Creature creature in creatures)
        {
            if (creature.Cell == result)
            {
                result = creature;
                break;
            }
        }

        return result;
    }

    public static void Demo<T>(this IEnumerable<T> demos)
    {
       foreach (T t in demos)
        {

        }
    }
}
