using System;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;

public sealed class DartsCheckoutSolver
{
	private readonly DartsTargetZone[] LegalTargets;

	private readonly int MaxNodes;

	private readonly int MaxRemain;

	private readonly DartsCheckoutRoute?[,] RouteCache;

	private readonly DartsCheckoutRoute?[,] ExactRouteCache;

	private readonly DartsTargetZone[] SearchPath = new DartsTargetZone[3];

	public DartsCheckoutSolver(DartsBoardGeometryConfig geometry, int maxNodes, int maxRemain)
		: this(DartsScoreUtil.BuildCanonicalScoringZones(geometry), maxNodes, maxRemain)
	{
	}

	public DartsCheckoutSolver(DartsCanonicalBoardLookup boardLookup, int maxNodes, int maxRemain)
		: this(boardLookup.ScoringZones, maxNodes, maxRemain)
	{
	}

	private DartsCheckoutSolver(DartsTargetZone[] scoringZones, int maxNodes, int maxRemain)
	{
		LegalTargets = BuildUniqueTargets(scoringZones);
		MaxNodes = Math.Max(1, maxNodes);
		MaxRemain = Math.Max(1, maxRemain);
		RouteCache = new DartsCheckoutRoute[MaxRemain + 1, 4];
		ExactRouteCache = new DartsCheckoutRoute[MaxRemain + 1, 4];
		PrecomputeRoutes();
	}

	public bool TrySolve(int remain, int availableProjectiles, out DartsCheckoutRoute? route)
	{
		route = null;
		if (remain <= 0 || remain > MaxRemain || availableProjectiles <= 0)
		{
			return false;
		}
		int num = Math.Min(availableProjectiles, 3);
		route = RouteCache[remain, num];
		return route != null;
	}

	public bool TrySolveExact(int remain, int projectileCount, out DartsCheckoutRoute? route)
	{
		route = null;
		if (remain <= 0 || remain > MaxRemain || projectileCount <= 0 || projectileCount > 3)
		{
			return false;
		}
		route = ExactRouteCache[remain, projectileCount];
		return route != null;
	}

	private void PrecomputeRoutes()
	{
		for (int i = 1; i <= MaxRemain; i++)
		{
			DartsCheckoutRoute dartsCheckoutRoute = null;
			for (int j = 1; j <= 3; j++)
			{
				DartsCheckoutRoute dartsCheckoutRoute2 = SolveExact(i, j);
				ExactRouteCache[i, j] = dartsCheckoutRoute2;
				if (dartsCheckoutRoute == null)
				{
					dartsCheckoutRoute = dartsCheckoutRoute2;
				}
			}
			if (dartsCheckoutRoute != null)
			{
				for (int k = dartsCheckoutRoute.Count; k <= 3; k++)
				{
					RouteCache[i, k] = dartsCheckoutRoute;
				}
			}
		}
	}

	private DartsCheckoutRoute? SolveExact(int remain, int targetCount)
	{
		int visitedNodes = 0;
		if (Search(remain, targetCount, 0, ref visitedNodes))
		{
			DartsTargetZone[] array = new DartsTargetZone[targetCount];
			Array.Copy(SearchPath, array, targetCount);
			return new DartsCheckoutRoute(array);
		}
		return null;
	}

	private bool Search(int remain, int targetCount, int depth, ref int visitedNodes)
	{
		if (++visitedNodes > MaxNodes)
		{
			return false;
		}
		if (depth == targetCount)
		{
			return remain == 0;
		}
		int num = targetCount - depth;
		int num2 = LegalTargets[0].RawScore * num;
		if (remain <= 0 || remain > num2)
		{
			return false;
		}
		DartsTargetZone[] legalTargets = LegalTargets;
		for (int i = 0; i < legalTargets.Length; i++)
		{
			DartsTargetZone dartsTargetZone = legalTargets[i];
			if (dartsTargetZone.RawScore <= remain)
			{
				SearchPath[depth] = dartsTargetZone;
				if (Search(remain - dartsTargetZone.RawScore, targetCount, depth + 1, ref visitedNodes))
				{
					return true;
				}
				if (visitedNodes >= MaxNodes)
				{
					return false;
				}
			}
		}
		return false;
	}

	private static DartsTargetZone[] BuildUniqueTargets(DartsTargetZone[] all)
	{
		DartsTargetZone[] array = new DartsTargetZone[all.Length];
		int newSize = 0;
		int num = int.MinValue;
		for (int i = 0; i < all.Length; i++)
		{
			DartsTargetZone dartsTargetZone = all[i];
			if (dartsTargetZone.RawScore != num && dartsTargetZone.RawScore > 0)
			{
				array[newSize++] = dartsTargetZone;
				num = dartsTargetZone.RawScore;
			}
		}
		Array.Resize(ref array, newSize);
		return array;
	}
}
