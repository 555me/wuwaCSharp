using CSharpScript.Game.NewWorld.Character.Common.Controller;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class JumpProjectileRailDataImpl : IJumpProjectileRailData, IRailParam, IConnectionRailData, IJumpProjectileParams
{
	public ERailMoveType RailType { get; set; }

	public ERailJumpType JumpType { get; set; }

	public Vector RotatorFixedDirection { get; set; } = Vector.Create();

	public int ConnectionNextRail { get; set; }

	public float ConnectionStartDistance { get; set; }

	public float Length { get; set; }

	public float AllTime { get; set; }

	public float Height0 { get; set; }

	public float ProjectileA { get; set; }

	public float ProjectileB { get; set; }

	public float LastRate { get; set; }

	public float JumpTime { get; set; }
}
