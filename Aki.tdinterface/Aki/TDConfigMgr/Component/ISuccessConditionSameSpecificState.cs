using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISuccessConditionSameSpecificState : ITargetGearGroupSuccessContdion
{
	protected new Aki.TDConfigMgr.Component.Fb.ISuccessConditionSameSpecificState? FbInstance;

	protected new ISuccessConditionSameSpecificState_SetValue? PocoInterface;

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

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private ISuccessConditionSameSpecificState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISuccessConditionSameSpecificState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISuccessConditionSameSpecificState_SetValue());
	}

	public static ISuccessConditionSameSpecificState Create(Aki.TDConfigMgr.Component.Fb.ISuccessConditionSameSpecificState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISuccessConditionSameSpecificState
		{
			FbInstance = instance
		};
	}

	public static ISuccessConditionSameSpecificState CreateFromSetValue(ISuccessConditionSameSpecificState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISuccessConditionSameSpecificState
		{
			PocoInterface = value
		};
	}

	public new ISuccessConditionSameSpecificState_SetValue ToSetValue()
	{
		return new ISuccessConditionSameSpecificState_SetValue
		{
			Type = Type,
			State = State
		};
	}
}
