using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class PathDrivenActorSpawnerComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public IIntervalSplineSpawn SpawnRule;

	public ITargetEntityType? Target;
}
