namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum IPatrolPositionRefreshTrigger_Union : byte
{
	NONE,
	IPatrolPositionRefreshTrigger,
	IPatrolPositionRefreshOnEntityAwake,
	IPatrolPositionRefreshOnEntityVisibilityShown
}
