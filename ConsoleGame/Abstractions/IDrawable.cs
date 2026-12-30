namespace ConsoleGame.Abstractions;

internal interface IDrawable
{
    ConsoleColor Color { get; }
    string Symbol { get; }
}