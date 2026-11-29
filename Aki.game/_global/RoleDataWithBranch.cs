public class RoleDataWithBranch
{
	public int RoleId;

	public int SkillBranchId;

	public int SkillBranchIndex;

	public RoleDataWithBranch(int roleId, int skillBranchId)
	{
		RoleId = roleId;
		SkillBranchId = skillBranchId;
		if (RoleId <= 0 || SkillBranchId <= 0)
		{
			SkillBranchIndex = -1;
		}
		else
		{
			SkillBranchIndex = RoleModel.Instance.GetRoleBranchIndexById(RoleId, SkillBranchId);
		}
	}
}
