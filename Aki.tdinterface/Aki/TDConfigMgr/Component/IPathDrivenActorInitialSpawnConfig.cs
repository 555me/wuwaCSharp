using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPathDrivenActorInitialSpawnConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IPathDrivenActorInitialSpawnConfig? FbInstance;

	protected IPathDrivenActorInitialSpawnConfig_SetValue? PocoInterface;

	private List<IPathDrivenActorInitialSpawnHandle>? _InitialSpawnHandlesCache;

	private bool _InitialSpawnHandlesInited;

	public virtual bool EnableInitialSpawn
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableInitialSpawn;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.EnableInitialSpawn;
		}
		set
		{
			GetOrCreatePoco().EnableInitialSpawn = value;
		}
	}

	public virtual List<IPathDrivenActorInitialSpawnHandle>? InitialSpawnHandles
	{
		get
		{
			if (_InitialSpawnHandlesInited)
			{
				return _InitialSpawnHandlesCache;
			}
			_InitialSpawnHandlesInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IPathDrivenActorInitialSpawnHandle> initialSpawnHandles = FbInstance.InitialSpawnHandles;
				if (initialSpawnHandles != null)
				{
					_InitialSpawnHandlesCache = new List<IPathDrivenActorInitialSpawnHandle>(initialSpawnHandles.Count);
					for (int i = 0; i < initialSpawnHandles.Count; i++)
					{
						_InitialSpawnHandlesCache.Add(IPathDrivenActorInitialSpawnHandle.Create(initialSpawnHandles[i]));
					}
				}
			}
			else
			{
				_InitialSpawnHandlesCache = PocoInterface?.InitialSpawnHandles;
			}
			return _InitialSpawnHandlesCache;
		}
		set
		{
			GetOrCreatePoco().InitialSpawnHandles = value;
			_InitialSpawnHandlesInited = false;
		}
	}

	private IPathDrivenActorInitialSpawnConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPathDrivenActorInitialSpawnConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPathDrivenActorInitialSpawnConfig_SetValue());
	}

	public static IPathDrivenActorInitialSpawnConfig Create(Aki.TDConfigMgr.Component.Fb.IPathDrivenActorInitialSpawnConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPathDrivenActorInitialSpawnConfig
		{
			FbInstance = instance
		};
	}

	public static IPathDrivenActorInitialSpawnConfig CreateFromSetValue(IPathDrivenActorInitialSpawnConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPathDrivenActorInitialSpawnConfig
		{
			PocoInterface = value
		};
	}

	public IPathDrivenActorInitialSpawnConfig_SetValue ToSetValue()
	{
		return new IPathDrivenActorInitialSpawnConfig_SetValue
		{
			EnableInitialSpawn = EnableInitialSpawn,
			InitialSpawnHandles = InitialSpawnHandles
		};
	}
}
