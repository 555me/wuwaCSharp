using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public struct PieceAttachEvent(GridPosition pos, Piece piece)
{
	public GridPosition Pos = pos;

	public Piece Piece = piece;
}
