using System.Collections.Generic;

public class WeeklyRogueRoleGroupInfo : IWeeklyRogueRoleGroupInfo
{
	public bool IsTitleType { get; set; }

	public IWeeklyRogueRoleGroupTitleInfo? TitleInfo { get; set; }

	public List<RoleDataBase>? DataList { get; set; }
}
