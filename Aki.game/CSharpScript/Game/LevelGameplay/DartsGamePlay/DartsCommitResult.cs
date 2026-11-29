namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public readonly struct DartsCommitResult
{
	public required EDartsCommitStatus Status { get; init; }

	public required DartsThrowRecord Record { get; init; }
}
