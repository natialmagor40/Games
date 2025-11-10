namespace Battleship.Api.Models;

public class Ship
{
	public string Name { get; set; } = "";
	public int Size { get; set; }
	public List<Position> Positions { get; set; } = new();
	public HashSet<Position> Hits { get; set; } = new();

	public bool IsSunk => Hits.Count >= Size;
}


