namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public class DartsThrowRecord : DartsPendingThrowResult
{
	public required int CommittedRemain { get; init; }

	public required long CommittedAtMs { get; init; }
}
