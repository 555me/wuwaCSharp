using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INewSplineMoveTarget
{
	protected Aki.TDConfigMgr.Action.Fb.INewSplineMoveTarget? FbInstance;

	protected INewSplineMoveTarget_SetValue? PocoInterface;

	public virtual ENewSplineMoveTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENewSplineMoveTargetType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INewSplineMoveTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INewSplineMoveTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INewSplineMoveTarget_SetValue());
	}

	public static INewSplineMoveTarget Create(Aki.TDConfigMgr.Action.Fb.INewSplineMoveTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INewSplineMoveTarget
		{
			FbInstance = instance
		};
	}

	public static INewSplineMoveTarget CreateFromSetValue(INewSplineMoveTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INewSplineMoveTarget
		{
			PocoInterface = value
		};
	}

	public INewSplineMoveTarget_SetValue ToSetValue()
	{
		return new INewSplineMoveTarget_SetValue
		{
			Type = Type
		};
	}
}
