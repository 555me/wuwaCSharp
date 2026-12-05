using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRewardRefreshConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IRewardRefreshConfig? FbInstance;

	protected IRewardRefreshConfig_SetValue? PocoInterface;

	public virtual IRefreshConditionBase? RefreshCondition
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RefreshCondition;
			}
			return PocoInterface?.RefreshCondition;
		}
		set
		{
			GetOrCreatePoco().RefreshCondition = value;
		}
	}

	public virtual IRefreshRule RefreshType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RefreshType;
			}
			return PocoInterface?.RefreshType;
		}
		set
		{
			GetOrCreatePoco().RefreshType = value;
		}
	}

	public virtual int? MaxCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxCount;
			}
			return PocoInterface?.MaxCount;
		}
		set
		{
			GetOrCreatePoco().MaxCount = value;
		}
	}

	private IRewardRefreshConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRewardRefreshConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRewardRefreshConfig_SetValue());
	}

	public static IRewardRefreshConfig Create(Aki.TDConfigMgr.Component.Fb.IRewardRefreshConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRewardRefreshConfig
		{
			FbInstance = instance
		};
	}

	public static IRewardRefreshConfig CreateFromSetValue(IRewardRefreshConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRewardRefreshConfig
		{
			PocoInterface = value
		};
	}

	public IRewardRefreshConfig_SetValue ToSetValue()
	{
		return new IRewardRefreshConfig_SetValue
		{
			RefreshCondition = RefreshCondition,
			RefreshType = RefreshType,
			MaxCount = MaxCount
		};
	}
}
