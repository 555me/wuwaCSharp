using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;

public class ShipTowerTeamData
{
	public int InstId;

	public int Index;

	public readonly List<ShipTowerRoleData> RoleList;

	public ShipTowerBuffData? BuffData;

	public ShipTowerBuffData? BuffDataEdit;

	public int StageId;

	public int CurrentScore;

	public int NewChallengeScore;

	public string TeamInstName;

	public string AreaName;

	public string TeamName;

	public ShipTowerTeamData()
	{
		RoleList = new List<ShipTowerRoleData>();
		TeamInstName = "";
		AreaName = "";
		TeamName = "";
	}

	public void Init(int instId, int index, int stageId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		InstId = instId;
		Index = index;
		StageId = stageId;
		Nullable instanceDungeonCfg = GetInstanceDungeonCfg();
		object obj;
		if (!instanceDungeonCfg.HasValue)
		{
			obj = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = instanceDungeonCfg.GetValueOrDefault();
			obj = valueOrDefault.MapName;
		}
		if (obj == null)
		{
			obj = "MapName";
		}
		TeamInstName = (string)obj;
		string teamName = ((index == 0) ? "GhostShipTeamName_Text1" : "GhostShipTeamName_Text2");
		TeamName = teamName;
		string areaName = ((index == 0) ? "GhostShipTeamName_Text3" : "GhostShipTeamName_Text4");
		AreaName = areaName;
		for (int i = 0; i < 3; i++)
		{
			ShipTowerRoleData item = new ShipTowerRoleData
			{
				RoleId = 0,
				RoleIdEdit = 0,
				TeamIndex = index,
				TeamId = 0,
				PositionIndex = i,
				BelongTo = ((index != 0) ? ETeamBelong.LowPart : ETeamBelong.FirstPart),
				SkillBranchId = 0,
				SkillBranchIdEdit = 0
			};
			RoleList.Add(item);
		}
	}

	public List<ShipTowerRoleData> GetUseRoleList()
	{
		return RoleList;
	}

	public void UpdateToEdit()
	{
		foreach (ShipTowerRoleData role in RoleList)
		{
			UpdateRoleIdEdit(role, role.RoleId);
			role.SkillBranchIdEdit = role.SkillBranchId;
		}
		UpdateBuffDataEdit(BuffData);
	}

	public void CopyTeamRoleToEdit(ShipTowerTeamData targetTeamData)
	{
		for (int i = 0; i < RoleList.Count; i++)
		{
			ShipTowerRoleData shipTowerRoleData = RoleList[i];
			ShipTowerRoleData shipTowerRoleData2 = ((i < targetTeamData.RoleList.Count) ? targetTeamData.RoleList[i] : null);
			int roleId = shipTowerRoleData2?.RoleIdEdit ?? 0;
			UpdateRoleIdEdit(shipTowerRoleData, roleId);
			shipTowerRoleData.SkillBranchId = shipTowerRoleData2?.SkillBranchId ?? 0;
		}
	}

	public void CopyIdsToEdit(List<int> roleIdList)
	{
		for (int i = 0; i < RoleList.Count; i++)
		{
			ShipTowerRoleData data = RoleList[i];
			int roleId = ((i < roleIdList.Count) ? roleIdList[i] : 0);
			UpdateRoleIdEdit(data, roleId, isCheck: true);
		}
	}

	public void UpdateRoleListByModel()
	{
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		foreach (ShipTowerRoleData role in RoleList)
		{
			int roleIndexInAllTeam = GetRoleIndexInAllTeam(role.PositionIndex + 1);
			int roleId = 0;
			if (roleIndexMap.TryGetValue(roleIndexInAllTeam, out var value))
			{
				roleId = value.GetDataId();
			}
			UpdateRoleIdEdit(role, roleId);
		}
	}

	public void UpdateRoleListByFormationData(FormationData formationData)
	{
		RoleSelectModel.Instance.ClearData();
		List<int> roleIdListWithTrial = formationData.GetRoleIdListWithTrial(includeTrial: false);
		for (int i = 0; i < RoleList.Count; i++)
		{
			ShipTowerRoleData shipTowerRoleData = RoleList[i];
			int roleId = ((i < roleIdListWithTrial.Count) ? roleIdListWithTrial[i] : 0);
			UpdateRoleIdEdit(shipTowerRoleData, roleId);
			AddRoleDataToRoleSelectModel(shipTowerRoleData);
		}
	}

	public void UpdateRoleListToRoleSelectModel()
	{
		RoleSelectModel.Instance.ClearData();
		foreach (ShipTowerRoleData role in RoleList)
		{
			AddRoleDataToRoleSelectModel(role);
		}
	}

	private void AddRoleDataToRoleSelectModel(ShipTowerRoleData shipTowerRoleData, bool addSet = true)
	{
		int roleIndexInAllTeam = GetRoleIndexInAllTeam(shipTowerRoleData.PositionIndex + 1);
		if (shipTowerRoleData.RoleIdEdit == 0)
		{
			RoleSelectModel.Instance.RoleIndexMap.Remove(roleIndexInAllTeam);
			return;
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(shipTowerRoleData.RoleIdEdit);
		if (roleDataById != null)
		{
			if (RoleSelectModel.Instance.RoleIndexMap.ContainsKey(roleIndexInAllTeam))
			{
				RoleSelectModel.Instance.RoleIndexMap[roleIndexInAllTeam] = roleDataById;
			}
			else
			{
				RoleSelectModel.Instance.RoleIndexMap.Add(roleIndexInAllTeam, roleDataById);
			}
			if (addSet)
			{
				RoleSelectModel.Instance.SelectedRoleSet.Add(roleDataById.GetDataId());
			}
		}
	}

	public int GetRoleIndexInAllTeam(int pos)
	{
		return Index * 3 + pos;
	}

	public void UpdateOtherTeamRoleToShipTowerModel()
	{
		foreach (ShipTowerRoleData role in RoleList)
		{
			ShipTowerModel.Instance.AddOtherTeamRoleData(role);
		}
	}

	public void UpdateAllTeamRoleToShipTowerModel()
	{
		foreach (ShipTowerRoleData role in RoleList)
		{
			ShipTowerModel.Instance.AddAllTeamRoleData(role);
		}
	}

	public bool UpdateOtherTeamRoleRepeat(ShipTowerTeamData indexTeamData)
	{
		List<int> roleIdListEdit = indexTeamData.GetRoleIdListEdit();
		bool result = false;
		foreach (ShipTowerRoleData role in RoleList)
		{
			if (role.RoleIdEdit != 0 && roleIdListEdit.Contains(role.RoleIdEdit))
			{
				UpdateRoleIdEdit(role);
				result = true;
			}
		}
		return result;
	}

	public void RemoveRoleIdEdit(int? roleId = null)
	{
		if (!roleId.HasValue || roleId.Value == 0)
		{
			return;
		}
		foreach (ShipTowerRoleData role in RoleList)
		{
			if (role.RoleIdEdit == roleId.Value)
			{
				UpdateRoleIdEdit(role);
			}
		}
	}

	public void UpdateRoleIndexInAllTeam()
	{
		foreach (ShipTowerRoleData role in RoleList)
		{
			AddRoleDataToRoleSelectModel(role, addSet: false);
		}
	}

	public void UseBuff(ShipTowerBuffData? buffData = null)
	{
		UpdateBuffDataEdit(buffData);
	}

	public bool IsSetRoleFinish()
	{
		foreach (ShipTowerRoleData role in RoleList)
		{
			if (role.RoleId <= 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsSetRoleFinishEdit()
	{
		foreach (ShipTowerRoleData role in RoleList)
		{
			if (role.RoleIdEdit <= 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsSetBuffFinish()
	{
		return BuffData != null;
	}

	public bool IsSetBuffFinishEdit()
	{
		return BuffDataEdit != null;
	}

	public bool TeamIsEmpty()
	{
		if (IsSetBuffFinishEdit())
		{
			return false;
		}
		foreach (ShipTowerRoleData role in RoleList)
		{
			if (role.RoleIdEdit != 0)
			{
				return false;
			}
		}
		return true;
	}

	public void ExChangeTeamData(ShipTowerTeamData otherTeam)
	{
		int? buffId = BuffDataEdit?.Id;
		UpdateBuffDataEdit(otherTeam.BuffDataEdit);
		otherTeam.UpdateBuffIdEdit(buffId);
		List<int> roleIdListEdit = GetRoleIdListEdit();
		CopyIdsToEdit(otherTeam.GetRoleIdListEdit());
		otherTeam.CopyIdsToEdit(roleIdListEdit);
		UpdateRoleListToRoleSelectModel();
	}

	public void ProtoSetRole(int roleId, int index)
	{
		ShipTowerRoleData shipTowerRoleData = RoleList[index];
		if (shipTowerRoleData != null)
		{
			UpdateRoleId(shipTowerRoleData, roleId);
			UpdateRoleIdEdit(shipTowerRoleData, roleId);
		}
	}

	public void ProtoSetBuff(int? buffId = null)
	{
		ShipTowerBuffData buffDataByBuffId = ShipTowerModel.Instance.GetBuffDataByBuffId(buffId.GetValueOrDefault());
		UpdateBuffData(buffDataByBuffId);
		UpdateBuffDataEdit(buffDataByBuffId);
	}

	public void ProtoSetSkillBranch(int skillBranchId, int index)
	{
		ShipTowerRoleData shipTowerRoleData = RoleList[index];
		if (shipTowerRoleData != null)
		{
			shipTowerRoleData.SkillBranchId = skillBranchId;
			shipTowerRoleData.SkillBranchIdEdit = skillBranchId;
		}
	}

	public void UpdateCurrentScore(int score)
	{
		CurrentScore = score;
	}

	public List<int> GetRoleIdList()
	{
		List<int> list = new List<int>();
		foreach (ShipTowerRoleData role in RoleList)
		{
			list.Add(role.RoleId);
		}
		return list;
	}

	public List<int> GetRoleIdListEdit()
	{
		List<int> list = new List<int>();
		foreach (ShipTowerRoleData role in RoleList)
		{
			list.Add(role.RoleIdEdit);
		}
		return list;
	}

	public void ResetStage()
	{
		foreach (ShipTowerRoleData role in RoleList)
		{
			UpdateRoleId(role);
			UpdateRoleIdEdit(role);
			role.SkillBranchId = 0;
			role.SkillBranchIdEdit = 0;
		}
		UpdateBuffData();
		UpdateBuffDataEdit();
		UpdateCurrentScore(0);
	}

	public void CoverChallenge()
	{
		foreach (ShipTowerRoleData role in RoleList)
		{
			UpdateRoleId(role, role.RoleIdEdit);
			role.SkillBranchId = role.SkillBranchIdEdit;
		}
		UpdateBuffData(BuffDataEdit);
		UpdateCurrentScore(NewChallengeScore);
	}

	private void UpdateRoleId(ShipTowerRoleData data, int roleId = 0)
	{
		data.RoleId = roleId;
	}

	private void UpdateRoleIdEdit(ShipTowerRoleData data, int roleId = 0, bool isCheck = false)
	{
		data.RoleIdEdit = roleId;
		if (roleId <= 0)
		{
			data.RoleIdEdit = 0;
			return;
		}
		if (isCheck)
		{
			data.RoleIdEdit = (ShipTowerModel.Instance.IsCanUseRole(roleId) ? roleId : 0);
			return;
		}
		RoleModel instance = RoleModel.Instance;
		if (instance != null && instance.IsMainRole(roleId))
		{
			data.RoleIdEdit = RoleModel.Instance.GetCurSelectMainRoleId() ?? roleId;
		}
	}

	private void UpdateBuffData(ShipTowerBuffData? buffData = null)
	{
		BuffData = buffData;
	}

	private void UpdateBuffDataEdit(ShipTowerBuffData? buffData = null)
	{
		BuffDataEdit = buffData;
	}

	public void UpdateBuffIdEdit(int? buffId = null)
	{
		ShipTowerBuffData buffDataByBuffId = ShipTowerModel.Instance.GetBuffDataByBuffId(buffId.GetValueOrDefault());
		UpdateBuffDataEdit(buffDataByBuffId);
	}

	public void CopyBuffIdToEdit(int buffId, int stageId)
	{
		ShipTowerBuffData buffDataByBuffId = ShipTowerModel.Instance.GetBuffDataByBuffId(buffId);
		if (buffDataByBuffId == null || !buffDataByBuffId.IsCanUse(stageId))
		{
			UpdateBuffDataEdit();
		}
		else
		{
			UpdateBuffDataEdit(buffDataByBuffId);
		}
	}

	public void ProtoTeamEditFromResult(BattleFormation? result = null)
	{
		if (result != null)
		{
			for (int i = 0; i < result.SelectRoles.Count; i++)
			{
				int roleId = result.SelectRoles[i];
				UpdateRoleIdEdit(RoleList[i], roleId);
			}
		}
		UpdateBuffIdEdit((result != null) ? new int?(result.BuffSelect) : ((int?)null));
		if (((result != null) ? result.SkillBranchIds : null) != null)
		{
			for (int j = 0; j < result.SkillBranchIds.Count; j++)
			{
				RoleList[j].SkillBranchIdEdit = result.SkillBranchIds[j];
			}
		}
	}

	public void ProtoSetNewChallengeScore(int score)
	{
		NewChallengeScore = score;
	}

	public Nullable GetInstanceDungeonCfg(int? id = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(id ?? InstId);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public Nullable GetShipTowerStageCfg()
	{
		return ShipTowerConfig.Instance.GetStageInfoCfgByInstId(InstId);
	}

	public ShipTowerMonsterWordItemData GetInfoAttr()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeonCfg = GetInstanceDungeonCfg();
		string text = "GhostShipMonster_Text1";
		TextConfig instance = TextConfig.Instance;
		object obj;
		InstanceDungeon valueOrDefault;
		if (!instanceDungeonCfg.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = instanceDungeonCfg.GetValueOrDefault();
			obj = valueOrDefault.DungeonDesc;
		}
		if (obj == null)
		{
			obj = "";
		}
		object obj2;
		if (!instanceDungeonCfg.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = instanceDungeonCfg.GetValueOrDefault();
			obj2 = valueOrDefault.DungeonDesc;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		string multiTextByKey = instance.GetMultiTextByKey((string)obj, (string?)obj2);
		ShipTowerMonsterWordItemData shipTowerMonsterWordItemData = new ShipTowerMonsterWordItemData
		{
			Title = TextConfig.Instance.GetMultiTextByKey(text, text)
		};
		int num = 1;
		List<ShipTowerMonsterWordInfoItemData> list = new List<ShipTowerMonsterWordInfoItemData>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<ShipTowerMonsterWordInfoItemData> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = new ShipTowerMonsterWordInfoItemData
		{
			Desc = multiTextByKey
		};
		shipTowerMonsterWordItemData.InfoList = list;
		return shipTowerMonsterWordItemData;
	}

	public ShipTowerMonsterWordItemData? GetInfoWord()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		Nullable shipTowerStageCfg = GetShipTowerStageCfg();
		List<ShipTowerMonsterWordInfoItemData> list = new List<ShipTowerMonsterWordInfoItemData>();
		object obj;
		SlashTowerStageInfo val;
		if (!shipTowerStageCfg.HasValue)
		{
			obj = null;
		}
		else
		{
			val = shipTowerStageCfg.GetValueOrDefault();
			obj = val.BuffId();
		}
		if (obj != null)
		{
			val = shipTowerStageCfg.Value;
			int[] array = val.BuffId();
			foreach (int num in array)
			{
				Nullable wordInfoCfgById = ShipTowerConfig.Instance.GetWordInfoCfgById(num);
				if (wordInfoCfgById.HasValue)
				{
					ShipTowerWordItemData wordInfoById = GetWordInfoById(num, wordInfoCfgById);
					TextConfig instance = TextConfig.Instance;
					SlashTowerTagInfo value = wordInfoCfgById.Value;
					string desc = value.Desc;
					value = wordInfoCfgById.Value;
					string multiTextByKey = instance.GetMultiTextByKey(desc, value.Desc);
					ShipTowerMonsterWordInfoItemData item = new ShipTowerMonsterWordInfoItemData
					{
						Desc = multiTextByKey,
						Title = (wordInfoById?.Title ?? ""),
						TitleColor = wordInfoById?.TitleColor,
						IconPath = (wordInfoById?.IconPath ?? "")
					};
					list.Add(item);
				}
			}
		}
		if (list.Count == 0)
		{
			string text = "GhostShipMonsterNull_Text";
			string multiTextByKey2 = TextConfig.Instance.GetMultiTextByKey(text, text);
			list.Add(new ShipTowerMonsterWordInfoItemData
			{
				Desc = multiTextByKey2
			});
		}
		string text2 = "GhostShipMonster_Text2";
		return new ShipTowerMonsterWordItemData
		{
			Title = TextConfig.Instance.GetMultiTextByKey(text2, text2),
			InfoList = list
		};
	}

	public ShipTowerMonsterListItemData GetMonsterListItemData()
	{
		string text = "GhostShipMonster_Text3";
		return new ShipTowerMonsterListItemData
		{
			Title = TextConfig.Instance.GetMultiTextByKey(text, text),
			MonsterInfoList = GetMonsterInfoList()
		};
	}

	public List<ShipTowerMonsterInfoItemData> GetMonsterInfoList()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		List<ShipTowerMonsterInfoItemData> list = new List<ShipTowerMonsterInfoItemData>();
		int instId = InstId;
		Nullable shipTowerStageCfg = GetShipTowerStageCfg();
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		int recommendLevel = InstanceDungeonConfig.Instance.GetRecommendLevel(instId, curWorldLevel);
		object obj;
		SlashTowerStageInfo val;
		if (!shipTowerStageCfg.HasValue)
		{
			obj = null;
		}
		else
		{
			val = shipTowerStageCfg.GetValueOrDefault();
			obj = val.MonsterId();
		}
		if (obj != null)
		{
			val = shipTowerStageCfg.Value;
			int[] array = val.MonsterId();
			foreach (int monsterId in array)
			{
				Nullable monsterInfoConfig = MonsterInfoConfig.Instance.GetMonsterInfoConfig(monsterId);
				string monsterIcon = MonsterInfoConfig.Instance.GetMonsterIcon(monsterId);
				ShipTowerMonsterInfoItemData shipTowerMonsterInfoItemData = new ShipTowerMonsterInfoItemData();
				object obj2;
				MonsterInfo val2;
				if (!monsterInfoConfig.HasValue)
				{
					obj2 = null;
				}
				else
				{
					val2 = monsterInfoConfig.GetValueOrDefault();
					obj2 = val2.Name;
				}
				if (obj2 == null)
				{
					obj2 = "";
				}
				shipTowerMonsterInfoItemData.Title = (string)obj2;
				shipTowerMonsterInfoItemData.Level = recommendLevel;
				shipTowerMonsterInfoItemData.MonsterIcon = monsterIcon;
				object obj3;
				if (!monsterInfoConfig.HasValue)
				{
					obj3 = null;
				}
				else
				{
					val2 = monsterInfoConfig.GetValueOrDefault();
					obj3 = val2.ElementIdArray();
				}
				List<int> elementList;
				if (obj3 == null)
				{
					elementList = new List<int>();
				}
				else
				{
					val2 = monsterInfoConfig.Value;
					elementList = new List<int>(val2.ElementIdArray());
				}
				shipTowerMonsterInfoItemData.ElementList = elementList;
				ShipTowerMonsterInfoItemData item = shipTowerMonsterInfoItemData;
				list.Add(item);
			}
		}
		return list;
	}

	public List<ShipTowerWordItemData> GetWordInfoList()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Nullable shipTowerStageCfg = GetShipTowerStageCfg();
		List<ShipTowerWordItemData> list = new List<ShipTowerWordItemData>();
		object obj;
		SlashTowerStageInfo val;
		if (!shipTowerStageCfg.HasValue)
		{
			obj = null;
		}
		else
		{
			val = shipTowerStageCfg.GetValueOrDefault();
			obj = val.BuffId();
		}
		if (obj != null)
		{
			val = shipTowerStageCfg.Value;
			int[] array = val.BuffId();
			foreach (int buffId in array)
			{
				ShipTowerWordItemData wordInfoById = GetWordInfoById(buffId);
				if (wordInfoById != null)
				{
					list.Add(wordInfoById);
				}
			}
		}
		return list;
	}

	private ShipTowerWordItemData? GetWordInfoById(int buffId, Nullable tagCfg = null)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = tagCfg ?? ShipTowerConfig.Instance.GetWordInfoCfgById(buffId);
		if (val.HasValue)
		{
			TextConfig instance = TextConfig.Instance;
			SlashTowerTagInfo value = val.Value;
			string name = value.Name;
			value = val.Value;
			string multiTextByKey = instance.GetMultiTextByKey(name, value.Name);
			ShipTowerWordItemData shipTowerWordItemData = new ShipTowerWordItemData
			{
				Title = multiTextByKey
			};
			value = val.Value;
			shipTowerWordItemData.IconPath = value.Path;
			value = val.Value;
			shipTowerWordItemData.TitleColor = value.Color;
			return shipTowerWordItemData;
		}
		return null;
	}

	public void UpdateMainRoleToEdit()
	{
		foreach (ShipTowerRoleData role in RoleList)
		{
			if (role.RoleIdEdit > 0)
			{
				RoleModel instance = RoleModel.Instance;
				if (instance != null && instance.IsMainRole(role.RoleIdEdit))
				{
					UpdateRoleIdEdit(role, role.RoleIdEdit);
				}
			}
		}
	}
}
