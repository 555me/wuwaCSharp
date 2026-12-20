using System;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.AI;

public sealed class DartsAccuracyResolver
{
	private const float FullCircleRadians = (float)Math.PI * 2f;

	public DartsValueResult<DartsAccuracyResult> Resolve(in DartsTargetZone target, DartsStrategyRuntimeConfig strategy, DartsBoardGeometryConfig geometry, int maxAttempts, IDartsRandomSource random)
	{
		float num = random.NextUnitFloat() * 100f;
		if (num < (float)strategy.PreciseCumulativePercent)
		{
			return DartsResult.OkValue(new DartsAccuracyResult(EDartsHitMode.Precise, DartsCanonicalPointSampler.Sample(in target, geometry, random).BoardLocal));
		}
		if (num < (float)strategy.ScatterCumulativePercent)
		{
			return ResolveScatter(in target, strategy.ScatterRangeMm, geometry, maxAttempts, random);
		}
		return ResolveMiss(strategy.MissRangeMm, geometry, maxAttempts, random);
	}

	public DartsAccuracyResult ResolveForcedMiss(DartsBoardGeometryConfig geometry, float missRangeMm, IDartsRandomSource random)
	{
		float num = geometry.DoubleOuterMm + Math.Max(geometry.BoundaryEpsilonMm, missRangeMm);
		float x = random.NextUnitFloat() * ((float)Math.PI * 2f);
		return new DartsAccuracyResult(EDartsHitMode.Forced, new DartsBoardLocal
		{
			Xmm = MathF.Sin(x) * num,
			Ymm = MathF.Cos(x) * num
		});
	}

	private static DartsValueResult<DartsAccuracyResult> ResolveScatter(in DartsTargetZone target, float rangeMm, DartsBoardGeometryConfig geometry, int maxAttempts, IDartsRandomSource random)
	{
		for (int i = 0; i < maxAttempts; i++)
		{
			DartsBoardLocal dartsBoardLocal = SampleInCircle(target.CanonicalPoint, rangeMm, random);
			if (IsFinite(dartsBoardLocal) && LengthSquared(dartsBoardLocal) <= geometry.BoardRadiusMm * geometry.BoardRadiusMm)
			{
				return DartsResult.OkValue(new DartsAccuracyResult(EDartsHitMode.Scatter, dartsBoardLocal));
			}
		}
		return DartsResult.FailValue<DartsAccuracyResult>(EDartsResultCode.AiPlanFailed, "Unable to sample a finite scatter point within the board limit");
	}

	private static DartsValueResult<DartsAccuracyResult> ResolveMiss(float rangeMm, DartsBoardGeometryConfig geometry, int maxAttempts, IDartsRandomSource random)
	{
		float num = geometry.DoubleOuterMm + geometry.BoundaryEpsilonMm;
		float num2 = num + Math.Max(geometry.BoundaryEpsilonMm, rangeMm);
		for (int i = 0; i < maxAttempts; i++)
		{
			float num3 = MathF.Sqrt(num * num + random.NextUnitFloat() * (num2 * num2 - num * num));
			float x = random.NextUnitFloat() * ((float)Math.PI * 2f);
			DartsBoardLocal dartsBoardLocal = new DartsBoardLocal
			{
				Xmm = MathF.Sin(x) * num3,
				Ymm = MathF.Cos(x) * num3
			};
			if (DartsScoreUtil.ScoreBoardLocal(dartsBoardLocal, geometry).Region == EDartsRegion.Miss)
			{
				return DartsResult.OkValue(new DartsAccuracyResult(EDartsHitMode.Miss, dartsBoardLocal));
			}
		}
		return DartsResult.FailValue<DartsAccuracyResult>(EDartsResultCode.AiPlanFailed, "Unable to sample a miss point outside the scoring board");
	}

	private static DartsBoardLocal SampleInCircle(DartsBoardLocal center, float radius, IDartsRandomSource random)
	{
		float num = MathF.Sqrt(random.NextUnitFloat()) * Math.Max(0f, radius);
		float x = random.NextUnitFloat() * ((float)Math.PI * 2f);
		return new DartsBoardLocal
		{
			Xmm = center.Xmm + MathF.Sin(x) * num,
			Ymm = center.Ymm + MathF.Cos(x) * num
		};
	}

	private static float LengthSquared(DartsBoardLocal point)
	{
		return point.Xmm * point.Xmm + point.Ymm * point.Ymm;
	}

	private static bool IsFinite(DartsBoardLocal point)
	{
		if (float.IsFinite(point.Xmm))
		{
			return float.IsFinite(point.Ymm);
		}
		return false;
	}
}
