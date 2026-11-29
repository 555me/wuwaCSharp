namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareCalabashLevelConditionT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public int CalabashLevel { get; set; }

	public ICompareCalabashLevelConditionT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		CalabashLevel = 0;
	}
}
