using System;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;

public static class DartsBlockRoutePlanner
{
	private const int FIRST_ROUTE_LENGTH = 1;

	private const int SINGLE_RADIAL_BAND_COUNT = 2;

	private const int INNER_SINGLE_BAND_RANDOM_INDEX = 0;

	public static DartsTargetZone[] BuildTargets(int remain, int maxTargetCount, DartsCheckoutSolver checkoutSolver, DartsBoardGeometryConfig geometry, IDartsRandomSource random)
	{
		if (remain <= 0 || maxTargetCount <= 0)
		{
			return Array.Empty<DartsTargetZone>();
		}
		int num = Math.Min(maxTargetCount, 3);
		DartsTargetZone[] array = new DartsTargetZone[num];
		int targetCount = 0;
		for (int i = 1; i <= 3; i++)
		{
			if (targetCount >= num)
			{
				break;
			}
			if (!checkoutSolver.TrySolveExact(remain, i, out DartsCheckoutRoute route) || route == null)
			{
				continue;
			}
			for (int j = 0; j < route.Count; j++)
			{
				if (targetCount >= num)
				{
					break;
				}
				TryAddRouteTarget(in route.Targets[j], geometry, random, array, ref targetCount);
			}
		}
		if (targetCount == array.Length)
		{
			return array;
		}
		Array.Resize(ref array, targetCount);
		return array;
	}

	private static void AddSingleTargets(int sectorBaseScore, DartsBoardGeometryConfig geometry, IDartsRandomSource random, DartsTargetZone[] targets, ref int targetCount)
	{
		ResolveUnusedSingleBands(sectorBaseScore, targets, targetCount, out var innerAvailable, out var outerAvailable);
		if (innerAvailable || outerAvailable)
		{
			if ((targets.Length - targetCount >= 2) & innerAvailable & outerAvailable)
			{
				TryAddExactTarget(EDartsRadialBand.InnerSingle, sectorBaseScore, geometry, targets, ref targetCount);
				TryAddExactTarget(EDartsRadialBand.OuterSingle, sectorBaseScore, geometry, targets, ref targetCount);
			}
			else
			{
				EDartsRadialBand radialBand;
				if (innerAvailable & outerAvailable)
				{
					radialBand = ((random.NextInt(2) == 0) ? EDartsRadialBand.InnerSingle : EDartsRadialBand.OuterSingle);
				}
				else
				{
					radialBand = (innerAvailable ? EDartsRadialBand.InnerSingle : EDartsRadialBand.OuterSingle);
				}
				TryAddExactTarget(radialBand, sectorBaseScore, geometry, targets, ref targetCount);
			}
		}
	}

	private static void ResolveUnusedSingleBands(int sectorBaseScore, DartsTargetZone[] targets, int targetCount, out bool innerAvailable, out bool outerAvailable)
	{
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < targetCount; i++)
		{
			DartsTargetZone dartsTargetZone = targets[i];
			if (dartsTargetZone.Region == EDartsRegion.Single && dartsTargetZone.SectorBaseScore == sectorBaseScore)
			{
				flag |= dartsTargetZone.RequiredRadialBand == EDartsRadialBand.InnerSingle;
				flag2 |= dartsTargetZone.RequiredRadialBand == EDartsRadialBand.OuterSingle;
			}
		}
		innerAvailable = !flag;
		outerAvailable = !flag2;
	}

	private static bool TryAddRouteTarget(in DartsTargetZone routeTarget, DartsBoardGeometryConfig geometry, IDartsRandomSource random, DartsTargetZone[] targets, ref int targetCount)
	{
		if (routeTarget.Region == EDartsRegion.Single)
		{
			int num = targetCount;
			AddSingleTargets(routeTarget.SectorBaseScore, geometry, random, targets, ref targetCount);
			return targetCount > num;
		}
		EDartsRadialBand eDartsRadialBand = routeTarget.Region switch
		{
			EDartsRegion.InnerBull => EDartsRadialBand.InnerBull, 
			EDartsRegion.OuterBull => EDartsRadialBand.OuterBull, 
			EDartsRegion.Triple => EDartsRadialBand.Triple, 
			EDartsRegion.Double => EDartsRadialBand.Double, 
			_ => EDartsRadialBand.Miss, 
		};
		if (eDartsRadialBand == EDartsRadialBand.Miss)
		{
			return false;
		}
		return TryAddExactTarget(eDartsRadialBand, routeTarget.SectorBaseScore, geometry, targets, ref targetCount);
	}

	private static bool TryAddExactTarget(EDartsRadialBand radialBand, int sectorBaseScore, DartsBoardGeometryConfig geometry, DartsTargetZone[] targets, ref int targetCount)
	{
		if (targetCount >= targets.Length || ContainsTarget(radialBand, sectorBaseScore, targets, targetCount) || !DartsTargetZoneFactory.TryCreate(radialBand, sectorBaseScore, geometry, out var result))
		{
			return false;
		}
		targets[targetCount++] = result;
		return true;
	}

	private static bool ContainsTarget(EDartsRadialBand radialBand, int sectorBaseScore, DartsTargetZone[] targets, int targetCount)
	{
		for (int i = 0; i < targetCount; i++)
		{
			DartsTargetZone dartsTargetZone = targets[i];
			if (dartsTargetZone.RequiredRadialBand == radialBand && dartsTargetZone.SectorBaseScore == sectorBaseScore)
			{
				return true;
			}
		}
		return false;
	}
}
