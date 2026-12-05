namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IReportTrackingEventT
{
	public TTrackingEventTypeUnion TrackingEventType { get; set; }

	public IReportTrackingEventT()
	{
		TrackingEventType = null;
	}
}
