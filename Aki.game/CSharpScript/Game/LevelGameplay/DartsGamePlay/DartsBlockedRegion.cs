using System;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public readonly struct DartsBlockedRegion(EDartsRegion region, EDartsRadialBand radialBand, int sectorBaseScore, in DartsBoardLocal boardLocal) : IEquatable<DartsBlockedRegion>
{
	public EDartsRegion Region { get; } = region;

	public EDartsRadialBand RadialBand { get; } = radialBand;

	public int SectorBaseScore { get; } = sectorBaseScore;

	public DartsBoardLocal BoardLocal { get; } = boardLocal;

	public bool Equals(DartsBlockedRegion other)
	{
		if (Region == other.Region && RadialBand == other.RadialBand)
		{
			return SectorBaseScore == other.SectorBaseScore;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is DartsBlockedRegion other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine((int)Region, (int)RadialBand, SectorBaseScore);
	}
}
