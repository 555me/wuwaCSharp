namespace CSharpScript.Game.NewWorld.Character.Common.Controller;

public class ProjectileJumpConfig : IProjectileJumpConfig
{
	public required float BaseJumpHeight { get; set; }

	public required float BaseJumpDistanceRate { get; set; }

	public required float MaxJumpDistance { get; set; }

	public required float MaxJumpHeight { get; set; }

	public required float JumpAcceleration { get; set; }

	public required float TargetSpeedForJump { get; set; }

	public required float AllTimeForJump { get; set; }

	public required float JumpBlendTime { get; set; }
}
