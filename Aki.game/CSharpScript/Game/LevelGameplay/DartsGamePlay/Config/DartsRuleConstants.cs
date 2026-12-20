using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsRuleConstants
{
	private const float BOARD_BOUNDARY_EPSILON_MM = 0.001f;

	private const float CANONICAL_POINT_BOUNDARY_PADDING_MM = 2f;

	public static DartsBoardGeometryConfig BuildBoardGeometry(float logicalBoardDiameterMm, float innerBullRadiusMm, float outerBullRadiusMm, float tripleInnerRadiusMm, float tripleOuterRadiusMm, float doubleInnerRadiusMm, float doubleOuterRadiusMm)
	{
		List<int> sectorOrderClockwise = new List<int>
		{
			20, 1, 18, 4, 13, 6, 10, 15, 2, 17,
			3, 19, 7, 16, 8, 11, 14, 9, 12, 5
		};
		return new DartsBoardGeometryConfig
		{
			BoardDiameterMm = logicalBoardDiameterMm,
			BoardRadiusMm = logicalBoardDiameterMm * 0.5f,
			InnerBullRadiusMm = innerBullRadiusMm,
			OuterBullRadiusMm = outerBullRadiusMm,
			TripleInnerMm = tripleInnerRadiusMm,
			TripleOuterMm = tripleOuterRadiusMm,
			DoubleInnerMm = doubleInnerRadiusMm,
			DoubleOuterMm = doubleOuterRadiusMm,
			BoundaryEpsilonMm = 0.001f,
			CanonicalPointBoundaryPaddingMm = 2f,
			SectorOrderClockwise = sectorOrderClockwise
		};
	}

	public static DartsRuleRuntimeConfig BuildRuntimeConfig(Dictionary<EDartsMode, DartsModeRule> modeRules, DartsBoardGeometryConfig boardGeometry)
	{
		DartsRuleRuntimeConfig dartsRuleRuntimeConfig = new DartsRuleRuntimeConfig
		{
			ModeRules = modeRules,
			DartsPerTurn = 3,
			PlayerAlwaysFirst = true,
			StraightOutEnabled = true,
			BustAppliedScore = 0,
			LowTonMin = 100,
			LowTonMax = 149,
			HatTrickMin = 150,
			RoundLimitTieGuardEnabled = true
		};
		int num = 14;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = 0;
		num2++;
		span[num2] = 1;
		num2++;
		span[num2] = 2;
		num2++;
		span[num2] = 3;
		num2++;
		span[num2] = 4;
		num2++;
		span[num2] = 5;
		num2++;
		span[num2] = 6;
		num2++;
		span[num2] = 10;
		num2++;
		span[num2] = 15;
		num2++;
		span[num2] = 20;
		num2++;
		span[num2] = 25;
		num2++;
		span[num2] = 40;
		num2++;
		span[num2] = 50;
		num2++;
		span[num2] = 60;
		dartsRuleRuntimeConfig.FallbackLegalScores = list;
		dartsRuleRuntimeConfig.BoardGeometry = boardGeometry;
		return dartsRuleRuntimeConfig;
	}

	public static DartsFlightConstants BuildFlightConstants()
	{
		return new DartsFlightConstants
		{
			FlightDurationSeconds = 0.35f,
			FlightArcHeight = 20f,
			SpinRateDegreesPerSecond = 720f,
			InsertDepth = 2f
		};
	}
}
