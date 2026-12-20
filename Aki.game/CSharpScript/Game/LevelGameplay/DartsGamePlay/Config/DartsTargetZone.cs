using System;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public readonly struct DartsTargetZone(EDartsRegion region, int sectorBaseScore, int rawScore, DartsBoardLocal canonicalPoint, EDartsRadialBand? requiredRadialBand = null) : IEquatable<DartsTargetZone>
{
	public EDartsRegion Region { get; } = region;

	public int SectorBaseScore { get; } = sectorBaseScore;

	public int RawScore { get; } = rawScore;

	public DartsBoardLocal CanonicalPoint { get; } = new DartsBoardLocal
	{
		Xmm = canonicalPoint.Xmm,
		Ymm = canonicalPoint.Ymm
	};

	public EDartsRadialBand? RequiredRadialBand { get; } = requiredRadialBand;

	public bool Equals(DartsTargetZone other)
	{
		if (Region == other.Region && SectorBaseScore == other.SectorBaseScore && RawScore == other.RawScore)
		{
			return RequiredRadialBand == other.RequiredRadialBand;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is DartsTargetZone other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine((int)Region, SectorBaseScore, RawScore, RequiredRadialBand);
	}
}
