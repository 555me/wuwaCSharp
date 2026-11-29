namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareTimePeriodT
{
	public ECondition Type { get; set; }

	public ECompare Compare { get; set; }

	public ETimePeriod TimePeriod { get; set; }

	public ICompareTimePeriodT()
	{
		Type = ECondition.CompareVar;
		Compare = ECompare.Eq;
		TimePeriod = ETimePeriod.DayTime;
	}
}
