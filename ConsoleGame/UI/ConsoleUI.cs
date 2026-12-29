using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleGame.UI;

internal static class ConsoleUI
{
    internal static ConsoleKey GetKey() => Console.ReadKey(intercept: true).Key;

}
