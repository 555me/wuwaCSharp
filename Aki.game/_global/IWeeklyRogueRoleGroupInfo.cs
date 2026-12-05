using System.Collections.Generic;

public interface IWeeklyRogueRoleGroupInfo
{
	bool IsTitleType { get; set; }

	IWeeklyRogueRoleGroupTitleInfo? TitleInfo { get; set; }

	List<RoleDataBase>? DataList { get; set; }
}
