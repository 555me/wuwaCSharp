using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class DollGrabShowcaseComponent : IComponentBase
{
	private IDollGrabShowcaseComponent Instance;

	private IDollGrabShowcaseDollCameraConfig? _CameraConfigCache;

	private bool _CameraConfigInited;

	private List<IShowcaseDeliveryReward>? _DeliveryRewardsCache;

	private bool _DeliveryRewardsInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual EDollGrabShowcaseBelongType BelongType => (EDollGrabShowcaseBelongType)Instance.BelongType;

	public virtual int? BindInfiniteModeDollGrabEntityId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.BindInfiniteModeDollGrabEntityId;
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
			_CameraConfigCache = IDollGrabShowcaseDollCameraConfig.Create(Instance.CameraConfig);
			return _CameraConfigCache;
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
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int deliveryRewardsLength = Instance.DeliveryRewardsLength;
			_DeliveryRewardsCache = new List<IShowcaseDeliveryReward>(deliveryRewardsLength);
			for (int i = 0; i < deliveryRewardsLength; i++)
			{
				_DeliveryRewardsCache.Add(IShowcaseDeliveryReward.Create(Instance.DeliveryRewards(i)));
			}
			return _DeliveryRewardsCache;
		}
	}

	public static DollGrabShowcaseComponent Create(IDollGrabShowcaseComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DollGrabShowcaseComponent
		{
			Instance = instance.Value
		};
	}
}
