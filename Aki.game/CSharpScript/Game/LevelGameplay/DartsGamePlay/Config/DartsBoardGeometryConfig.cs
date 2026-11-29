using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsBoardGeometryConfig
{
	public required float BoardDiameterMm { get; init; }

	public required float BoardRadiusMm { get; init; }

	public required float InnerBullRadiusMm { get; init; }

	public required float OuterBullRadiusMm { get; init; }

	public required float TripleInnerMm { get; init; }

	public required float TripleOuterMm { get; init; }

	public required float DoubleInnerMm { get; init; }

	public required float DoubleOuterMm { get; init; }

	public required float BoundaryEpsilonMm { get; init; }

	public required float CanonicalPointBoundaryPaddingMm { get; init; }

	public required List<int> SectorOrderClockwise { get; init; }
}
