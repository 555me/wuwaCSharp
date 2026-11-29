using System.Collections.Generic;

public class BabelTowerPresetTeamData
{
	private readonly int TeamId;

	private readonly int TeamIndex;

	private readonly List<int> RoleIdList = new List<int>();

	public BabelTowerPresetTeamData(int teamId, int teamIndex, List<int> roleIdList)
	{
		TeamId = teamId;
		TeamIndex = teamIndex;
		RoleIdList = roleIdList;
	}

	public int GetTeamId()
	{
		return TeamId;
	}

	public int GetTeamIndex()
	{
		return TeamIndex;
	}

	public List<int> GetRoleIdList()
	{
		return RoleIdList;
	}
}
