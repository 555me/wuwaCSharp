using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPathDrivenActorInitialSpawnHandle
{
	protected Aki.TDConfigMgr.Component.Fb.IPathDrivenActorInitialSpawnHandle? FbInstance;

	protected IPathDrivenActorInitialSpawnHandle_SetValue? PocoInterface;

	public virtual int Index
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Index;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Index;
		}
		set
		{
			GetOrCreatePoco().Index = value;
		}
	}

	public virtual EPathDrivenActorInitialSpawnHandleType HandleType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HandleType;
			}
			if (PocoInterface == null)
			{
				return EPathDrivenActorInitialSpawnHandleType.WaterBoxStagnation;
			}
			return PocoInterface.HandleType;
		}
		set
		{
			GetOrCreatePoco().HandleType = value;
		}
	}

	private IPathDrivenActorInitialSpawnHandle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPathDrivenActorInitialSpawnHandle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPathDrivenActorInitialSpawnHandle_SetValue());
	}

	public static IPathDrivenActorInitialSpawnHandle Create(Aki.TDConfigMgr.Component.Fb.IPathDrivenActorInitialSpawnHandle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPathDrivenActorInitialSpawnHandle
		{
			FbInstance = instance
		};
	}

	public static IPathDrivenActorInitialSpawnHandle CreateFromSetValue(IPathDrivenActorInitialSpawnHandle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPathDrivenActorInitialSpawnHandle
		{
			PocoInterface = value
		};
	}

	public IPathDrivenActorInitialSpawnHandle_SetValue ToSetValue()
	{
		return new IPathDrivenActorInitialSpawnHandle_SetValue
		{
			Index = Index,
			HandleType = HandleType
		};
	}
}
