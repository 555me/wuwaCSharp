namespace CSharpScript.Game.NewWorld.Character.Common.Controller;

public interface IProjectileJumpConfig
{
	float BaseJumpHeight { get; set; }

	float BaseJumpDistanceRate { get; set; }

	float MaxJumpDistance { get; set; }

	float MaxJumpHeight { get; set; }

	float JumpAcceleration { get; set; }

	float TargetSpeedForJump { get; set; }

	float AllTimeForJump { get; set; }

	float JumpBlendTime { get; set; }
}
