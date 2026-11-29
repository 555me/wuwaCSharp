namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScheduleGenerateParamsT
{
	public ETimeScheduleGenerateType Type { get; set; }

	public ITimeScheduleGenerateParamsT()
	{
		Type = ETimeScheduleGenerateType.FixedIntervalRefresh;
	}
}
