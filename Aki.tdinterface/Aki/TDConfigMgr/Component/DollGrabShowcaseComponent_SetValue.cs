using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class DollGrabShowcaseComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public EDollGrabShowcaseBelongType BelongType;

	public int? BindInfiniteModeDollGrabEntityId;

	public IDollGrabShowcaseDollCameraConfig? CameraConfig;

	public List<IShowcaseDeliveryReward>? DeliveryRewards;
}
