namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareFishingPrestigeLevelConditionT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public int PrestigeLevel { get; set; }

	public ICompareFishingPrestigeLevelConditionT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		PrestigeLevel = 0;
	}
}
