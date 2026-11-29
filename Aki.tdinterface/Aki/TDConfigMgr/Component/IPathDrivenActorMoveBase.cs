using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPathDrivenActorMoveBase
{
	protected Aki.TDConfigMgr.Component.Fb.IPathDrivenActorMoveBase? FbInstance;

	protected IPathDrivenActorMoveBase_SetValue? PocoInterface;

	public virtual EPathDrivenActorMoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPathDrivenActorMoveType.Spline;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPathDrivenActorMoveBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPathDrivenActorMoveBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPathDrivenActorMoveBase_SetValue());
	}

	public static IPathDrivenActorMoveBase Create(Aki.TDConfigMgr.Component.Fb.IPathDrivenActorMoveBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPathDrivenActorMoveBase
		{
			FbInstance = instance
		};
	}

	public static IPathDrivenActorMoveBase CreateFromSetValue(IPathDrivenActorMoveBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPathDrivenActorMoveBase
		{
			PocoInterface = value
		};
	}

	public IPathDrivenActorMoveBase_SetValue ToSetValue()
	{
		return new IPathDrivenActorMoveBase_SetValue
		{
			Type = Type
		};
	}
}
