using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFailureConditionSequentialState : ITargetGearGroupFailureCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IFailureConditionSequentialState? FbInstance;

	protected new IFailureConditionSequentialState_SetValue? PocoInterface;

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

	public virtual List<int> Order
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Order;
			}
			return PocoInterface?.Order;
		}
		set
		{
			GetOrCreatePoco().Order = value;
		}
	}

	private IFailureConditionSequentialState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFailureConditionSequentialState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFailureConditionSequentialState_SetValue());
	}

	public static IFailureConditionSequentialState Create(Aki.TDConfigMgr.Component.Fb.IFailureConditionSequentialState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFailureConditionSequentialState
		{
			FbInstance = instance
		};
	}

	public static IFailureConditionSequentialState CreateFromSetValue(IFailureConditionSequentialState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFailureConditionSequentialState
		{
			PocoInterface = value
		};
	}

	public new IFailureConditionSequentialState_SetValue ToSetValue()
	{
		return new IFailureConditionSequentialState_SetValue
		{
			Type = Type,
			Order = Order
		};
	}
}
