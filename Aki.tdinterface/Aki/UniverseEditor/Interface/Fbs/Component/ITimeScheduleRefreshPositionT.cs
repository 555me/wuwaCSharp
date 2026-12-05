namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScheduleRefreshPositionT
{
	public ETimeScheduleRefreshPositionType Type { get; set; }

	public ITimeScheduleRefreshPositionT()
	{
		Type = ETimeScheduleRefreshPositionType.FixedPositions;
	}
}
