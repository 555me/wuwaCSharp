namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineInputT
{
	public EShowTimelineType Type { get; set; }

	public int InputAction { get; set; }

	public EShowTimelineInputType InputType { get; set; }

	public IShowTimelineInputT()
	{
		Type = EShowTimelineType.Checkpoint;
		InputAction = 0;
		InputType = EShowTimelineInputType.Press;
	}
}
