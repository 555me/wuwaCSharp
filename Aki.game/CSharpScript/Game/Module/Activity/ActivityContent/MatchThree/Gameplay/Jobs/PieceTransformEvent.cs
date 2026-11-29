using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public struct PieceTransformEvent(GridPosition pos, EPieceType type, Piece piece)
{
	public GridPosition Pos = pos;

	public EPieceType Type = type;

	public Piece Piece = piece;
}
