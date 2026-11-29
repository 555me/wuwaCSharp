namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolPositionRefreshOnEntityAwakeT
{
	public EPatrolPositionRefreshTriggerType Type { get; set; }

	public IPatrolPositionRefreshOnEntityAwakeT()
	{
		Type = EPatrolPositionRefreshTriggerType.EntityAwake;
	}
}
