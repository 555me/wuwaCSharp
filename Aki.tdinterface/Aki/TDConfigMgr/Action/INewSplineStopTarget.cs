using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INewSplineStopTarget
{
	protected Aki.TDConfigMgr.Action.Fb.INewSplineStopTarget? FbInstance;

	protected INewSplineStopTarget_SetValue? PocoInterface;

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

	private INewSplineStopTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INewSplineStopTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INewSplineStopTarget_SetValue());
	}

	public static INewSplineStopTarget Create(Aki.TDConfigMgr.Action.Fb.INewSplineStopTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INewSplineStopTarget
		{
			FbInstance = instance
		};
	}

	public static INewSplineStopTarget CreateFromSetValue(INewSplineStopTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INewSplineStopTarget
		{
			PocoInterface = value
		};
	}

	public INewSplineStopTarget_SetValue ToSetValue()
	{
		return new INewSplineStopTarget_SetValue
		{
			Type = Type
		};
	}
}
