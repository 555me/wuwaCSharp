namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public readonly struct DartsPresentationTaskResult<TValue>
{
	public required EDartsPresentationCompletionReason Reason { get; init; }

	public TValue? Value { get; init; }
}
