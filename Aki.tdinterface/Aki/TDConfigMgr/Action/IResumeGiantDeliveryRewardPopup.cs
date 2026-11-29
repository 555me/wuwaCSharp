using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IResumeGiantDeliveryRewardPopup : IResumeSystemRewardPopupType
{
	protected new Aki.TDConfigMgr.Action.Fb.IResumeGiantDeliveryRewardPopup? FbInstance;

	protected new IResumeGiantDeliveryRewardPopup_SetValue? PocoInterface;

	public override ESystemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESystemType.Shop;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IResumeGiantDeliveryRewardPopup_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IResumeGiantDeliveryRewardPopup 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IResumeGiantDeliveryRewardPopup_SetValue());
	}

	public static IResumeGiantDeliveryRewardPopup Create(Aki.TDConfigMgr.Action.Fb.IResumeGiantDeliveryRewardPopup? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IResumeGiantDeliveryRewardPopup
		{
			FbInstance = instance
		};
	}

	public static IResumeGiantDeliveryRewardPopup CreateFromSetValue(IResumeGiantDeliveryRewardPopup_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IResumeGiantDeliveryRewardPopup
		{
			PocoInterface = value
		};
	}

	public new IResumeGiantDeliveryRewardPopup_SetValue ToSetValue()
	{
		return new IResumeGiantDeliveryRewardPopup_SetValue
		{
			Type = Type
		};
	}
}
