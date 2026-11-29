using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPathDrivenActorSpawnerComponentT
{
	public bool Disabled { get; set; }

	public IIntervalSplineSpawnT SpawnRule { get; set; }

	public TTargetEntityUnion Target { get; set; }

	public byte NullMask { get; set; }

	public IPathDrivenActorSpawnerComponentT()
	{
		Disabled = false;
		SpawnRule = null;
		Target = null;
		NullMask = 0;
	}
}
