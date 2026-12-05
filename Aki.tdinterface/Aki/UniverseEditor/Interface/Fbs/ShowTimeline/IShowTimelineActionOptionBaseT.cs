namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineActionOptionBaseT
{
	public EShowTimelineActionType Type { get; set; }

	public IShowTimelineActionOptionBaseT()
	{
		Type = EShowTimelineActionType.Skill;
	}
}
