using Aki.UniverseEditor.Interface.Fbs.Match;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcMoveStateT
{
	public EPatrolMoveState MoveState { get; set; }

	public ECharPositionStateType CharPositionState { get; set; }

	public int MoveSpeed { get; set; }

	public bool UseAbpMappingSpeed { get; set; }

	public byte NullMask { get; set; }

	public IPasserbyNpcMoveStateT()
	{
		MoveState = EPatrolMoveState.None;
		CharPositionState = ECharPositionStateType.Ground;
		MoveSpeed = 0;
		UseAbpMappingSpeed = false;
		NullMask = 0;
	}
}
