namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineCastSkillT
{
	public EShowTimelineActionType Type { get; set; }

	public int SkillId { get; set; }

	public IShowTimelineCastSkillT()
	{
		Type = EShowTimelineActionType.Skill;
		SkillId = 0;
	}
}
