namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IDateTimeT
{
	public int Hours { get; set; }

	public int Minutes { get; set; }

	public int Days { get; set; }

	public byte NullMask { get; set; }

	public IDateTimeT()
	{
		Hours = 0;
		Minutes = 0;
		Days = 0;
		NullMask = 0;
	}
}
