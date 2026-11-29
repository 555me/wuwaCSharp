using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayerNewSplineMoveTarget : INewSplineMoveTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayerNewSplineMoveTarget? FbInstance;

	protected new IPlayerNewSplineMoveTarget_SetValue? PocoInterface;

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

	private IPlayerNewSplineMoveTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayerNewSplineMoveTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerNewSplineMoveTarget_SetValue());
	}

	public static IPlayerNewSplineMoveTarget Create(Aki.TDConfigMgr.Action.Fb.IPlayerNewSplineMoveTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerNewSplineMoveTarget
		{
			FbInstance = instance
		};
	}

	public static IPlayerNewSplineMoveTarget CreateFromSetValue(IPlayerNewSplineMoveTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerNewSplineMoveTarget
		{
			PocoInterface = value
		};
	}

	public new IPlayerNewSplineMoveTarget_SetValue ToSetValue()
	{
		return new IPlayerNewSplineMoveTarget_SetValue
		{
			Type = Type
		};
	}
}
