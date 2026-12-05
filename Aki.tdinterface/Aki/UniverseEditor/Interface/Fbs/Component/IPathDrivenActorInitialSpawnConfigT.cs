using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPathDrivenActorInitialSpawnConfigT
{
	public bool EnableInitialSpawn { get; set; }

	public List<IPathDrivenActorInitialSpawnHandleT> InitialSpawnHandles { get; set; }

	public byte NullMask { get; set; }

	public IPathDrivenActorInitialSpawnConfigT()
	{
		EnableInitialSpawn = false;
		InitialSpawnHandles = null;
		NullMask = 0;
	}
}
