using System.Collections.Generic;

public class UpdateGroupParams : IUpdateGroupParams
{
	public ETeamGroupType GroupType { get; set; }

	public IList<SceneTeamRole> GroupRoleList { get; set; }

	public int CurrentRoleId { get; set; }

	public ETeamLivingState? LivingState { get; set; }

	public bool? IsFixedLocation { get; set; }

	public bool? ReplaceAllRole { get; set; }
}
