namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IClockT
{
	public EVisibleCondition Type { get; set; }

	public ECompare Compare { get; set; }

	public int Start { get; set; }

	public int End { get; set; }

	public IClockT()
	{
		Type = EVisibleCondition.Weather;
		Compare = ECompare.Eq;
		Start = 0;
		End = 0;
	}
}
