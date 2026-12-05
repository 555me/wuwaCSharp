namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITimePeriodT
{
	public EVisibleCondition Type { get; set; }

	public ECompare Compare { get; set; }

	public ETimePeriod TimePeriod { get; set; }

	public ITimePeriodT()
	{
		Type = EVisibleCondition.Weather;
		Compare = ECompare.Eq;
		TimePeriod = ETimePeriod.DayTime;
	}
}
