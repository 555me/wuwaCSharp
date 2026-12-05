using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISuccessConditionSameArbitraryState : ITargetGearGroupSuccessContdion
{
	protected new Aki.TDConfigMgr.Component.Fb.ISuccessConditionSameArbitraryState? FbInstance;

	protected new ISuccessConditionSameArbitraryState_SetValue? PocoInterface;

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

	private ISuccessConditionSameArbitraryState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISuccessConditionSameArbitraryState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISuccessConditionSameArbitraryState_SetValue());
	}

	public static ISuccessConditionSameArbitraryState Create(Aki.TDConfigMgr.Component.Fb.ISuccessConditionSameArbitraryState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISuccessConditionSameArbitraryState
		{
			FbInstance = instance
		};
	}

	public static ISuccessConditionSameArbitraryState CreateFromSetValue(ISuccessConditionSameArbitraryState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISuccessConditionSameArbitraryState
		{
			PocoInterface = value
		};
	}

	public new ISuccessConditionSameArbitraryState_SetValue ToSetValue()
	{
		return new ISuccessConditionSameArbitraryState_SetValue
		{
			Type = Type
		};
	}
}
