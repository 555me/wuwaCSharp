using System.Collections.Generic;

public class RoleSkillBranchTeamTabData : IRoleSkillBranchTeamTabData
{
	public int TeamIndex { get; set; }

	public List<(int RoleId, int SkillBranchIndex)> RoleSkillBranchTeamDataList { get; set; } = new List<(int, int)>();
}
