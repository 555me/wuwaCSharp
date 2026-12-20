using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Module.InstanceDungeon;

public class RoleSort : CommonSort<ERoleSortWayType>
{
	private int SortLevel(object a, object b, bool isAscending, object[]? param = null)
	{
		RoleDataBase roleDataBase = a as RoleDataBase;
		RoleDataBase obj = b as RoleDataBase;
		RoleLevelData levelData = roleDataBase.GetLevelData();
		RoleLevelData levelData2 = obj.GetLevelData();
		if (levelData.GetLevel() != levelData2.GetLevel())
		{
			return (levelData2.GetLevel() - levelData.GetLevel()) * ((!isAscending) ? 1 : (-1));
		}
		if (levelData.GetBreachLevel() != levelData2.GetBreachLevel())
		{
			return (levelData2.GetBreachLevel() - levelData.GetBreachLevel()) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortQuality(object a, object b, bool isAscending, object[]? param = null)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataBase = a as RoleDataBase;
		RoleDataBase obj = b as RoleDataBase;
		RoleInfo roleConfig = roleDataBase.GetRoleConfig();
		int qualityId = roleConfig.QualityId;
		roleConfig = obj.GetRoleConfig();
		int qualityId2 = roleConfig.QualityId;
		if (qualityId != qualityId2)
		{
			return (qualityId2 - qualityId) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortFormation(object a, object b, bool isAscending, object[]? param = null)
	{
		RoleDataBase roleDataBase = a as RoleDataBase;
		RoleDataBase roleDataBase2 = b as RoleDataBase;
		int num = -1;
		int num2 = -1;
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems();
		for (int i = 0; i < teamNormalRoleItems.Count; i++)
		{
			SceneTeamItem sceneTeamItem = teamNormalRoleItems[i];
			if (roleDataBase.GetDataId() == sceneTeamItem.GetConfigId)
			{
				num = i;
			}
			if (roleDataBase2.GetDataId() == sceneTeamItem.GetConfigId)
			{
				num2 = i;
			}
		}
		bool flag = num >= 0;
		bool flag2 = num2 >= 0;
		if (flag | flag2)
		{
			if (flag != flag2)
			{
				int num3 = (flag ? 1 : 0);
				return (flag2 ? 1 : 0) - num3;
			}
			return num - num2;
		}
		return 0;
	}

	private int SortPriority(object a, object b, bool isAscending, object[]? param = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataBase = a as RoleDataBase;
		RoleDataBase roleDataBase2 = b as RoleDataBase;
		RoleInfo roleConfig = roleDataBase.GetRoleConfig();
		int priority = roleConfig.Priority;
		roleConfig = roleDataBase2.GetRoleConfig();
		if (priority != roleConfig.Priority)
		{
			roleConfig = roleDataBase2.GetRoleConfig();
			int priority2 = roleConfig.Priority;
			roleConfig = roleDataBase.GetRoleConfig();
			return (priority2 - roleConfig.Priority) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortResonance(object a, object b, bool isAscending, object[]? param = null)
	{
		RoleDataBase roleDataBase = a as RoleDataBase;
		RoleDataBase obj = b as RoleDataBase;
		int resonantChainGroupIndex = roleDataBase.GetResonanceData().GetResonantChainGroupIndex();
		int resonantChainGroupIndex2 = obj.GetResonanceData().GetResonantChainGroupIndex();
		if (resonantChainGroupIndex != resonantChainGroupIndex2)
		{
			return (resonantChainGroupIndex2 - resonantChainGroupIndex) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortResonanceIncreased(object a, object b, bool isAscending, object[]? param = null)
	{
		RoleDataBase roleDataBase = a as RoleDataBase;
		RoleDataBase obj = b as RoleDataBase;
		int resonanceIncreaseLevel = roleDataBase.GetResonanceData().GetResonanceIncreaseLevel();
		int resonanceIncreaseLevel2 = obj.GetResonanceData().GetResonanceIncreaseLevel();
		if (resonanceIncreaseLevel != resonanceIncreaseLevel2)
		{
			return (resonanceIncreaseLevel2 - resonanceIncreaseLevel) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortInCollected(object a, object b, bool isAscending, object[]? param = null)
	{
		return 0;
	}

	private int SortFriendly(object a, object b, bool isAscending, object[]? param = null)
	{
		RoleDataBase obj = a as RoleDataBase;
		RoleDataBase roleDataBase = b as RoleDataBase;
		RoleFavorData favorData = obj.GetFavorData();
		RoleFavorData favorData2 = roleDataBase.GetFavorData();
		if (favorData == null || favorData2 == null)
		{
			return 0;
		}
		int favorLevel = favorData.GetFavorLevel();
		int favorLevel2 = favorData2.GetFavorLevel();
		if (favorLevel != favorLevel2)
		{
			return (favorLevel2 - favorLevel) * ((!isAscending) ? 1 : (-1));
		}
		int favorExp = favorData.GetFavorExp();
		int favorExp2 = favorData2.GetFavorExp();
		if (favorExp != favorExp2)
		{
			return (favorExp2 - favorExp) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortCreateTime(object a, object b, bool isAscending, object[]? param = null)
	{
		RoleDataBase roleDataBase = a as RoleDataBase;
		RoleDataBase obj = b as RoleDataBase;
		int roleCreateTime = roleDataBase.GetRoleCreateTime();
		int roleCreateTime2 = obj.GetRoleCreateTime();
		if (roleCreateTime != roleCreateTime2)
		{
			return (roleCreateTime2 - roleCreateTime) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortLifeLimit(object a, object b, bool isAscending, object[]? param = null)
	{
		RoleDataBase obj = a as RoleDataBase;
		RoleDataBase roleDataBase = b as RoleDataBase;
		int attrValueById = obj.GetAttributeData().GetAttrValueById(2);
		int attrValueById2 = roleDataBase.GetAttributeData().GetAttrValueById(2);
		if (attrValueById != attrValueById2)
		{
			return (attrValueById2 - attrValueById) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortAttack(object a, object b, bool isAscending, object[]? param = null)
	{
		RoleDataBase obj = a as RoleDataBase;
		RoleDataBase roleDataBase = b as RoleDataBase;
		int attrValueById = obj.GetAttributeData().GetAttrValueById(7);
		int attrValueById2 = roleDataBase.GetAttributeData().GetAttrValueById(7);
		if (attrValueById != attrValueById2)
		{
			return (attrValueById2 - attrValueById) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortWeeklyRogueRecommend(object a, object b, bool isAscending, object[]? param = null)
	{
		RoleDataBase roleDataBase = a as RoleDataBase;
		RoleDataBase roleDataBase2 = b as RoleDataBase;
		bool flag = WeeklyRogueModel.Instance.CheckIsRecommendRole(roleDataBase.GetRoleId());
		bool flag2 = WeeklyRogueModel.Instance.CheckIsRecommendRole(roleDataBase2.GetRoleId());
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		return 0;
	}

	private int SortDefense(object a, object b, bool isAscending, object[]? param = null)
	{
		RoleDataBase obj = a as RoleDataBase;
		RoleDataBase roleDataBase = b as RoleDataBase;
		int attrValueById = obj.GetAttributeData().GetAttrValueById(10);
		int attrValueById2 = roleDataBase.GetAttributeData().GetAttrValueById(10);
		if (attrValueById != attrValueById2)
		{
			return (attrValueById2 - attrValueById) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortRoleSelectPosition(object a, object b, bool isAscending, object[]? param = null)
	{
		RoleSelectModel instance = RoleSelectModel.Instance;
		RoleDataBase roleDataBase = a as RoleDataBase;
		RoleDataBase obj = b as RoleDataBase;
		int dataId = roleDataBase.GetDataId();
		int dataId2 = obj.GetDataId();
		int roleIndex = instance.GetRoleIndex(dataId);
		int roleIndex2 = instance.GetRoleIndex(dataId2);
		if (roleIndex <= 0 || roleIndex2 <= 0)
		{
			int num = ((roleIndex > 0) ? 1 : 0);
			return ((roleIndex2 > 0) ? 1 : 0) - num;
		}
		if (roleIndex != roleIndex2)
		{
			return roleIndex - roleIndex2;
		}
		return 0;
	}

	private int SortTrialRole(object a, object b, bool isAscending, object[]? param = null)
	{
		RoleDataBase obj = a as RoleDataBase;
		RoleDataBase roleDataBase = b as RoleDataBase;
		bool flag = obj.IsTrialRole();
		bool flag2 = roleDataBase.IsTrialRole();
		if (flag != flag2)
		{
			int num = (flag ? 1 : 0);
			return ((flag2 ? 1 : 0) - num) * ((!isAscending) ? 1 : (-1));
		}
		return 0;
	}

	private int SortRecommendRole(object a, object b, bool isAscending, object[]? param = null)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataBase = a as RoleDataBase;
		RoleDataBase roleDataBase2 = b as RoleDataBase;
		if (InstanceDungeonEntranceModel.Instance.SelectInstanceId != 0)
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(InstanceDungeonEntranceModel.Instance.SelectInstanceId);
			InstanceDungeon value = config.Value;
			int[] array = value.RecommendRoleBottom();
			value = config.Value;
			int[] array2 = value.RecommendRole();
			int[] array3 = new int[array.Length + array2.Length];
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				array3[num++] = array[i];
			}
			for (int j = 0; j < array2.Length; j++)
			{
				array3[num++] = array2[j];
			}
			int roleId = roleDataBase.GetRoleId();
			int roleId2 = roleDataBase2.GetRoleId();
			int num2 = (Contains(array3, roleId) ? 1 : 0);
			int num3 = (Contains(array3, roleId2) ? 1 : 0);
			if (num2 != num3)
			{
				return (num3 - num2) * ((!isAscending) ? 1 : (-1));
			}
		}
		return 0;
	}

	private int SortRoguelikeDefault(object a, object b, bool isAscending, object[]? param = null)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance roleInstance = a as RoleInstance;
		RoleInstance roleInstance2 = b as RoleInstance;
		bool flag = RoguelikeModel.Instance.SelectRoleViewShowRoleList.Contains(roleInstance.GetRoleId()) && roleInstance.GetLevelData().GetLevel() != 0;
		bool flag2 = RoguelikeModel.Instance.SelectRoleViewShowRoleList.Contains(roleInstance2.GetRoleId()) && roleInstance2.GetLevelData().GetLevel() != 0;
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		bool flag3 = RoguelikeModel.Instance.SelectRoleViewRecommendRoleList.Contains(roleInstance.GetRoleId());
		bool flag4 = RoguelikeModel.Instance.SelectRoleViewRecommendRoleList.Contains(roleInstance2.GetRoleId());
		if (flag3 != flag4)
		{
			if (!flag3)
			{
				return 1;
			}
			return -1;
		}
		int level = roleInstance.GetLevelData().GetLevel();
		int level2 = roleInstance2.GetLevelData().GetLevel();
		if (level != level2)
		{
			if (level <= level2)
			{
				return 1;
			}
			return -1;
		}
		RoleInfo roleConfig = roleInstance.GetRoleConfig();
		int qualityId = roleConfig.QualityId;
		roleConfig = roleInstance2.GetRoleConfig();
		int qualityId2 = roleConfig.QualityId;
		if (qualityId != qualityId2)
		{
			if (qualityId <= qualityId2)
			{
				return 1;
			}
			return -1;
		}
		int roleId = roleInstance.GetRoleId();
		int roleId2 = roleInstance2.GetRoleId();
		if (roleId > roleId2)
		{
			return -1;
		}
		if (roleId < roleId2)
		{
			return 1;
		}
		return 0;
	}

	private int SortTeachingComplete(object a, object b, bool isAscending, object[]? param = null)
	{
		if (param == null || param.Length == 0 || !(param[0] is IReadOnlyDictionary<int, RoleTeachingData> readOnlyDictionary) || !readOnlyDictionary.TryGetValue(((RoleDataBase)a).GetRoleId(), out var value) || !readOnlyDictionary.TryGetValue(((RoleDataBase)b).GetRoleId(), out var value2))
		{
			return 0;
		}
		return value.IsComplete.CompareTo(value2.IsComplete) * ((!isAscending) ? 1 : (-1));
	}

	private int SortTeachingPriority(object a, object b, bool isAscending, object[]? param = null)
	{
		if (param == null || param.Length == 0 || !(param[0] is IReadOnlyDictionary<int, RoleTeachingData> readOnlyDictionary) || !readOnlyDictionary.TryGetValue(((RoleDataBase)a).GetRoleId(), out var value) || !readOnlyDictionary.TryGetValue(((RoleDataBase)b).GetRoleId(), out var value2))
		{
			return 0;
		}
		int num = value2.Config.SortNumber.CompareTo(value.Config.SortNumber);
		if (num == 0)
		{
			num = value.RoleInfo.Id.CompareTo(value2.RoleInfo.Id);
		}
		return num * ((!isAscending) ? 1 : (-1));
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(ERoleSortWayType.Level, SortLevel);
		SortMap.Add(ERoleSortWayType.Quality, SortQuality);
		SortMap.Add(ERoleSortWayType.Formation, SortFormation);
		SortMap.Add(ERoleSortWayType.Priority, SortPriority);
		SortMap.Add(ERoleSortWayType.Resonance, SortResonance);
		SortMap.Add(ERoleSortWayType.ResonanceIncreased, SortResonanceIncreased);
		SortMap.Add(ERoleSortWayType.InCollected, SortInCollected);
		SortMap.Add(ERoleSortWayType.Friendly, SortFriendly);
		SortMap.Add(ERoleSortWayType.CreateTime, SortCreateTime);
		SortMap.Add(ERoleSortWayType.LifeLimit, SortLifeLimit);
		SortMap.Add(ERoleSortWayType.Attack, SortAttack);
		SortMap.Add(ERoleSortWayType.Defense, SortDefense);
		SortMap.Add(ERoleSortWayType.EditBattleTeamPosition, SortRoleSelectPosition);
		SortMap.Add(ERoleSortWayType.EditFormationPosition, SortRoleSelectPosition);
		SortMap.Add(ERoleSortWayType.IsTrailRole, SortTrialRole);
		SortMap.Add(ERoleSortWayType.TowerCost, SortTowerCost);
		SortMap.Add(ERoleSortWayType.RoguelikeDefault, SortRoguelikeDefault);
		SortMap.Add(ERoleSortWayType.WeeklyRogueRecommend, SortWeeklyRogueRecommend);
		SortMap.Add(ERoleSortWayType.IsRecommend, SortRecommendRole);
		SortMap.Add(ERoleSortWayType.TeachingComplete, SortTeachingComplete);
		SortMap.Add(ERoleSortWayType.TeachingPriority, SortTeachingPriority);
	}

	private int SortTowerCost(object a, object b, bool isAscending, object[]? param = null)
	{
		RoleDataBase roleDataBase = a as RoleDataBase;
		RoleDataBase roleDataBase2 = b as RoleDataBase;
		int currentSelectDifficulties = TowerModel.Instance.CurrentSelectDifficulties;
		int roleRemainCost = TowerModel.Instance.GetRoleRemainCost(roleDataBase.GetRoleId(), currentSelectDifficulties);
		int roleRemainCost2 = TowerModel.Instance.GetRoleRemainCost(roleDataBase2.GetRoleId(), currentSelectDifficulties);
		return (roleRemainCost - roleRemainCost2) * ((!isAscending) ? 1 : (-1));
	}

	private bool Contains(int[] array, int value)
	{
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == value)
			{
				return true;
			}
		}
		return false;
	}
}
