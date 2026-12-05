namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public interface IRailParam
{
	ERailMoveType RailType { get; set; }

	ERailJumpType JumpType { get; set; }
}
