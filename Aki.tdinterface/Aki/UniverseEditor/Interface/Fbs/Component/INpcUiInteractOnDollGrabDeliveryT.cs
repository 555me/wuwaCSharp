namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcUiInteractOnDollGrabDeliveryT
{
	public ENpcUiInteractType Type { get; set; }

	public IOnDollGrabDeliveryPerformT OnFirstAchievementPerform { get; set; }

	public IOnDollGrabDeliveryPerformT OnSubsequentAchievementPerform { get; set; }

	public IOnDollGrabDeliveryPerformT OnNeverAchievementPerform { get; set; }

	public IOnDollGrabDeliveryPerformT OnAlreadyAchievementPerform { get; set; }

	public INpcUiInteractOnDollGrabDeliveryT()
	{
		Type = ENpcUiInteractType.HandInItem;
		OnFirstAchievementPerform = null;
		OnSubsequentAchievementPerform = null;
		OnNeverAchievementPerform = null;
		OnAlreadyAchievementPerform = null;
	}
}
