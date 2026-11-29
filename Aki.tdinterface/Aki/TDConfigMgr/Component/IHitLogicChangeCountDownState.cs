using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHitLogicChangeCountDownState : IHitLogicType
{
	protected new Aki.TDConfigMgr.Component.Fb.IHitLogicChangeCountDownState? FbInstance;

	protected new IHitLogicChangeCountDownState_SetValue? PocoInterface;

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

	private IHitLogicChangeCountDownState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHitLogicChangeCountDownState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHitLogicChangeCountDownState_SetValue());
	}

	public static IHitLogicChangeCountDownState Create(Aki.TDConfigMgr.Component.Fb.IHitLogicChangeCountDownState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHitLogicChangeCountDownState
		{
			FbInstance = instance
		};
	}

	public static IHitLogicChangeCountDownState CreateFromSetValue(IHitLogicChangeCountDownState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHitLogicChangeCountDownState
		{
			PocoInterface = value
		};
	}

	public new IHitLogicChangeCountDownState_SetValue ToSetValue()
	{
		return new IHitLogicChangeCountDownState_SetValue
		{
			Type = Type
		};
	}
}
