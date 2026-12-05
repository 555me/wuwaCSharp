namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public struct MechanicTrailEvent(int envId, GridPosition target, EPieceType mechanicType)
{
	public int EnvId = envId;

	public GridPosition Target = target;

	public EPieceType MechanicType = mechanicType;
}
