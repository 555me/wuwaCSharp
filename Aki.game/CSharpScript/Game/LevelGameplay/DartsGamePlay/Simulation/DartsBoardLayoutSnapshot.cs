using System;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

public class DartsBoardLayoutSnapshot
{
	public required int Generation { get; init; }

	public required float LogicalBoardRadiusMm { get; init; }

	public required float ModelOuterRadiusMm { get; init; }

	public required float ModelDecorationOuterRadiusMm { get; init; }

	public required float CameraFovDegrees { get; init; }

	public required float ProjectionTolerancePx { get; init; }

	public required float ProjectionToleranceRatio { get; init; }

	public required DartsScreenGeometry ScreenGeometry { get; init; }

	public required DartsBoardFrame BoardFrame { get; init; }

	public float EffectiveProjectionTolerancePx => MathF.Max(ProjectionTolerancePx, ScreenGeometry.RadiusPx * ProjectionToleranceRatio);
}
