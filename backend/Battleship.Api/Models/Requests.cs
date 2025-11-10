namespace Battleship.Api.Models;

public class ShipPlacementRequest
{
	public string Name { get; set; } = "";
	public int Size { get; set; }
	public Position Start { get; set; }
	public Orientation Orientation { get; set; }
}

public class OperationResult
{
	public bool Success { get; set; }
	public string? Error { get; set; }
	public bool RepeatTurn { get; set; }

	public static OperationResult Ok(bool repeat = false) => new() { Success = true, RepeatTurn = repeat };
	public static OperationResult Fail(string error) => new() { Success = false, Error = error };
}


