namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFixedDateTimeT
{
	public int Hours { get; set; }

	public int Minutes { get; set; }

	public int Seconds { get; set; }

	public IFixedDateTimeT()
	{
		Hours = 0;
		Minutes = 0;
		Seconds = 0;
	}
}
