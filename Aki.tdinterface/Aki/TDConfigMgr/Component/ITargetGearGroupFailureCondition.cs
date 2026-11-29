using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITargetGearGroupFailureCondition
{
	protected Aki.TDConfigMgr.Component.Fb.ITargetGearGroupFailureCondition? FbInstance;

	protected ITargetGearGroupFailureCondition_SetValue? PocoInterface;

	public virtual ETargetGearGroupFailureCondition Type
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

	private ITargetGearGroupFailureCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITargetGearGroupFailureCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITargetGearGroupFailureCondition_SetValue());
	}

	public static ITargetGearGroupFailureCondition Create(Aki.TDConfigMgr.Component.Fb.ITargetGearGroupFailureCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITargetGearGroupFailureCondition
		{
			FbInstance = instance
		};
	}

	public static ITargetGearGroupFailureCondition CreateFromSetValue(ITargetGearGroupFailureCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITargetGearGroupFailureCondition
		{
			PocoInterface = value
		};
	}

	public ITargetGearGroupFailureCondition_SetValue ToSetValue()
	{
		return new ITargetGearGroupFailureCondition_SetValue
		{
			Type = Type
		};
	}
}
