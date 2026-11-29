using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class DollGrabShowcaseComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.DollGrabShowcaseComponent? FbInstance;

	protected new DollGrabShowcaseComponent_SetValue? PocoInterface;

	private IDollGrabShowcaseDollCameraConfig _CameraConfigCache;

	private bool _CameraConfigInited;

	private List<IShowcaseDeliveryReward>? _DeliveryRewardsCache;

	private bool _DeliveryRewardsInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual EDollGrabShowcaseBelongType BelongType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BelongType;
			}
			if (PocoInterface == null)
			{
				return EDollGrabShowcaseBelongType.LandOfXuanfang;
			}
			return PocoInterface.BelongType;
		}
		set
		{
			GetOrCreatePoco().BelongType = value;
		}
	}

	public virtual int? BindInfiniteModeDollGrabEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BindInfiniteModeDollGrabEntityId;
			}
			return PocoInterface?.BindInfiniteModeDollGrabEntityId;
		}
		set
		{
			GetOrCreatePoco().BindInfiniteModeDollGrabEntityId = value;
		}
	}

	public virtual IDollGrabShowcaseDollCameraConfig? CameraConfig
	{
		get
		{
			if (_CameraConfigInited)
			{
				return _CameraConfigCache;
			}
			_CameraConfigInited = true;
			if (FbInstance != null)
			{
				_CameraConfigCache = IDollGrabShowcaseDollCameraConfig.Create(FbInstance.CameraConfig);
			}
			else
			{
				_CameraConfigCache = PocoInterface?.CameraConfig;
			}
			return _CameraConfigCache;
		}
		set
		{
			GetOrCreatePoco().CameraConfig = value;
			_CameraConfigInited = false;
		}
	}

	public virtual List<IShowcaseDeliveryReward>? DeliveryRewards
	{
		get
		{
			if (_DeliveryRewardsInited)
			{
				return _DeliveryRewardsCache;
			}
			_DeliveryRewardsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IShowcaseDeliveryReward> deliveryRewards = FbInstance.DeliveryRewards;
				if (deliveryRewards != null)
				{
					_DeliveryRewardsCache = new List<IShowcaseDeliveryReward>(deliveryRewards.Count);
					for (int i = 0; i < deliveryRewards.Count; i++)
					{
						_DeliveryRewardsCache.Add(IShowcaseDeliveryReward.Create(deliveryRewards[i]));
					}
				}
			}
			else
			{
				_DeliveryRewardsCache = PocoInterface?.DeliveryRewards;
			}
			return _DeliveryRewardsCache;
		}
		set
		{
			GetOrCreatePoco().DeliveryRewards = value;
			_DeliveryRewardsInited = false;
		}
	}

	private DollGrabShowcaseComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DollGrabShowcaseComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DollGrabShowcaseComponent_SetValue());
	}

	public static DollGrabShowcaseComponent Create(Aki.TDConfigMgr.Component.Fb.DollGrabShowcaseComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DollGrabShowcaseComponent
		{
			FbInstance = instance
		};
	}

	public static DollGrabShowcaseComponent CreateFromSetValue(DollGrabShowcaseComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DollGrabShowcaseComponent
		{
			PocoInterface = value
		};
	}

	public new DollGrabShowcaseComponent_SetValue ToSetValue()
	{
		return new DollGrabShowcaseComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			BelongType = BelongType,
			BindInfiniteModeDollGrabEntityId = BindInfiniteModeDollGrabEntityId,
			CameraConfig = CameraConfig,
			DeliveryRewards = DeliveryRewards
		};
	}
}
