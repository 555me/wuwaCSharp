using System.Collections.Generic;
using CSharpScript.Game.Module.RoleUi;

public class FormationData
{
	public int FormationId;

	public string Name = string.Empty;

	private readonly List<int> RoleIds = new List<int>();

	private readonly Dictionary<int, FormationRoleData> RoleDataMap = new Dictionary<int, FormationRoleData>();

	private int CurrentPosition;

	public List<int> RoleIdList => RoleIds;

	public int? CurrentRoleConfigId
	{
		get
		{
			if (CurrentPosition <= 0)
			{
				return null;
			}
			return RoleIds[CurrentPosition - 1];
		}
	}

	public int CurrentRolePosition => CurrentPosition;

	public FormationData(int formationId)
	{
		FormationId = formationId;
	}

	public void AddRoleData(int roleId, int skinId, int level, int playerId, bool isCurrent = false, int multiSkillBranchIndex = 0, FormationRoleEquip? equip = null)
	{
		int num = RoleIds.Count + 1;
		RoleIds.Add(roleId);
		RoleDataMap[num] = new FormationRoleData(num, roleId, skinId, level, playerId, multiSkillBranchIndex, equip);
		if (isCurrent)
		{
			CurrentPosition = num;
		}
	}

	public void SetCurrentRole(int roleId)
	{
		foreach (FormationRoleData value in RoleDataMap.Values)
		{
			if (value.ConfigId == roleId)
			{
				CurrentPosition = value.Position;
				break;
			}
		}
	}

	public List<int> GetRoleIdListWithTrial(bool includeTrial)
	{
		if (includeTrial)
		{
			return new List<int>(RoleIds);
		}
		List<int> list = new List<int>();
		foreach (int roleId in RoleIds)
		{
			if (!RoleUtils.IsTrialRole(roleId))
			{
				list.Add(roleId);
			}
		}
		return list;
	}

	public FormationRoleData? GetRoleDataById(int roleId)
	{
		foreach (FormationRoleData value in RoleDataMap.Values)
		{
			if (value.ConfigId == roleId)
			{
				return value;
			}
		}
		return null;
	}

	public FormationRoleData? GetRoleDataByPosition(int position)
	{
		if (RoleDataMap.TryGetValue(position, out FormationRoleData value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<int, FormationRoleData> GetRoleDataMap()
	{
		return RoleDataMap;
	}

	public Dictionary<int, FormationRoleData> GetRoleDataMapWithTrial(bool includeTrial)
	{
		if (includeTrial)
		{
			return RoleDataMap;
		}
		Dictionary<int, FormationRoleData> dictionary = new Dictionary<int, FormationRoleData>();
		foreach (KeyValuePair<int, FormationRoleData> item in RoleDataMap)
		{
			if (!RoleUtils.IsTrialRole(item.Value.ConfigId))
			{
				dictionary[item.Key] = item.Value;
			}
		}
		return dictionary;
	}
}
