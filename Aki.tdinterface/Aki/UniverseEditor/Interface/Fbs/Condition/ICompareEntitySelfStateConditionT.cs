namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareEntitySelfStateConditionT
{
	public ECondition Type { get; set; }

	public string State { get; set; }

	public ECompare Compare { get; set; }

	public ICompareEntitySelfStateConditionT()
	{
		Type = ECondition.CompareVar;
		State = null;
		Compare = ECompare.Eq;
	}
}
