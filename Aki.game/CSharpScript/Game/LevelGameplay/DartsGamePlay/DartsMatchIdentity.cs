namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public readonly struct DartsMatchIdentity
{
	public string? MatchId { get; init; }

	public required int Generation { get; init; }

	public string? StartAttemptId { get; init; }
}
