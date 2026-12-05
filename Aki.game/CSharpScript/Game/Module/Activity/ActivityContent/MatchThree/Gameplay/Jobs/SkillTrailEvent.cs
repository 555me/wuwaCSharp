using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public struct SkillTrailEvent(GridPosition target, ESkillTrailType type, Piece piece)
{
	public GridPosition Target = target;

	public ESkillTrailType Type = type;

	public Piece Piece = piece;
}
