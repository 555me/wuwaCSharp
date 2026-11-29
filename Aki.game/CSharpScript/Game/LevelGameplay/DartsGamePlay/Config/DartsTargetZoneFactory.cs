using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public static class DartsTargetZoneFactory
{
	public static bool TryCreate(EDartsRegion region, int sectorBaseScore, DartsBoardGeometryConfig geometry, out DartsTargetZone result)
	{
		DartsBoardLocal? dartsBoardLocal = DartsScoreUtil.CreateCanonicalPoint(region, sectorBaseScore, geometry);
		if (!dartsBoardLocal.HasValue)
		{
			result = default;
			return false;
		}
		DartsBoardLocal value = dartsBoardLocal.Value;
		DartsHitResult dartsHitResult = DartsScoreUtil.ScoreBoardLocal(value, geometry);
		result = new DartsTargetZone(dartsHitResult.Region, dartsHitResult.SectorBaseScore, dartsHitResult.RawScore, value);
		return true;
	}

	public static bool TryCreate(EDartsRadialBand radialBand, int sectorBaseScore, DartsBoardGeometryConfig geometry, out DartsTargetZone result)
	{
		DartsBoardLocal? dartsBoardLocal = DartsScoreUtil.CreateCanonicalPoint(radialBand, sectorBaseScore, geometry);
		if (!dartsBoardLocal.HasValue)
		{
			result = default;
			return false;
		}
		DartsBoardLocal value = dartsBoardLocal.Value;
		DartsHitResult dartsHitResult = DartsScoreUtil.ScoreBoardLocal(value, geometry);
		if (dartsHitResult.RadialBand != radialBand)
		{
			result = default;
			return false;
		}
		result = new DartsTargetZone(dartsHitResult.Region, dartsHitResult.SectorBaseScore, dartsHitResult.RawScore, value, radialBand);
		return true;
	}
}
