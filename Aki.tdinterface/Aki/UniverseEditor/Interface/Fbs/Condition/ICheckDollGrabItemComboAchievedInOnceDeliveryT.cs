namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDollGrabItemComboAchievedInOnceDeliveryT
{
	public ECondition Type { get; set; }

	public int ShowcaseEntityId { get; set; }

	public ICheckDollGrabItemComboAchievedInOnceDeliveryT()
	{
		Type = ECondition.CompareVar;
		ShowcaseEntityId = 0;
	}
}
