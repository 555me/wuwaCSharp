using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class RoleTowerConfig : ConfigBase
{
	private static RoleTowerConfig? _Instance;

	public static RoleTowerConfig Instance => _Instance;

	public Nullable GetParamByActivityId(int actId)
	{
		return ConfigRoleTowerParamByActivityId.GetConfig(actId, true);
	}

	public Nullable GetGroupById(int id)
	{
		return ConfigRoleTowerLevelGroupById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerLevelGroup>? GetGroupsByActivityId(int actId)
	{
		return ConfigRoleTowerLevelGroupByActivityId.GetConfigList(actId, true);
	}

	public IReadOnlyList<RoleTowerLevelGroup>? GetAllGroups()
	{
		return ConfigRoleTowerLevelGroupAll.GetConfigList(true);
	}

	public Nullable GetLevelById(int id)
	{
		return ConfigRoleTowerLevelById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerLevel>? GetLevelsByGroup(int groupId)
	{
		return ConfigRoleTowerLevelByGroupId.GetConfigList(groupId, true);
	}

	public IReadOnlyList<RoleTowerLevel>? GetAllLevels()
	{
		return ConfigRoleTowerLevelAll.GetConfigList(true);
	}

	public Nullable GetStageById(int id)
	{
		return ConfigRoleTowerStageById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerStage>? GetAllStages()
	{
		return ConfigRoleTowerStageAll.GetConfigList(true);
	}

	public int GetFloorStageSeq(int floorId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Nullable floorById = GetFloorById(floorId);
		int num;
		if (!floorById.HasValue)
		{
			num = 0;
		}
		else
		{
			RoleTowerFloor valueOrDefault = floorById.GetValueOrDefault();
			num = valueOrDefault.Stage;
		}
		int id = num;
		Nullable stageById = GetStageById(id);
		if (!stageById.HasValue)
		{
			return 0;
		}
		RoleTowerStage valueOrDefault2 = stageById.GetValueOrDefault();
		return valueOrDefault2.Stage;
	}

	public int GetFloorStageId(int floorId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable floorById = GetFloorById(floorId);
		if (!floorById.HasValue)
		{
			return 0;
		}
		RoleTowerFloor valueOrDefault = floorById.GetValueOrDefault();
		return valueOrDefault.Stage;
	}

	public Nullable GetFloorById(int id)
	{
		return ConfigRoleTowerFloorById.GetConfig(id, true);
	}

	public Nullable GetFloorByBranch(int branchId)
	{
		return ConfigRoleTowerFloorByBranch.GetConfig(branchId, true);
	}

	public IReadOnlyList<RoleTowerFloor>? GetFloorsByLevel(int levelId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelById = GetLevelById(levelId);
		if (levelById.HasValue)
		{
			RoleTowerLevel value = levelById.Value;
			if (value.FloorGroupId > 0)
			{
				value = levelById.Value;
				return ConfigRoleTowerFloorByFloorGroupId.GetConfigList(value.FloorGroupId, true);
			}
		}
		return null;
	}

	public Nullable GetWaveById(int id)
	{
		return ConfigRoleTowerWaveById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerWave>? GetWavesByFloor(int floorId)
	{
		return ConfigRoleTowerWaveByFloorId.GetConfigList(floorId, true);
	}

	public Nullable GetBranchById(int id)
	{
		return ConfigRoleTowerBranchById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerBranch>? GetAllBranches()
	{
		return ConfigRoleTowerBranchAll.GetConfigList(true);
	}

	public Nullable GetTokenById(int id)
	{
		return ConfigRoleTowerTokenById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerToken>? GetTokensByActivityId(int actId)
	{
		return ConfigRoleTowerTokenByActivityId.GetConfigList(actId, true);
	}

	public Nullable GetTokenTypeById(int id)
	{
		return ConfigRoleTowerTokenTypeById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerTokenType>? GetAllTokenTypes()
	{
		return ConfigRoleTowerTokenTypeAll.GetConfigList(true);
	}

	public Nullable GetTokenZoneById(int id)
	{
		return ConfigRoleTowerTokenZoneById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerTokenZone>? GetTokenZonesByActivityId(int actId)
	{
		return ConfigRoleTowerTokenZoneByActivityId.GetConfigList(actId, true);
	}

	public Nullable GetRewardTabById(int id)
	{
		return ConfigRoleTowerRewardTabById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerRewardTab>? GetRewardTabsByActivityId(int actId)
	{
		return ConfigRoleTowerRewardTabByActivityId.GetConfigList(actId, true);
	}

	public Nullable GetRewardById(int id)
	{
		return ConfigRoleTowerRewardById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerReward>? GetRewardsByActivityId(int actId)
	{
		return ConfigRoleTowerRewardByActivityId.GetConfigList(actId, true);
	}

	public IReadOnlyList<RoleTowerReward>? GetRewardsByTab(int tabId)
	{
		return ConfigRoleTowerRewardByTabId.GetConfigList(tabId, true);
	}

	public Nullable GetScoreRewardById(int id)
	{
		return ConfigRoleTowerScoreRewardById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerScoreReward>? GetScoreRewardsByActivityId(int actId)
	{
		return ConfigRoleTowerScoreRewardByActivityId.GetConfigList(actId, true);
	}

	public Nullable GetStarGroupById(int id)
	{
		return ConfigRoleTowerStarGroupById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerStarGroup>? GetAllStarGroups()
	{
		return ConfigRoleTowerStarGroupAll.GetConfigList(true);
	}

	public Nullable GetStarById(int id)
	{
		return ConfigRoleTowerStarById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerStar>? GetStarsByGroup(int groupId)
	{
		return ConfigRoleTowerStarByGroupId.GetConfigList(groupId, true);
	}

	public Nullable GetEchoLevelById(int id)
	{
		return ConfigRoleTowerEchoLevelById.GetConfig(id, true);
	}

	public IReadOnlyList<RoleTowerEchoLevel>? GetEchoLevelsByActivityId(int actId)
	{
		return ConfigRoleTowerEchoLevelByActivityId.GetConfigList(actId, true);
	}

	public Nullable GetRoleByRoleId(int roleId)
	{
		if (roleId > 0)
		{
			return ConfigRoleTowerRoleByRoleId.GetConfig(roleId, true);
		}
		return null;
	}

	public static RoleTowerConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new RoleTowerConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleTowerConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
