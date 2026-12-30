using ConsoleGame.Abstractions;
using ConsoleGame.Characters;
using ConsoleGame.GameWorld;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleGame.Extensions;

internal static class MapExtensions
{
    public static IDrawable? CreatureAt<T>(this IEnumerable<T> creatures, Cell cell) where T : Creature
    {
        ArgumentNullException.ThrowIfNull(cell);
        //IDrawable? result = null;

        //foreach (T creature in creatures)
        //{
        //    if (creature.Cell == cell)
        //    {
        //        result = creature;
        //        break;
        //    }
        //}

        //return result;
        //cell = null!;
        return creatures.FirstOrDefault(c => c.Cell == cell);
    }

    public static void Demo<T>(this IEnumerable<T> demos)
    {
       foreach (T t in demos)
        {

        }
    }
}
