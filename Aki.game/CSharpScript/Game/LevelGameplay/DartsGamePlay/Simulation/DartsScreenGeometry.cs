namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

public class DartsScreenGeometry
{
	public required DartsRect ViewRect { get; init; }

	public required DartsRect SafeZone { get; init; }

	public required float CenterXpx { get; init; }

	public required float CenterYpx { get; init; }

	public required float RadiusPx { get; init; }

	public required bool WasSafeZoneClamped { get; init; }
}
