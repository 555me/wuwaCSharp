namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class CableWayRailDataImpl : ICableWayRailData, IRailParam
{
	public ERailMoveType RailType { get; set; }

	public ERailJumpType JumpType { get; set; }
}
