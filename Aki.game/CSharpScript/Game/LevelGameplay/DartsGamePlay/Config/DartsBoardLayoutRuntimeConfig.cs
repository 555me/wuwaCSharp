namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsBoardLayoutRuntimeConfig
{
	public const float CENTER_NORMALIZED = 0.5f;

	public const float CENTER_VALIDATION_TOLERANCE = 0.0001f;

	public required float LogicalBoardDiameterMm { get; init; }

	public required float ModelOuterDiameterMm { get; init; }

	public required float ModelDecorationOuterDiameterMm { get; init; }

	public required float BoardRadiusRatio { get; init; }

	public required float SafeZonePaddingPx { get; init; }

	public required float BoardCenterNormalizedX { get; init; }

	public required float BoardCenterNormalizedY { get; init; }

	public required float CameraFovDegrees { get; init; }

	public required float ProjectionTolerancePx { get; init; }

	public required float ProjectionToleranceRatio { get; init; }

	public float LogicalBoardRadiusMm => LogicalBoardDiameterMm * 0.5f;

	public float ModelOuterRadiusMm => ModelOuterDiameterMm * 0.5f;

	public float ModelDecorationOuterRadiusMm => ModelDecorationOuterDiameterMm * 0.5f;
}
