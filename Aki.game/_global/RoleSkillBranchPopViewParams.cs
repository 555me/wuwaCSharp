using System.Collections.Generic;

public class RoleSkillBranchPopViewParams
{
	public List<RoleSkillBranchTeamTabData> RoleSkillBranchTeamTabDataList { get; set; } = new List<RoleSkillBranchTeamTabData>();

	public int? PreferredTabIndex { get; set; }

	public void Load(int[][] roleIdTab)
	{
		RoleSkillBranchTeamTabDataList.Clear();
		for (int i = 0; i < roleIdTab.Length; i++)
		{
			int[] array = roleIdTab[i];
			List<(int, int)> list = new List<(int, int)>();
			foreach (int num in array)
			{
				if (num > 0)
				{
					int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(num);
					list.Add((num, roleSkillBranchIndexInCurrentGamePlay));
				}
			}
			RoleSkillBranchTeamTabDataList.Add(new RoleSkillBranchTeamTabData
			{
				TeamIndex = i,
				RoleSkillBranchTeamDataList = list
			});
		}
	}
}
