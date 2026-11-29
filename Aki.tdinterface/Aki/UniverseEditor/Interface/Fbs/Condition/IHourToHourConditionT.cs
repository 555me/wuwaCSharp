namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IHourToHourConditionT
{
	public ECondition Type { get; set; }

	public IHourT Start { get; set; }

	public IHourT End { get; set; }

	public ECompare Compare { get; set; }

	public IHourToHourConditionT()
	{
		Type = ECondition.CompareVar;
		Start = null;
		End = null;
		Compare = ECompare.Eq;
	}
}
