namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimelineTrackControlDataT
{
	public ETrackControlMode Type { get; set; }

	public ITimelineTrackControlDataT()
	{
		Type = ETrackControlMode.Sequence;
	}
}
