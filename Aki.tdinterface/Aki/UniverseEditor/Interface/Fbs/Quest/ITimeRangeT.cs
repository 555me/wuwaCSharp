namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITimeRangeT
{
	public IDateTimeT StartTime { get; set; }

	public IDateTimeT EndTime { get; set; }

	public ITimeRangeT()
	{
		StartTime = null;
		EndTime = null;
	}
}
