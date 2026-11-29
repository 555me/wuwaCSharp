namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public class DartsDartRuntimeConfig
{
	public required int DartId { get; init; }

	public required string MeshPath { get; init; }

	public required string HitEffectPath { get; init; }

	public required string TrailEffectPath { get; init; }

	public required float PerfectWindowOverrideRatio { get; init; }

	public required float GoodWindowOverrideRatio { get; init; }

	public required float ScatterRadiusGoodOverrideMm { get; init; }

	public required float ScatterRadiusBadOverrideMm { get; init; }

	public required float RandomMoveSpeedMouseOverride { get; init; }

	public required float RandomMoveSpeedJoystickOverride { get; init; }
}
