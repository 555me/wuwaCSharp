namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITrackingEventTypeBaseT
{
	public ETrackingEventType Type { get; set; }

	public ITrackingEventTypeBaseT()
	{
		Type = ETrackingEventType.EasterEgg;
	}
}
