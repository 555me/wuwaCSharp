namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IHourToHourT
{
	public IHourT Start { get; set; }

	public IHourT End { get; set; }

	public IHourToHourT()
	{
		Start = null;
		End = null;
	}
}
