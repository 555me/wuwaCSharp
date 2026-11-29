using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPathDrivenActorInitialSpawnConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPathDrivenActorInitialSpawnConfig Instance;

	private List<IPathDrivenActorInitialSpawnHandle>? _InitialSpawnHandlesCache;

	private bool _InitialSpawnHandlesInited;

	public virtual bool EnableInitialSpawn => Instance.EnableInitialSpawn;

	public virtual List<IPathDrivenActorInitialSpawnHandle>? InitialSpawnHandles
	{
		get
		{
			if (_InitialSpawnHandlesInited)
			{
				return _InitialSpawnHandlesCache;
			}
			_InitialSpawnHandlesInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int initialSpawnHandlesLength = Instance.InitialSpawnHandlesLength;
			_InitialSpawnHandlesCache = new List<IPathDrivenActorInitialSpawnHandle>(initialSpawnHandlesLength);
			for (int i = 0; i < initialSpawnHandlesLength; i++)
			{
				_InitialSpawnHandlesCache.Add(IPathDrivenActorInitialSpawnHandle.Create(Instance.InitialSpawnHandles(i)));
			}
			return _InitialSpawnHandlesCache;
		}
	}

	public static IPathDrivenActorInitialSpawnConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IPathDrivenActorInitialSpawnConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPathDrivenActorInitialSpawnConfig
		{
			Instance = instance.Value
		};
	}
}
