namespace Battleship.Api.Models;

public class Game
{
	public Guid Id { get; init; } = Guid.NewGuid();
	public Board Player { get; set; } = new();
	public Board Ai { get; set; } = new();
	public bool IsOver { get; set; }
	public string? Winner { get; set; }
	public bool IsPlayerTurn { get; set; } = true;
	public bool PlayerReady { get; set; }
	public bool AiReady { get; set; }
}

public static class GameView
{
	public static object ToClientView(this Game game)
	{
		return new
		{
			id = game.Id,
			isOver = game.IsOver,
			winner = game.Winner,
			isPlayerTurn = game.IsPlayerTurn,
			player = new
			{
				size = game.Player.Size,
				ships = game.Player.Ships.Select(s => new
				{
					name = s.Name,
					size = s.Size,
					positions = s.Positions,
					hits = s.Hits
				}),
				shots = game.Player.Shots
			},
			ai = new
			{
				size = game.Ai.Size,
				// Hide AI ship positions, reveal only hits sunk status by shots info
				ships = game.Ai.Ships.Select(s => new
				{
					name = s.Name,
					size = s.Size,
					hits = s.Hits.Count,
					isSunk = s.IsSunk
				}),
				shots = game.Ai.Shots
			},
			playerReady = game.PlayerReady,
			aiReady = game.AiReady
		};
	}
}


