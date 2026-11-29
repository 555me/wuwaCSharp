namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolPositionRefreshTriggerT
{
	public EPatrolPositionRefreshTriggerType Type { get; set; }

	public IPatrolPositionRefreshTriggerT()
	{
		Type = EPatrolPositionRefreshTriggerType.EntityAwake;
	}
}
