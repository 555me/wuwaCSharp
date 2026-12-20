namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;

public readonly struct DartsAccuracyResult(EDartsHitMode hitMode, DartsBoardLocal boardLocal)
{
	public EDartsHitMode HitMode { get; } = hitMode;

	public DartsBoardLocal BoardLocal { get; } = boardLocal;
}
