namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareExploreLevelConditionT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public int Level { get; set; }

	public ICompareExploreLevelConditionT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		Level = 0;
	}
}
