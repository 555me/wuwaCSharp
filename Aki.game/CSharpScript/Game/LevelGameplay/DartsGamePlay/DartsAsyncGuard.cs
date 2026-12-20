namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public readonly struct DartsAsyncGuard
{
	public string? MatchId { get; init; }

	public required int Generation { get; init; }

	public required EDartsStage Stage { get; init; }

	public required DartsCancellationToken Token { get; init; }
}
