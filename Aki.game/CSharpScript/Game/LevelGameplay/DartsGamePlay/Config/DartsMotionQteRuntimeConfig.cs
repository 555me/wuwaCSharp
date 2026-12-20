namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsMotionQteRuntimeConfig
{
	public required float GamepadAimScale { get; init; }

	public required float MobileAimScale { get; init; }

	public required float AimDeadZone { get; init; }

	public required float RandomInitialRadiusMinMm { get; init; }

	public required float RandomInitialRadiusMaxMm { get; init; }

	public required float RandomMoveSpeedMouseMmPerSecond { get; init; }

	public required float RandomMoveSpeedJoystickMmPerSecond { get; init; }

	public required float RandomDirectionIntervalMinSeconds { get; init; }

	public required float RandomDirectionIntervalMaxSeconds { get; init; }

	public required float RandomTurnSpeedDegreesPerSecond { get; init; }

	public required float RandomDirectionMaxChangeDegrees { get; init; }

	public required float RandomBoundarySteerDistanceMm { get; init; }

	public required float MouseDeltaSensitivityMm { get; init; }

	public required float MouseInputWeight { get; init; }

	public required float MouseIntentHoldSeconds { get; init; }

	public required float GamepadInputWeight { get; init; }

	public required float MobileInputWeight { get; init; }

	public required float StickResponseExponent { get; init; }

	public required float FullPullBlendStart { get; init; }

	public required float SnapToRandomSpeedMmPerSecond { get; init; }

	public required float SnapDistanceEpsilonMm { get; init; }

	public required float AimSimulationStepSeconds { get; init; }

	public required float PerfectWindowRatio { get; init; }

	public required float GoodWindowRatio { get; init; }

	public required float QteCycleDurationSeconds { get; init; }

	public required float ScatterRadiusPerfectMm { get; init; }

	public required float ScatterRadiusGoodMm { get; init; }

	public required float ScatterRadiusBadMm { get; init; }
}
