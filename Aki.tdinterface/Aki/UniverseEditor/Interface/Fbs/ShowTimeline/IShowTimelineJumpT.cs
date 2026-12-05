namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineJumpT
{
	public EShowTimelineActionType Type { get; set; }

	public IShowTimelineJumpT()
	{
		Type = EShowTimelineActionType.Skill;
	}
}
