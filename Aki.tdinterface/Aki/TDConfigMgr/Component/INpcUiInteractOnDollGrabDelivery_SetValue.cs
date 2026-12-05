namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnDollGrabDelivery_SetValue
{
	public ENpcUiInteractType Type;

	public IOnDollGrabDeliveryPerform OnFirstAchievementPerform;

	public IOnDollGrabDeliveryPerform OnSubsequentAchievementPerform;

	public IOnDollGrabDeliveryPerform OnNeverAchievementPerform;

	public IOnDollGrabDeliveryPerform OnAlreadyAchievementPerform;
}
