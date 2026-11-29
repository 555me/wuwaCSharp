namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolPositionRefreshOnEntityVisibilityShownT
{
	public EPatrolPositionRefreshTriggerType Type { get; set; }

	public IPatrolPositionRefreshOnEntityVisibilityShownT()
	{
		Type = EPatrolPositionRefreshTriggerType.EntityAwake;
	}
}
