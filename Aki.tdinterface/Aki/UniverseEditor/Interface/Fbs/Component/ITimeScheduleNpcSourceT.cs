namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScheduleNpcSourceT
{
	public ETimeScheduleNpcSourceType Type { get; set; }

	public ITimeScheduleNpcSourceT()
	{
		Type = ETimeScheduleNpcSourceType.EntityTemplate;
	}
}
