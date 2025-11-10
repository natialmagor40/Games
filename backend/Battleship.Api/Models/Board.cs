namespace Battleship.Api.Models;

public class Board
{
	public const int DefaultSize = 10;
	public int Size { get; init; } = DefaultSize;
	public List<Ship> Ships { get; set; } = new();
	public HashSet<Position> Shots { get; set; } = new();

	public bool AllShipsSunk => Ships.All(s => s.IsSunk);

	public bool IsInside(Position p) => p.Row >= 0 && p.Col >= 0 && p.Row < Size && p.Col < Size;

	public bool IsOccupied(Position p) => Ships.Any(s => s.Positions.Contains(p));
}


