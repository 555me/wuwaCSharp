using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICheckFlowLookAtPlayer : ICheckFlowLookAtTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.ICheckFlowLookAtPlayer? FbInstance;

	protected new ICheckFlowLookAtPlayer_SetValue? PocoInterface;

	public override ECheckFlowLookAtTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECheckFlowLookAtTargetType.Entity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICheckFlowLookAtPlayer_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckFlowLookAtPlayer 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckFlowLookAtPlayer_SetValue());
	}

	public static ICheckFlowLookAtPlayer Create(Aki.TDConfigMgr.Action.Fb.ICheckFlowLookAtPlayer? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckFlowLookAtPlayer
		{
			FbInstance = instance
		};
	}

	public static ICheckFlowLookAtPlayer CreateFromSetValue(ICheckFlowLookAtPlayer_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckFlowLookAtPlayer
		{
			PocoInterface = value
		};
	}

	public new ICheckFlowLookAtPlayer_SetValue ToSetValue()
	{
		return new ICheckFlowLookAtPlayer_SetValue
		{
			Type = Type
		};
	}
}
