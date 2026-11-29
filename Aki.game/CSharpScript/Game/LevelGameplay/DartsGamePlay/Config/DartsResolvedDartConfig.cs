namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public readonly struct DartsResolvedDartConfig
{
	public required int DartId { get; init; }

	public required float PerfectWindowRatio { get; init; }

	public required float GoodWindowRatio { get; init; }

	public required float ScatterRadiusPerfectMm { get; init; }

	public required float ScatterRadiusGoodMm { get; init; }

	public required float ScatterRadiusBadMm { get; init; }

	public required float RandomMoveSpeedMouseMmPerSecond { get; init; }

	public required float RandomMoveSpeedJoystickMmPerSecond { get; init; }
}
