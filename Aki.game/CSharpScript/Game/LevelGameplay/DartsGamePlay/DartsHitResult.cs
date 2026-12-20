namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public readonly struct DartsHitResult
{
	public required EDartsRegion Region { get; init; }

	public required EDartsRadialBand RadialBand { get; init; }

	public required int SectorBaseScore { get; init; }

	public required int RawScore { get; init; }
}
