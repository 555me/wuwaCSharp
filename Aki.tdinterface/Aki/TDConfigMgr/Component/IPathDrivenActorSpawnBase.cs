using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPathDrivenActorSpawnBase
{
	protected Aki.TDConfigMgr.Component.Fb.IPathDrivenActorSpawnBase? FbInstance;

	protected IPathDrivenActorSpawnBase_SetValue? PocoInterface;

	public virtual EPathDrivenActorSpawnType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPathDrivenActorSpawnType.IntervalSplineSpawn;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPathDrivenActorSpawnBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IPathDrivenActorSpawnBase_SetValue());
	}

	public static IPathDrivenActorSpawnBase Create(Aki.TDConfigMgr.Component.Fb.IPathDrivenActorSpawnBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPathDrivenActorSpawnBase
		{
			FbInstance = instance
		};
	}

	public static IPathDrivenActorSpawnBase CreateFromSetValue(IPathDrivenActorSpawnBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPathDrivenActorSpawnBase
		{
			PocoInterface = value
		};
	}

	public IPathDrivenActorSpawnBase_SetValue ToSetValue()
	{
		return new IPathDrivenActorSpawnBase_SetValue
		{
			Type = Type
		};
	}
}
