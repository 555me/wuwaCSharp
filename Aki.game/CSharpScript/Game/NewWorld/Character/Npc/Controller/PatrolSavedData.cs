namespace CSharpScript.Game.NewWorld.Character.Npc.Controller;

public class PatrolSavedData
{
	public int SplineId;

	public int PointId = -1;

	public bool Direction;

	public EPatrolState State;

	public string PatrolState = "";

	public int ActionIndex;

	public int ActionType;

	public bool IsValid()
	{
		if (SplineId != 0 && PointId != -1)
		{
			return PatrolState != "";
		}
		return false;
	}

	public PatrolSavedData DeepCopy()
	{
		return new PatrolSavedData
		{
			SplineId = SplineId,
			PointId = PointId,
			Direction = Direction,
			State = State,
			PatrolState = PatrolState,
			ActionIndex = ActionIndex,
			ActionType = ActionType
		};
	}
}
