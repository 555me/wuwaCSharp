namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineActionT
{
	public EShowTimelineType Type { get; set; }

	public EShowTimelineActionType ActionType { get; set; }

	public int ActionParam { get; set; }

	public TShowTimelineActionOptionUnion ActionData { get; set; }

	public IShowTimelineActionDisplayConfigT DisplayConfig { get; set; }

	public IShowTimelineActionT()
	{
		Type = EShowTimelineType.Checkpoint;
		ActionType = EShowTimelineActionType.Skill;
		ActionParam = 0;
		ActionData = null;
		DisplayConfig = null;
	}
}
