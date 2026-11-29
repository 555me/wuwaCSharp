using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISuccessConditionCountDownState : ITargetGearGroupSuccessContdion
{
	protected new Aki.TDConfigMgr.Component.Fb.ISuccessConditionCountDownState? FbInstance;

	protected new ISuccessConditionCountDownState_SetValue? PocoInterface;

	public override ETargetGearGroupSuccessCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetGearGroupSuccessCondition.SameSpecificState;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISuccessConditionCountDownState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISuccessConditionCountDownState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISuccessConditionCountDownState_SetValue());
	}

	public static ISuccessConditionCountDownState Create(Aki.TDConfigMgr.Component.Fb.ISuccessConditionCountDownState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISuccessConditionCountDownState
		{
			FbInstance = instance
		};
	}

	public static ISuccessConditionCountDownState CreateFromSetValue(ISuccessConditionCountDownState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISuccessConditionCountDownState
		{
			PocoInterface = value
		};
	}

	public new ISuccessConditionCountDownState_SetValue ToSetValue()
	{
		return new ISuccessConditionCountDownState_SetValue
		{
			Type = Type
		};
	}
}
