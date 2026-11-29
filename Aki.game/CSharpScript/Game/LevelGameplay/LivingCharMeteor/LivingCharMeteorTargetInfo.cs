using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LivingCharMeteor;

internal class LivingCharMeteorTargetInfo
{
	public required Entity Entity { get; set; }

	public required AActor Actor { get; set; }

	public double ScreenDistSquared { get; set; }

	public double DistanceSquared { get; set; }
}
