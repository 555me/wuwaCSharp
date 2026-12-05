namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareEntityGroupStateConditionT
{
	public ECondition Type { get; set; }

	public IEntityGroupConditionT GroupCondition { get; set; }

	public ICompareEntityGroupStateConditionT()
	{
		Type = ECondition.CompareVar;
		GroupCondition = null;
	}
}
