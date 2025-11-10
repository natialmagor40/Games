using System.Collections.Concurrent;
using Battleship.Api.Models;

namespace Battleship.Api.Services;

public class GameService
{
	private readonly ConcurrentDictionary<Guid, Game> _games = new();
	private readonly Random _random = new();

	private static readonly (string name, int size)[] DefaultFleet =
	{
		("Carrier", 5),
		("Battleship", 4),
		("Cruiser", 3),
		("Submarine", 3),
		("Destroyer", 2)
	};

	public Game CreateGame()
	{
		var game = new Game
		{
			Player = new Board(),
			Ai = new Board(),
			IsPlayerTurn = true
		};
		_games[game.Id] = game;

		// AI auto place
		AutoPlaceFleet(game.Ai);
		game.AiReady = true;

		return game;
	}

	public Game? GetGame(Guid id) => _games.TryGetValue(id, out var game) ? game : null;

	public OperationResult PlacePlayerShips(Guid id, IEnumerable<ShipPlacementRequest> placements)
	{
		if (!_games.TryGetValue(id, out var game)) return OperationResult.Fail("Game not found");
		if (game.PlayerReady) return OperationResult.Fail("Ships already placed");

		var board = new Board();
		foreach (var p in placements)
		{
			if (p.Size <= 0) return OperationResult.Fail($"Invalid ship size for {p.Name}");
			var positions = CalculatePositions(p.Start, p.Size, p.Orientation);
			// validate bounds
			if (positions.Any(pos => !board.IsInside(pos))) return OperationResult.Fail($"Ship {p.Name} out of bounds");
			// validate overlap
			if (positions.Any(board.IsOccupied)) return OperationResult.Fail($"Ship {p.Name} overlaps");
			board.Ships.Add(new Ship
			{
				Name = p.Name,
				Size = p.Size,
				Positions = positions
			});
		}

		// optional: validate full fleet
		var fleetSizes = board.Ships.Select(s => s.Size).OrderBy(x => x).ToArray();
		var expectedSizes = DefaultFleet.Select(f => f.size).OrderBy(x => x).ToArray();
		if (!fleetSizes.SequenceEqual(expectedSizes))
		{
			return OperationResult.Fail("Invalid fleet composition");
		}

		game.Player = board;
		game.PlayerReady = true;
		return OperationResult.Ok();
	}

	public OperationResult PlayerFire(Guid id, Position pos)
	{
		if (!_games.TryGetValue(id, out var game)) return OperationResult.Fail("Game not found");
		if (!game.PlayerReady || !game.AiReady) return OperationResult.Fail("Game not ready");
		if (game.IsOver) return OperationResult.Fail("Game is over");
		if (!game.IsPlayerTurn) return OperationResult.Fail("Not player's turn");
		if (!game.Ai.IsInside(pos)) return OperationResult.Fail("Shot out of bounds");
		if (game.Player.Shots.Contains(pos)) return OperationResult.Fail("Already fired at this cell");

		game.Player.Shots.Add(pos);
		var (hit, sunk) = ApplyShot(game.Ai, pos);

		if (game.Ai.AllShipsSunk)
		{
			game.IsOver = true;
			game.Winner = "player";
			return OperationResult.Ok();
		}

		// If hit (and not over), player shoots again
		game.IsPlayerTurn = hit;
		return OperationResult.Ok(repeat: hit);
	}

	public void AiTurn(Guid id)
	{
		if (!_games.TryGetValue(id, out var game)) return;
		if (game.IsOver) return;
		if (!game.PlayerReady || !game.AiReady) return;

		// Simple AI: random untargeted cell, repeat if hit
		var keepShooting = true;
		while (keepShooting)
		{
			var pos = NextAiShot(game.Player);
			game.Ai.Shots.Add(pos);
			var (hit, _) = ApplyShot(game.Player, pos);

			if (game.Player.AllShipsSunk)
			{
				game.IsOver = true;
				game.Winner = "ai";
				break;
			}
			keepShooting = hit;
		}

		game.IsPlayerTurn = !game.IsOver;
	}

	private (bool hit, bool sunk) ApplyShot(Board target, Position pos)
	{
		foreach (var ship in target.Ships)
		{
			if (ship.Positions.Contains(pos))
			{
				ship.Hits.Add(pos);
				return (true, ship.IsSunk);
			}
		}
		return (false, false);
	}

	private Position NextAiShot(Board playerBoard)
	{
		Position pos;
		do
		{
			pos = new Position(_random.Next(0, playerBoard.Size), _random.Next(0, playerBoard.Size));
		} while (playerBoard.Shots.Contains(pos));
		return pos;
	}

	private void AutoPlaceFleet(Board board)
	{
		var attempts = 0;
		foreach (var (name, size) in DefaultFleet)
		{
			while (true)
			{
				attempts++;
				if (attempts > 10_000) throw new Exception("Failed to place AI fleet");

				var orientation = _random.Next(2) == 0 ? Orientation.Horizontal : Orientation.Vertical;
				var maxRow = orientation == Orientation.Vertical ? board.Size - size : board.Size - 1;
				var maxCol = orientation == Orientation.Horizontal ? board.Size - size : board.Size - 1;
				var start = new Position(_random.Next(0, maxRow + 1), _random.Next(0, maxCol + 1));
				var positions = CalculatePositions(start, size, orientation);
				if (positions.Any(board.IsOccupied)) continue;
				board.Ships.Add(new Ship
				{
					Name = name,
					Size = size,
					Positions = positions
				});
				break;
			}
		}
	}

	private static List<Position> CalculatePositions(Position start, int size, Orientation orientation)
	{
		var list = new List<Position>(size);
		for (var i = 0; i < size; i++)
		{
			var row = start.Row + (orientation == Orientation.Vertical ? i : 0);
			var col = start.Col + (orientation == Orientation.Horizontal ? i : 0);
			list.Add(new Position(row, col));
		}
		return list;
	}
}


