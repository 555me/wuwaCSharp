namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public readonly struct DartsThrowPlaybackResult
{
	public required EDartsPresentationCompletionReason Reason { get; init; }

	public required bool HitReached { get; init; }

	public required bool VirtualHit { get; init; }
}
