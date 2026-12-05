using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFailureConditionArbitraryState : ITargetGearGroupFailureCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IFailureConditionArbitraryState? FbInstance;

	protected new IFailureConditionArbitraryState_SetValue? PocoInterface;

	public override ETargetGearGroupFailureCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetGearGroupFailureCondition.ArbitraryState;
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

	private IFailureConditionArbitraryState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFailureConditionArbitraryState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFailureConditionArbitraryState_SetValue());
	}

	public static IFailureConditionArbitraryState Create(Aki.TDConfigMgr.Component.Fb.IFailureConditionArbitraryState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFailureConditionArbitraryState
		{
			FbInstance = instance
		};
	}

	public static IFailureConditionArbitraryState CreateFromSetValue(IFailureConditionArbitraryState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFailureConditionArbitraryState
		{
			PocoInterface = value
		};
	}

	public new IFailureConditionArbitraryState_SetValue ToSetValue()
	{
		return new IFailureConditionArbitraryState_SetValue
		{
			Type = Type,
			State = State
		};
	}
}
