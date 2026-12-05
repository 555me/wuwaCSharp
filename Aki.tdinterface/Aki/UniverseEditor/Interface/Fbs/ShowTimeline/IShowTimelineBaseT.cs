namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineBaseT
{
	public EShowTimelineType Type { get; set; }

	public IShowTimelineBaseT()
	{
		Type = EShowTimelineType.Checkpoint;
	}
}
