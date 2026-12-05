namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScheduleRefreshIntervalT
{
	public float MaxInterval { get; set; }

	public float MinInterval { get; set; }

	public ITimeScheduleRefreshIntervalT()
	{
		MaxInterval = 0f;
		MinInterval = 0f;
	}
}
