using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IShowcaseDeliveryReward
{
	protected Aki.TDConfigMgr.Component.Fb.IShowcaseDeliveryReward? FbInstance;

	protected IShowcaseDeliveryReward_SetValue? PocoInterface;

	public virtual int AchievedDollCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AchievedDollCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AchievedDollCount;
		}
		set
		{
			GetOrCreatePoco().AchievedDollCount = value;
		}
	}

	public virtual int DropId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DropId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.DropId;
		}
		set
		{
			GetOrCreatePoco().DropId = value;
		}
	}

	private IShowcaseDeliveryReward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowcaseDeliveryReward 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowcaseDeliveryReward_SetValue());
	}

	public static IShowcaseDeliveryReward Create(Aki.TDConfigMgr.Component.Fb.IShowcaseDeliveryReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowcaseDeliveryReward
		{
			FbInstance = instance
		};
	}

	public static IShowcaseDeliveryReward CreateFromSetValue(IShowcaseDeliveryReward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowcaseDeliveryReward
		{
			PocoInterface = value
		};
	}

	public IShowcaseDeliveryReward_SetValue ToSetValue()
	{
		return new IShowcaseDeliveryReward_SetValue
		{
			AchievedDollCount = AchievedDollCount,
			DropId = DropId
		};
	}
}
