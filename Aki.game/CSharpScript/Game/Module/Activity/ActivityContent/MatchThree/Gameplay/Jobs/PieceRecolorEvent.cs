using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public struct PieceRecolorEvent(GridPosition pos, EPieceType fromType, EPieceType toType, Piece piece, ESkillRecolorPresentation presentation)
{
	public GridPosition Pos = pos;

	public EPieceType FromType = fromType;

	public EPieceType ToType = toType;

	public Piece Piece = piece;

	public ESkillRecolorPresentation Presentation = presentation;
}
