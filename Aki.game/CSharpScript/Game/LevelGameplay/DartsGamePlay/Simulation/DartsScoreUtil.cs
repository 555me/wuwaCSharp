using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

public class DartsScoreUtil
{
	private const double TWO_PI = Math.PI * 2.0;

	private const double HALF_SECTOR_ANGLE = Math.PI / 20.0;

	private const double SECTOR_ANGLE = Math.PI / 10.0;

	private const float MissCanonicalOffsetMm = 10f;

	private const int INNER_BULL_SCORE = 50;

	private const int OUTER_BULL_SCORE = 25;

	public static DartsHitResult ScoreBoardLocal(DartsBoardLocal pointMm, DartsBoardGeometryConfig geometry)
	{
		float num = MathF.Sqrt(pointMm.Xmm * pointMm.Xmm + pointMm.Ymm * pointMm.Ymm);
		if ((double)num > (double)geometry.DoubleOuterMm + (double)geometry.BoundaryEpsilonMm)
		{
			return new DartsHitResult
			{
				Region = EDartsRegion.Miss,
				RadialBand = EDartsRadialBand.Miss,
				SectorBaseScore = 0,
				RawScore = 0
			};
		}
		if (num <= geometry.InnerBullRadiusMm)
		{
			return new DartsHitResult
			{
				Region = EDartsRegion.InnerBull,
				RadialBand = EDartsRadialBand.InnerBull,
				SectorBaseScore = 50,
				RawScore = 50
			};
		}
		if (num <= geometry.OuterBullRadiusMm)
		{
			return new DartsHitResult
			{
				Region = EDartsRegion.OuterBull,
				RadialBand = EDartsRadialBand.OuterBull,
				SectorBaseScore = 25,
				RawScore = 25
			};
		}
		int index = (int)Math.Floor((NormalizeAngle(Math.Atan2(pointMm.Xmm, pointMm.Ymm)) + Math.PI / 20.0) / (Math.PI / 10.0)) % 20;
		int num2 = geometry.SectorOrderClockwise[index];
		if (num >= geometry.DoubleInnerMm)
		{
			return new DartsHitResult
			{
				Region = EDartsRegion.Double,
				RadialBand = EDartsRadialBand.Double,
				SectorBaseScore = num2,
				RawScore = num2 * 2
			};
		}
		if (num >= geometry.TripleInnerMm && num <= geometry.TripleOuterMm)
		{
			return new DartsHitResult
			{
				Region = EDartsRegion.Triple,
				RadialBand = EDartsRadialBand.Triple,
				SectorBaseScore = num2,
				RawScore = num2 * 3
			};
		}
		return new DartsHitResult
		{
			Region = EDartsRegion.Single,
			RadialBand = ((num < geometry.TripleInnerMm) ? EDartsRadialBand.InnerSingle : EDartsRadialBand.OuterSingle),
			SectorBaseScore = num2,
			RawScore = num2
		};
	}

	public static DartsThrowJudgeResult JudgeThrow(int remain, int rawScore)
	{
		if (remain <= 0 || rawScore < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("remain", remain);
			buffer[1] = ("rawScore", rawScore);
			instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsScoreUtil] Invalid judge input", (ReadOnlySpan<(string, object)>)buffer);
			return new DartsThrowJudgeResult
			{
				Result = EDartsThrowResult.Bust,
				AppliedScore = 0,
				NextRemain = Math.Max(0, remain)
			};
		}
		if (rawScore > remain)
		{
			return new DartsThrowJudgeResult
			{
				Result = EDartsThrowResult.Bust,
				AppliedScore = 0,
				NextRemain = remain
			};
		}
		if (rawScore == remain)
		{
			return new DartsThrowJudgeResult
			{
				Result = EDartsThrowResult.Checkout,
				AppliedScore = rawScore,
				NextRemain = 0
			};
		}
		return new DartsThrowJudgeResult
		{
			Result = EDartsThrowResult.Normal,
			AppliedScore = rawScore,
			NextRemain = remain - rawScore
		};
	}

	public static bool IsScoreBlocked(DartsHitResult hit, IReadOnlyList<DartsBlockedRegion> blockedRegions)
	{
		if (hit.Region == EDartsRegion.Miss || hit.RawScore <= 0)
		{
			return false;
		}
		for (int i = 0; i < blockedRegions.Count; i++)
		{
			DartsBlockedRegion dartsBlockedRegion = blockedRegions[i];
			if (dartsBlockedRegion.Region == hit.Region && dartsBlockedRegion.RadialBand == hit.RadialBand && dartsBlockedRegion.SectorBaseScore == hit.SectorBaseScore)
			{
				return true;
			}
		}
		return false;
	}

	public static DartsThrowJudgeResult JudgeBlockedThrow(int remain)
	{
		return new DartsThrowJudgeResult
		{
			Result = EDartsThrowResult.Normal,
			AppliedScore = 0,
			NextRemain = remain
		};
	}

	public static EDartsSpecialTurnScore GetSpecialTurnScore(List<DartsThrowRecord> records, DartsRuleRuntimeConfig rule)
	{
		if (records.Count != rule.DartsPerTurn)
		{
			return EDartsSpecialTurnScore.None;
		}
		int num = 0;
		foreach (DartsThrowRecord record in records)
		{
			num += record.AppliedScore;
		}
		if (num >= rule.HatTrickMin)
		{
			return EDartsSpecialTurnScore.HatTrick;
		}
		if (num >= rule.LowTonMin && num <= rule.LowTonMax)
		{
			return EDartsSpecialTurnScore.LowTon;
		}
		return EDartsSpecialTurnScore.None;
	}

	public static EDartsRoundLimitResult JudgeRoundLimit(int round, int roundLimit, int playerRemain, int opponentRemain)
	{
		if (round < roundLimit)
		{
			return EDartsRoundLimitResult.Continue;
		}
		if (playerRemain == opponentRemain)
		{
			Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsScoreUtil] Final round ended in a tie", new ReadOnlySpan<(string, object)>(("remain", (object)playerRemain)));
			return EDartsRoundLimitResult.Invalid;
		}
		if (playerRemain >= opponentRemain)
		{
			return EDartsRoundLimitResult.OpponentWin;
		}
		return EDartsRoundLimitResult.PlayerWin;
	}

	public static DartsBoardLocal? CreateCanonicalPointForScore(int rawScore, DartsBoardGeometryConfig geometry)
	{
		switch (rawScore)
		{
		case 0:
			return new DartsBoardLocal
			{
				Xmm = 0f,
				Ymm = geometry.BoardRadiusMm + 10f
			};
		case 50:
			return new DartsBoardLocal
			{
				Xmm = 0f,
				Ymm = 0f
			};
		case 25:
			return new DartsBoardLocal
			{
				Xmm = 0f,
				Ymm = (float)(((double)geometry.InnerBullRadiusMm + (double)geometry.OuterBullRadiusMm) * 0.5)
			};
		default:
		{
			int num = 0;
			while (num < geometry.SectorOrderClockwise.Count)
			{
				int num2 = geometry.SectorOrderClockwise[num];
				double num3 = ((double)geometry.OuterBullRadiusMm + (double)geometry.TripleInnerMm) * 0.5;
				if (rawScore == num2 * 3)
				{
					num3 = ((double)geometry.TripleInnerMm + (double)geometry.TripleOuterMm) * 0.5;
				}
				else if (rawScore == num2 * 2)
				{
					num3 = ((double)geometry.DoubleInnerMm + (double)geometry.DoubleOuterMm) * 0.5;
				}
				else if (rawScore != num2)
				{
					num++;
					continue;
				}
				double num4 = (double)num * (Math.PI / 10.0);
				return new DartsBoardLocal
				{
					Xmm = (float)(Math.Sin(num4) * num3),
					Ymm = (float)(Math.Cos(num4) * num3)
				};
			}
			return null;
		}
		}
	}

	public static bool CanScoreWithSingleDart(int rawScore, DartsBoardGeometryConfig geometry)
	{
		if (rawScore == 25 || rawScore == 50)
		{
			return true;
		}
		foreach (int item in geometry.SectorOrderClockwise)
		{
			if (rawScore == item || rawScore == item * 2 || rawScore == item * 3)
			{
				return true;
			}
		}
		return false;
	}

	public static DartsBoardLocal? CreateCanonicalPoint(EDartsRegion region, int sectorBaseScore, DartsBoardGeometryConfig geometry)
	{
		switch (region)
		{
		case EDartsRegion.Miss:
			return CreateCanonicalPointForScore(0, geometry);
		case EDartsRegion.InnerBull:
			return new DartsBoardLocal
			{
				Xmm = 0f,
				Ymm = 0f
			};
		case EDartsRegion.OuterBull:
			return new DartsBoardLocal
			{
				Xmm = 0f,
				Ymm = (geometry.InnerBullRadiusMm + geometry.OuterBullRadiusMm) * 0.5f
			};
		default:
		{
			if (sectorBaseScore < 1 || sectorBaseScore > 20)
			{
				return null;
			}
			int num = geometry.SectorOrderClockwise.IndexOf(sectorBaseScore);
			if (num < 0)
			{
				return null;
			}
			float num2 = region switch
			{
				EDartsRegion.Single => (geometry.OuterBullRadiusMm + geometry.TripleInnerMm) * 0.5f, 
				EDartsRegion.Double => (geometry.DoubleInnerMm + geometry.DoubleOuterMm) * 0.5f, 
				EDartsRegion.Triple => (geometry.TripleInnerMm + geometry.TripleOuterMm) * 0.5f, 
				_ => -1f, 
			};
			if (num2 < 0f)
			{
				return null;
			}
			double num3 = (double)num * (Math.PI / 10.0);
			return new DartsBoardLocal
			{
				Xmm = (float)(Math.Sin(num3) * (double)num2),
				Ymm = (float)(Math.Cos(num3) * (double)num2)
			};
		}
		}
	}

	public static DartsBoardLocal? CreateCanonicalPoint(EDartsRadialBand radialBand, int sectorBaseScore, DartsBoardGeometryConfig geometry)
	{
		switch (radialBand)
		{
		case EDartsRadialBand.Miss:
			return CreateCanonicalPointForScore(0, geometry);
		case EDartsRadialBand.InnerBull:
			return new DartsBoardLocal
			{
				Xmm = 0f,
				Ymm = 0f
			};
		case EDartsRadialBand.OuterBull:
			return new DartsBoardLocal
			{
				Xmm = 0f,
				Ymm = (geometry.InnerBullRadiusMm + geometry.OuterBullRadiusMm) * 0.5f
			};
		default:
		{
			if (sectorBaseScore < 1 || sectorBaseScore > 20)
			{
				return null;
			}
			int num = geometry.SectorOrderClockwise.IndexOf(sectorBaseScore);
			if (num < 0)
			{
				return null;
			}
			float num2 = radialBand switch
			{
				EDartsRadialBand.InnerSingle => (geometry.OuterBullRadiusMm + geometry.TripleInnerMm) * 0.5f, 
				EDartsRadialBand.Triple => (geometry.TripleInnerMm + geometry.TripleOuterMm) * 0.5f, 
				EDartsRadialBand.OuterSingle => (geometry.TripleOuterMm + geometry.DoubleInnerMm) * 0.5f, 
				EDartsRadialBand.Double => (geometry.DoubleInnerMm + geometry.DoubleOuterMm) * 0.5f, 
				_ => -1f, 
			};
			if (num2 < 0f)
			{
				return null;
			}
			double num3 = (double)num * (Math.PI / 10.0);
			return new DartsBoardLocal
			{
				Xmm = (float)(Math.Sin(num3) * (double)num2),
				Ymm = (float)(Math.Cos(num3) * (double)num2)
			};
		}
		}
	}

	public static DartsTargetZone[] BuildCanonicalScoringZones(DartsBoardGeometryConfig geometry)
	{
		DartsTargetZone[] array = new DartsTargetZone[62];
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			EDartsRegion region = i switch
			{
				0 => EDartsRegion.Triple, 
				1 => EDartsRegion.Double, 
				_ => EDartsRegion.Single, 
			};
			for (int num2 = 20; num2 >= 1; num2--)
			{
				DartsBoardLocal value = CreateCanonicalPoint(region, num2, geometry).Value;
				DartsHitResult dartsHitResult = ScoreBoardLocal(value, geometry);
				array[num++] = new DartsTargetZone(dartsHitResult.Region, dartsHitResult.SectorBaseScore, dartsHitResult.RawScore, value);
			}
		}
		DartsBoardLocal value2 = CreateCanonicalPoint(EDartsRegion.InnerBull, 50, geometry).Value;
		array[num++] = new DartsTargetZone(EDartsRegion.InnerBull, 50, 50, value2);
		DartsBoardLocal value3 = CreateCanonicalPoint(EDartsRegion.OuterBull, 25, geometry).Value;
		array[num] = new DartsTargetZone(EDartsRegion.OuterBull, 25, 25, value3);
		Array.Sort(array, (DartsTargetZone left, DartsTargetZone right) => right.RawScore.CompareTo(left.RawScore));
		return array;
	}

	private static double NormalizeAngle(double angle)
	{
		return (angle % (Math.PI * 2.0) + Math.PI * 2.0) % (Math.PI * 2.0);
	}
}
