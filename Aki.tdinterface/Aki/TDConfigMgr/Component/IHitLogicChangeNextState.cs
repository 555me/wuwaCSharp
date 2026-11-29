using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitLogicChangeNextState : IHitLogicType
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitLogicChangeNextState? FbInstance;

	protected new IHitLogicChangeNextState_SetValue? PocoInterface;

	public override EHitLogicType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHitLogicType.ChangeNextState;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IHitLogicChangeNextState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitLogicChangeNextState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitLogicChangeNextState_SetValue());
	}

	public static IHitLogicChangeNextState Create(Aki.TDConfigMgr.Component.Fb.IHitLogicChangeNextState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitLogicChangeNextState
		{
			FbInstance = instance
		};
	}

	public static IHitLogicChangeNextState CreateFromSetValue(IHitLogicChangeNextState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitLogicChangeNextState
		{
			PocoInterface = value
		};
	}

	public new IHitLogicChangeNextState_SetValue ToSetValue()
	{
		return new IHitLogicChangeNextState_SetValue
		{
			Type = Type
		};
	}
}
