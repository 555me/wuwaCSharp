namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFixedTimeT
{
	public int Hour { get; set; }

	public int Minutes { get; set; }

	public IFixedTimeT()
	{
		Hour = 0;
		Minutes = 0;
	}
}
