namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineGuideT
{
	public EShowTimelineType Type { get; set; }

	public int GuideStepId { get; set; }

	public IShowTimelineGuideT()
	{
		Type = EShowTimelineType.Checkpoint;
		GuideStepId = 0;
	}
}
