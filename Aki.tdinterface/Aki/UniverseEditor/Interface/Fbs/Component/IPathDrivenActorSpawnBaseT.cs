namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPathDrivenActorSpawnBaseT
{
	public EPathDrivenActorSpawnType Type { get; set; }

	public IPathDrivenActorSpawnBaseT()
	{
		Type = EPathDrivenActorSpawnType.IntervalSplineSpawn;
	}
}
