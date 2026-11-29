namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareTeammateDieConditionT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public int DieCount { get; set; }

	public ICompareTeammateDieConditionT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		DieCount = 0;
	}
}
