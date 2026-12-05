using System.Collections.Generic;

public interface IUpdateGroupParams
{
	ETeamGroupType GroupType { get; set; }

	IList<SceneTeamRole> GroupRoleList { get; set; }

	int CurrentRoleId { get; set; }

	ETeamLivingState? LivingState { get; set; }

	bool? IsFixedLocation { get; set; }

	bool? ReplaceAllRole { get; set; }
}
