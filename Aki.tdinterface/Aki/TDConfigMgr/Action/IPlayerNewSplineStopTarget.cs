using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayerNewSplineStopTarget : INewSplineStopTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayerNewSplineStopTarget? FbInstance;

	protected new IPlayerNewSplineStopTarget_SetValue? PocoInterface;

	public override ENewSplineMoveTargetType Type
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

	private IPlayerNewSplineStopTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayerNewSplineStopTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerNewSplineStopTarget_SetValue());
	}

	public static IPlayerNewSplineStopTarget Create(Aki.TDConfigMgr.Action.Fb.IPlayerNewSplineStopTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerNewSplineStopTarget
		{
			FbInstance = instance
		};
	}

	public static IPlayerNewSplineStopTarget CreateFromSetValue(IPlayerNewSplineStopTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerNewSplineStopTarget
		{
			PocoInterface = value
		};
	}

	public new IPlayerNewSplineStopTarget_SetValue ToSetValue()
	{
		return new IPlayerNewSplineStopTarget_SetValue
		{
			Type = Type
		};
	}
}
