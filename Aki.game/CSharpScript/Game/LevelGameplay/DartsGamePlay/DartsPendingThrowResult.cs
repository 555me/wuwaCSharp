namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public class DartsPendingThrowResult
{
	public required string ThrowId { get; init; }

	public string ActionId { get; init; } = "";

	public int ProjectileIndex { get; init; } = -1;

	public required int MatchGeneration { get; init; }

	public required EDartsSide Owner { get; init; }

	public required int Round { get; init; }

	public required int ThrowIndex { get; init; }

	public required DartsBoardLocal BoardLocal { get; init; }

	public required EDartsRegion Region { get; init; }

	public required EDartsRadialBand RadialBand { get; init; }

	public required int SectorBaseScore { get; init; }

	public required int RawScore { get; init; }

	public required int AppliedScore { get; init; }

	public required EDartsThrowResult Result { get; init; }

	public EDartsProjectileDisposition Disposition { get; init; }

	public EDartsHitMode HitMode { get; init; }

	public int PlannedRemainBefore { get; init; } = -1;

	public int PlannedRemainAfter { get; init; } = -1;

	public bool LocksRegionNextPlayerTurn { get; init; }

	public bool ScoreBlockedByRegion { get; init; }

	public required EDartsThrowGrade Grade { get; init; }
}
