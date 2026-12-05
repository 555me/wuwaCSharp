namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class HorizontalProjectileRailDataImpl : IHorizontalProjectileRailData, IRailParam, IConnectionRailData
{
	public ERailMoveType RailType { get; set; }

	public ERailJumpType JumpType { get; set; }

	public Vector RotatorFixedDirection { get; set; } = Vector.Create();

	public int ConnectionNextRail { get; set; }

	public float ConnectionStartDistance { get; set; }
}
