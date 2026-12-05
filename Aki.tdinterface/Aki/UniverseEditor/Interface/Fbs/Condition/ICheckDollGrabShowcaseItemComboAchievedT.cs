namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckDollGrabShowcaseItemComboAchievedT
{
	public ECondition Type { get; set; }

	public int ShowcaseEntityId { get; set; }

	public ECompare Compare { get; set; }

	public int Count { get; set; }

	public ICheckDollGrabShowcaseItemComboAchievedT()
	{
		Type = ECondition.CompareVar;
		ShowcaseEntityId = 0;
		Compare = ECompare.Eq;
		Count = 0;
	}
}
