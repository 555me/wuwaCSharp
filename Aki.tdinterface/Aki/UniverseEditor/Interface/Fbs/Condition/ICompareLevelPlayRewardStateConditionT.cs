namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareLevelPlayRewardStateConditionT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public ICompareLevelPlayRewardStateConditionT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
	}
}
