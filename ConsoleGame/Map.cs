namespace ConsoleGame;

internal class Map
{
    private Cell[,] _cells;
    public int Height { get; }
    public int Width { get; }

    public Map(int height, int width)
    {
        Height = height;
        Width = width;

        _cells = new Cell[height, width];
    }

    internal Cell GetCell()
    {
       
    }
}