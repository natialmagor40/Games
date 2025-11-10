using Battleship.Api.Services;
using Battleship.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<GameService>();

var allowedOrigin = builder.Configuration.GetValue<string>("FrontendOrigin") ?? "http://localhost:5173";
builder.Services.AddCors(options =>
{
	options.AddPolicy("Frontend", policy =>
	{
		policy.WithOrigins(allowedOrigin)
			.AllowAnyHeader()
			.AllowAnyMethod();
	});
});

var app = builder.Build();
app.UseCors("Frontend");

app.MapGet("/", () => new { name = "Battleship API", status = "OK" });

app.MapPost("/game", (GameService games) =>
{
	var game = games.CreateGame();
	return Results.Ok(new { gameId = game.Id });
});

app.MapGet("/game/{id:guid}", (Guid id, GameService games) =>
{
	var game = games.GetGame(id);
	if (game is null) return Results.NotFound();
	return Results.Ok(game.ToClientView());
});

app.MapPost("/game/{id:guid}/place", async (Guid id, GameService games, HttpRequest request) =>
{
	var game = games.GetGame(id);
	if (game is null) return Results.NotFound();

	var placements = await request.ReadFromJsonAsync<List<ShipPlacementRequest>>();
	if (placements is null) return Results.BadRequest(new { error = "Invalid payload" });

	var result = games.PlacePlayerShips(id, placements);
	if (!result.Success) return Results.BadRequest(new { error = result.Error });
	return Results.Ok(game.ToClientView());
});

app.MapPost("/game/{id:guid}/fire", async (Guid id, GameService games, HttpRequest request) =>
{
	var game = games.GetGame(id);
	if (game is null) return Results.NotFound();
	if (!game.IsPlayerTurn) return Results.BadRequest(new { error = "Not player's turn" });

	Position? shot = await request.ReadFromJsonAsync<Position>();
	if (shot is null) return Results.BadRequest(new { error = "Invalid payload" });

	var fireResult = games.PlayerFire(id, shot.Value);
	if (!fireResult.Success) return Results.BadRequest(new { error = fireResult.Error });

	// If player missed or finished, let AI play once
	if (!game.IsOver && !fireResult.RepeatTurn)
	{
		games.AiTurn(id);
	}

	return Results.Ok(game.ToClientView());
});

app.Run();


