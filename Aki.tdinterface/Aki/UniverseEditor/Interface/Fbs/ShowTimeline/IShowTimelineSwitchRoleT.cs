namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineSwitchRoleT
{
	public EShowTimelineActionType Type { get; set; }

	public int RoleId { get; set; }

	public IShowTimelineSwitchRoleT()
	{
		Type = EShowTimelineActionType.Skill;
		RoleId = 0;
	}
}
