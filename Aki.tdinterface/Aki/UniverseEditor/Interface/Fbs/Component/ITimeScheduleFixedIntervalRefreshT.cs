namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScheduleFixedIntervalRefreshT
{
	public ETimeScheduleGenerateType Type { get; set; }

	public ITimeScheduleRefreshIntervalT RefreshInterval { get; set; }

	public int RefreshCount { get; set; }

	public ITimeScheduleFixedPositionsT RefreshPosition { get; set; }

	public ITimeScheduleFixedIntervalRefreshT()
	{
		Type = ETimeScheduleGenerateType.FixedIntervalRefresh;
		RefreshInterval = null;
		RefreshCount = 0;
		RefreshPosition = null;
	}
}
