using System;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

public static class DartsCanonicalPointSampler
{
	private const int SINGLE_RADIAL_BAND_COUNT = 2;

	private const int INNER_SINGLE_BAND_INDEX = 0;

	private const float HALF_TURN_RADIANS = (float)Math.PI;

	private const float FULL_TURN_RADIANS = (float)Math.PI * 2f;

	public static DartsCanonicalPointSample Sample(in DartsTargetZone target, DartsBoardGeometryConfig geometry, IDartsRandomSource random)
	{
		EDartsRadialBand radialBand = target.RequiredRadialBand ?? ResolveRadialBand(target.Region, random);
		ResolveRadialBounds(radialBand, geometry, out var minRadiusMm, out var maxRadiusMm);
		float boundaryPaddingMm = MathF.Max(geometry.BoundaryEpsilonMm, geometry.CanonicalPointBoundaryPaddingMm);
		ResolveSafeRadialBounds(minRadiusMm, maxRadiusMm, boundaryPaddingMm, out var safeMinRadiusMm, out var safeMaxRadiusMm);
		float num = ResolveCenterAngle(in target, geometry);
		float num2 = SampleRadius(safeMinRadiusMm, safeMaxRadiusMm, random);
		float num3 = ResolveSafeHalfAngle(radialBand, num2, boundaryPaddingMm, geometry);
		float x = num + (random.NextUnitFloat() * 2f - 1f) * num3;
		return new DartsCanonicalPointSample(new DartsBoardLocal
		{
			Xmm = MathF.Sin(x) * num2,
			Ymm = MathF.Cos(x) * num2
		}, radialBand);
	}

	private static EDartsRadialBand ResolveRadialBand(EDartsRegion region, IDartsRandomSource random)
	{
		return region switch
		{
			EDartsRegion.InnerBull => EDartsRadialBand.InnerBull, 
			EDartsRegion.OuterBull => EDartsRadialBand.OuterBull, 
			EDartsRegion.Single => (random.NextInt(2) == 0) ? EDartsRadialBand.InnerSingle : EDartsRadialBand.OuterSingle, 
			EDartsRegion.Triple => EDartsRadialBand.Triple, 
			EDartsRegion.Double => EDartsRadialBand.Double, 
			_ => throw new ArgumentOutOfRangeException("region", region, "Canonical target must be a scoring region"), 
		};
	}

	private static void ResolveRadialBounds(EDartsRadialBand radialBand, DartsBoardGeometryConfig geometry, out float minRadiusMm, out float maxRadiusMm)
	{
		switch (radialBand)
		{
		case EDartsRadialBand.InnerBull:
			minRadiusMm = 0f;
			maxRadiusMm = geometry.InnerBullRadiusMm;
			break;
		case EDartsRadialBand.OuterBull:
			minRadiusMm = geometry.InnerBullRadiusMm;
			maxRadiusMm = geometry.OuterBullRadiusMm;
			break;
		case EDartsRadialBand.InnerSingle:
			minRadiusMm = geometry.OuterBullRadiusMm;
			maxRadiusMm = geometry.TripleInnerMm;
			break;
		case EDartsRadialBand.Triple:
			minRadiusMm = geometry.TripleInnerMm;
			maxRadiusMm = geometry.TripleOuterMm;
			break;
		case EDartsRadialBand.OuterSingle:
			minRadiusMm = geometry.TripleOuterMm;
			maxRadiusMm = geometry.DoubleInnerMm;
			break;
		case EDartsRadialBand.Double:
			minRadiusMm = geometry.DoubleInnerMm;
			maxRadiusMm = geometry.DoubleOuterMm;
			break;
		default:
			throw new ArgumentOutOfRangeException("radialBand", radialBand, null);
		}
	}

	private static void ResolveSafeRadialBounds(float zoneMinRadiusMm, float zoneMaxRadiusMm, float boundaryPaddingMm, out float safeMinRadiusMm, out float safeMaxRadiusMm)
	{
		if (zoneMinRadiusMm <= 0f)
		{
			safeMinRadiusMm = 0f;
			safeMaxRadiusMm = MathF.Max(0f, zoneMaxRadiusMm - boundaryPaddingMm);
			return;
		}
		float y = (zoneMaxRadiusMm - zoneMinRadiusMm) * 0.5f;
		float num = MathF.Min(boundaryPaddingMm, y);
		safeMinRadiusMm = zoneMinRadiusMm + num;
		safeMaxRadiusMm = zoneMaxRadiusMm - num;
	}

	private static float ResolveCenterAngle(in DartsTargetZone target, DartsBoardGeometryConfig geometry)
	{
		EDartsRegion region = target.Region;
		if ((uint)(region - 4) <= 1u)
		{
			return MathF.Atan2(target.CanonicalPoint.Xmm, target.CanonicalPoint.Ymm);
		}
		int num = geometry.SectorOrderClockwise.IndexOf(target.SectorBaseScore);
		if (num < 0)
		{
			throw new ArgumentOutOfRangeException("target", target.SectorBaseScore, "Canonical target sector is not present in board geometry");
		}
		float num2 = (float)Math.PI * 2f / (float)geometry.SectorOrderClockwise.Count;
		return (float)num * num2;
	}

	private static float ResolveSafeHalfAngle(EDartsRadialBand radialBand, float radiusMm, float boundaryPaddingMm, DartsBoardGeometryConfig geometry)
	{
		switch (radialBand)
		{
		case EDartsRadialBand.InnerBull:
			return (float)Math.PI;
		case EDartsRadialBand.OuterBull:
			return (float)Math.PI;
		default:
		{
			float num = (float)Math.PI / (float)geometry.SectorOrderClockwise.Count;
			float num2 = MathF.Asin(MathF.Min(1f, boundaryPaddingMm / MathF.Max(radiusMm, boundaryPaddingMm)));
			return MathF.Max(0f, num - num2);
		}
		}
	}

	private static float SampleRadius(float minRadiusMm, float maxRadiusMm, IDartsRandomSource random)
	{
		float num = minRadiusMm * minRadiusMm;
		float num2 = maxRadiusMm * maxRadiusMm;
		return MathF.Sqrt(num + random.NextUnitFloat() * (num2 - num));
	}
}
