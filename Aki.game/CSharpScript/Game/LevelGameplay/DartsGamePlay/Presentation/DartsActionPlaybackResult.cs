namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public readonly struct DartsActionPlaybackResult
{
	public required EDartsPresentationCompletionReason Reason { get; init; }

	public required bool Started { get; init; }

	public required int CompletedProjectileCount { get; init; }
}
