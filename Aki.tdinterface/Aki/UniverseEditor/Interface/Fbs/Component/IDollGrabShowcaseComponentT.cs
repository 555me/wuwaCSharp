using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDollGrabShowcaseComponentT
{
	public bool Disabled { get; set; }

	public EDollGrabShowcaseBelongType BelongType { get; set; }

	public int BindInfiniteModeDollGrabEntityId { get; set; }

	public IDollGrabShowcaseDollCameraConfigT CameraConfig { get; set; }

	public List<IShowcaseDeliveryRewardT> DeliveryRewards { get; set; }

	public byte NullMask { get; set; }

	public IDollGrabShowcaseComponentT()
	{
		Disabled = false;
		BelongType = EDollGrabShowcaseBelongType.LandOfXuanfang;
		BindInfiniteModeDollGrabEntityId = 0;
		CameraConfig = null;
		DeliveryRewards = null;
		NullMask = 0;
	}
}
