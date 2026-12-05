using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRefreshConditionBase
{
	protected Aki.TDConfigMgr.Component.Fb.IRefreshConditionBase? FbInstance;

	protected IRefreshConditionBase_SetValue? PocoInterface;

	public virtual ERewardDropType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERewardDropType.Death;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRefreshConditionBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRefreshConditionBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRefreshConditionBase_SetValue());
	}

	public static IRefreshConditionBase Create(Aki.TDConfigMgr.Component.Fb.IRefreshConditionBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRefreshConditionBase
		{
			FbInstance = instance
		};
	}

	public static IRefreshConditionBase CreateFromSetValue(IRefreshConditionBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRefreshConditionBase
		{
			PocoInterface = value
		};
	}

	public IRefreshConditionBase_SetValue ToSetValue()
	{
		return new IRefreshConditionBase_SetValue
		{
			Type = Type
		};
	}
}
