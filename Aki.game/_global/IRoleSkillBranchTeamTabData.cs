using System.Collections.Generic;

public interface IRoleSkillBranchTeamTabData
{
	int TeamIndex { get; set; }

	List<(int RoleId, int SkillBranchIndex)> RoleSkillBranchTeamDataList { get; set; }
}
