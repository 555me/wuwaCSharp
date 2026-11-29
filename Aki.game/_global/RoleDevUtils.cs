using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.RoleDev;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;

public class RoleDevUtils
{
	public static ERoleDevDataType GetRoleDevDataTypeByRoleId(int roleId)
	{
		if (RoleModel.Instance.GetRoleDataById(roleId) != null)
		{
			return ERoleDevDataType.Obtained;
		}
		if (GetRoleTypeTagByRoleId(roleId) == ERoleTypeTag.Forecast)
		{
			return ERoleDevDataType.Forecast;
		}
		return ERoleDevDataType.NotObtained;
	}

	public static Nullable GetCultivateProject(int roleId)
	{
		int? cultivateProjectId = GetCultivateProjectId(roleId);
		if (!cultivateProjectId.HasValue)
		{
			return null;
		}
		return RoleDevConfig.Instance.GetCultivateProjectConfig(cultivateProjectId.Value);
	}

	public static int? GetCultivateProjectId(int roleId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleDevProjectConfig = RoleDevConfig.Instance.GetRoleDevProjectConfig(roleId);
		int currentProjectNum = GetCurrentProjectNum();
		RoleDevProject value = roleDevProjectConfig.Value;
		int[] array = value.ProjectGroup();
		if (array.Length <= currentProjectNum)
		{
			return null;
		}
		return array[currentProjectNum];
	}

	public static int[] GetRoleGachaIds(int hotRoleId)
	{
		List<int> list = new List<int>();
		if (!IsHotRole(hotRoleId))
		{
			return list.ToArray();
		}
		IRoleDevProsConfig roleDevProsListConfig = RoleDevConfig.Instance.GetRoleDevProsListConfig(hotRoleId);
		if (roleDevProsListConfig == null)
		{
			return list.ToArray();
		}
		int gachaId = roleDevProsListConfig.GachaId;
		if (gachaId != 0 && GachaModel.Instance.CheckGachaValidByGachaId(gachaId))
		{
			list.Add(gachaId);
		}
		foreach (IRoleDevProsSpecialGachaConfig item in roleDevProsListConfig.SpecialGachaId)
		{
			if (GachaModel.Instance.CheckGachaValidByGachaId(item.GachaId))
			{
				list.Add(item.GachaId);
			}
		}
		return list.ToArray();
	}

	public static ERoleTypeTag GetRoleProspectType(int roleId)
	{
		IRoleDevProsConfig roleDevProsListConfig = RoleDevConfig.Instance.GetRoleDevProsListConfig(roleId);
		if (IsProspectTimeValid(roleId))
		{
			return ERoleTypeTag.Forecast;
		}
		if (IsGachaValid(roleDevProsListConfig.GachaId))
		{
			return ERoleTypeTag.Summon;
		}
		return ERoleTypeTag.None;
	}

	public static ERoleTypeTag GetRoleRerunType(int roleId)
	{
		IRoleDevProsConfig roleDevProsListConfig = RoleDevConfig.Instance.GetRoleDevProsListConfig(roleId);
		if (IsProspectTimeValid(roleId))
		{
			return ERoleTypeTag.Rerun;
		}
		if (IsGachaValid(roleDevProsListConfig.GachaId))
		{
			return ERoleTypeTag.Summon;
		}
		return ERoleTypeTag.None;
	}

	public static bool IsHotRole(int roleId)
	{
		IReadOnlyList<IRoleDevProsConfig> allRoleDevProsListConfig = RoleDevConfig.Instance.GetAllRoleDevProsListConfig();
		if (allRoleDevProsListConfig == null)
		{
			return false;
		}
		foreach (IRoleDevProsConfig item in allRoleDevProsListConfig)
		{
			if (item.Id == roleId)
			{
				return true;
			}
		}
		return false;
	}

	public static ERoleTypeTag GetRoleTypeTagByRoleId(int roleId)
	{
		IReadOnlyList<IRoleDevProsConfig>? allRoleDevProsListConfig = RoleDevConfig.Instance.GetAllRoleDevProsListConfig();
		bool flag = false;
		foreach (IRoleDevProsConfig item in allRoleDevProsListConfig)
		{
			if (item.Id == roleId)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return ERoleTypeTag.None;
		}
		IRoleDevProsConfig roleDevProsListConfig = RoleDevConfig.Instance.GetRoleDevProsListConfig(roleId);
		if (roleDevProsListConfig == null)
		{
			return ERoleTypeTag.None;
		}
		bool flag2 = IsProspectTimeValid(roleDevProsListConfig.Id);
		bool flag3 = IsGachaValid(roleDevProsListConfig.GachaId);
		if (roleDevProsListConfig.TypeId == 1)
		{
			if (!flag2)
			{
				return ERoleTypeTag.None;
			}
			return ERoleTypeTag.Forecast;
		}
		if (roleDevProsListConfig.TypeId == 2)
		{
			return GetRoleProspectType(roleId);
		}
		if (roleDevProsListConfig.TypeId == 3)
		{
			if (!flag2)
			{
				return ERoleTypeTag.None;
			}
			return ERoleTypeTag.Rerun;
		}
		if (roleDevProsListConfig.TypeId == 4)
		{
			return GetRoleRerunType(roleId);
		}
		if (roleDevProsListConfig.TypeId == 5)
		{
			if (!flag3)
			{
				return ERoleTypeTag.None;
			}
			return ERoleTypeTag.Summon;
		}
		if (roleDevProsListConfig.TypeId == 6)
		{
			Log.Instance.Error((ELogModule)292, (ELogAuthor)89, "武器类型调用GetRoleTypeTagByRoleId方法", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
		}
		_ = roleDevProsListConfig.TypeId;
		return ERoleTypeTag.None;
	}

	public static bool IsGachaValid(int gachaId)
	{
		return GachaModel.Instance.CheckGachaValidByGachaId(gachaId);
	}

	public static int GetCurrentProjectNum()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int originWorldLevel = WorldLevelModel.Instance.OriginWorldLevel;
		if (originWorldLevel == 0)
		{
			return 0;
		}
		IReadOnlyList<RoleDevLevelLimit> levelLimitConfigList = RoleDevConfig.Instance.GetLevelLimitConfigList();
		if (levelLimitConfigList == null)
		{
			return 0;
		}
		foreach (RoleDevLevelLimit item in levelLimitConfigList)
		{
			RoleDevLevelLimit current = item;
			IntPair[] array = current.PlayerLevel();
			if (originWorldLevel >= array[0].Item1 && originWorldLevel <= array[0].Item2)
			{
				return current.ProjectNum;
			}
		}
		return 0;
	}

	public static List<IMaterialGroup> GroupMaterialsByType(List<IItemMaterial> totalMaterials)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, IItemMaterial> dictionary = new Dictionary<int, IItemMaterial>();
		foreach (IItemMaterial totalMaterial in totalMaterials)
		{
			if (dictionary.TryGetValue(totalMaterial.ItemId, out var value))
			{
				value.RequiredCount += totalMaterial.RequiredCount;
				continue;
			}
			dictionary[totalMaterial.ItemId] = new ItemMaterial
			{
				ItemId = totalMaterial.ItemId,
				RequiredCount = totalMaterial.RequiredCount
			};
		}
		List<IItemMaterial> list = new List<IItemMaterial>(dictionary.Values);
		List<IMaterialGroup> list2 = new List<IMaterialGroup>();
		foreach (IItemMaterial item in list)
		{
			int itemId = item.ItemId;
			Nullable itemJumpGroupConfig = RoleDevConfig.Instance.GetItemJumpGroupConfig(itemId);
			int? num;
			if (!itemJumpGroupConfig.HasValue)
			{
				num = null;
			}
			else
			{
				RoleDevItemJumpGroup valueOrDefault = itemJumpGroupConfig.GetValueOrDefault();
				num = valueOrDefault.ItemType;
			}
			int? num2 = num;
			if (!num2.HasValue)
			{
				continue;
			}
			IMaterialGroup materialGroup = null;
			foreach (IMaterialGroup item2 in list2)
			{
				if (item2.Type == num2.Value)
				{
					materialGroup = item2;
					break;
				}
			}
			if (materialGroup != null)
			{
				materialGroup.Materials.Add(item);
				continue;
			}
			list2.Add(new MaterialGroup
			{
				Type = num2.Value,
				Materials = new List<IItemMaterial> { item }
			});
		}
		list2.Sort((IMaterialGroup a, IMaterialGroup b) => a.Type - b.Type);
		return list2;
	}

	public static int? GetFirstOpenDungeonIdByItemGroupId(int itemGroupId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (itemGroupId != 0)
		{
			Nullable itemJumpGroupConfig = RoleDevConfig.Instance.GetItemJumpGroupConfig(itemGroupId);
			if (!itemJumpGroupConfig.HasValue)
			{
				return null;
			}
			RoleDevItemJumpGroup value = itemJumpGroupConfig.Value;
			return GetFirstOpenDungeonId(value.JumpGroup());
		}
		return null;
	}

	public static int? GetFirstOpenDungeonId(int[] jumpIdList)
	{
		Dictionary<int, SilentAreaDetectionRecord> allDetectSilentAreas = AdventureGuideModel.Instance.GetAllDetectSilentAreas();
		if (allDetectSilentAreas == null)
		{
			return null;
		}
		foreach (int num in jumpIdList)
		{
			if (allDetectSilentAreas.TryGetValue(num, out var value) && value != null && !value.IsLock)
			{
				return num;
			}
		}
		return null;
	}

	public static int? GetFirstUnlockedTeleportId(int[] jumpIdList)
	{
		foreach (int num in jumpIdList)
		{
			if (CheckAccessPathUnlocked(num))
			{
				return num;
			}
		}
		if (jumpIdList.Length == 0)
		{
			return null;
		}
		return jumpIdList[^1];
	}

	public static bool CheckAccessPathUnlocked(int accessPathId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable accessPathConfig = SkipInterfaceConfig.Instance.GetAccessPathConfig(accessPathId);
		if (accessPathConfig.HasValue)
		{
			AccessPath value = accessPathConfig.Value;
			if (value.SkipName == 2)
			{
				return CheckDungeonAccessUnlocked(accessPathConfig.Value);
			}
		}
		return MapModel.Instance.CheckTeleportUnlocked(accessPathId);
	}

	public static bool CheckDungeonAccessUnlocked(AccessPath config)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		int id = int.Parse(config.Val1);
		Nullable config2 = InstanceDungeonEntranceConfig.Instance.GetConfig(id);
		bool flag = false;
		if (config2.HasValue)
		{
			int num = 0;
			while (true)
			{
				int num2 = num;
				InstanceDungeonEntrance value = config2.Value;
				if (num2 >= value.InstanceDungeonListLength)
				{
					break;
				}
				value = config2.Value;
				int instanceId = value.InstanceDungeonList(num);
				if (InstanceDungeonEntranceModel.Instance.CheckInstanceUnlock(instanceId))
				{
					flag = true;
					break;
				}
				num++;
			}
		}
		int markId = int.Parse(config.Val3);
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		if (!configMark.HasValue)
		{
			return false;
		}
		MapConfig instance = MapConfig.Instance;
		MapMark value2 = configMark.Value;
		int mapId = value2.MapId;
		value2 = configMark.Value;
		Nullable entityConfigByMapIdAndEntityId = instance.GetEntityConfigByMapIdAndEntityId(mapId, value2.EntityConfigId);
		if (!entityConfigByMapIdAndEntityId.HasValue)
		{
			return false;
		}
		LevelEntityConfig value3 = entityConfigByMapIdAndEntityId.Value;
		int areaId = value3.AreaId;
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
		int areaId2 = (areaInfo.HasValue ? AreaModel.Instance.GetAreaId(areaInfo.Value, EAreaLevel.FirstLevel) : 0);
		bool flag2 = MapModel.Instance.CheckAreasUnlocked(areaId2);
		return flag & flag2;
	}

	public static List<IRoleDevDetailItemData> BuildDetailItemData(int roleId, List<IMaterialGroup> materialGroups, ERoleDevMainPage sourcePageType)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		List<IRoleDevDetailItemData> list = new List<IRoleDevDetailItemData>();
		List<int> list2 = new List<int>();
		foreach (IMaterialGroup materialGroup in materialGroups)
		{
			list2.Add(materialGroup.Type);
		}
		list2.Sort((int a, int b) => a - b);
		foreach (int item in list2)
		{
			Nullable typeManageConfig = RoleDevConfig.Instance.GetTypeManageConfig(item);
			object obj;
			if (!typeManageConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				RoleDevTypeManage valueOrDefault = typeManageConfig.GetValueOrDefault();
				obj = valueOrDefault.TypeDescribe;
			}
			if (obj == null)
			{
				obj = "";
			}
			string title = (string)obj;
			List<IItemMaterial> list3 = null;
			foreach (IMaterialGroup materialGroup2 in materialGroups)
			{
				if (materialGroup2.Type == item)
				{
					list3 = materialGroup2.Materials;
					break;
				}
			}
			if (list3 == null)
			{
				list3 = new List<IItemMaterial>();
			}
			List<IItemMaterial> itemGroup = SortMaterialsByQuality(list3);
			ERoleDevSubPageButton buttonTypeByType = GetButtonTypeByType(sourcePageType, (CSharpScript.Game.Module.RoleDev.EItemMaterialType)item);
			list.Add(new RoleDevDetailItemData
			{
				RoleId = roleId,
				MainPage = sourcePageType,
				ButtonType = buttonTypeByType,
				Title = title,
				ItemGroupId = 0,
				ItemGroup = itemGroup
			});
		}
		return list;
	}

	private static ERoleDevSubPageButton GetButtonTypeByType(ERoleDevMainPage sourcePageType, CSharpScript.Game.Module.RoleDev.EItemMaterialType type)
	{
		ERoleDevSubPageButton value = ERoleDevSubPageButton.None;
		switch (sourcePageType)
		{
		case ERoleDevMainPage.Role:
			if (RoleDevDefine.roleTabMaterialTypeToSubPageButtonMap.TryGetValue(type, out value))
			{
				return value;
			}
			break;
		case ERoleDevMainPage.Weapon:
			if (RoleDevDefine.weaponTabMaterialTypeToSubPageButtonMap.TryGetValue(type, out value))
			{
				return value;
			}
			break;
		case ERoleDevMainPage.Skill:
			if (RoleDevDefine.skillTabMaterialTypeToSubPageButtonMap.TryGetValue(type, out value))
			{
				return value;
			}
			break;
		default:
			value = ERoleDevSubPageButton.None;
			break;
		}
		if (value == ERoleDevSubPageButton.None)
		{
			return ERoleDevSubPageButton.None;
		}
		return value;
	}

	private static List<IItemMaterial> SortMaterialsByQuality(List<IItemMaterial> materials)
	{
		materials.Sort((IItemMaterial a, IItemMaterial b) =>
		{
			ItemConfig? itemConfigData = InventoryConfig.Instance.GetItemConfigData(a.ItemId);
			ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(b.ItemId);
			int num = itemConfigData?.QualityId ?? 0;
			int num2 = itemConfigData2?.QualityId ?? 0;
			return num - num2;
		});
		return materials;
	}

	public static bool CheckAllItemsUp(List<IRoleDevDetailItemData> detailItems)
	{
		if (detailItems == null || detailItems.Count == 0)
		{
			return false;
		}
		foreach (IRoleDevDetailItemData detailItem in detailItems)
		{
			foreach (IItemMaterial item in detailItem.ItemGroup)
			{
				int requiredCount = item.RequiredCount;
				if (InventoryModel.Instance.GetItemCountByConfigId(item.ItemId) < requiredCount)
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool IsProspectTimeValid(int roleId)
	{
		RoleDevModel instance = RoleDevModel.Instance;
		if (instance == null || !instance.IsConfigDataInitialized)
		{
			return false;
		}
		IRoleDevProsConfig roleDevPropsConfig = instance.GetRoleDevPropsConfig(roleId);
		if (roleDevPropsConfig == null)
		{
			return false;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		long prospectBeginTime = roleDevPropsConfig.ProspectBeginTime;
		long prospectEndTime = roleDevPropsConfig.ProspectEndTime;
		if (prospectBeginTime == 0L || prospectEndTime == 0L)
		{
			return false;
		}
		if (serverTime < (double)prospectBeginTime)
		{
			return false;
		}
		if (prospectEndTime != 0L && serverTime > (double)prospectEndTime)
		{
			return false;
		}
		return true;
	}

	public static ERoleDevWeaponTabType GetWeaponDefaultTabType(int roleId, bool isWeaponHighQuality)
	{
		if (RoleModel.Instance.GetRoleDataById(roleId) == null)
		{
			return ERoleDevWeaponTabType.WeaponDev;
		}
		if (isWeaponHighQuality)
		{
			return ERoleDevWeaponTabType.WeaponDev;
		}
		return ERoleDevWeaponTabType.WeaponRecommend;
	}

	public static List<IRoleDevDetailItemData> CreateSkillDetailItemsData(int[] skillNodeIdList, int[] currentLevels, int[] targetLevels, int roleId)
	{
		List<IItemMaterial> totalMaterials = new List<IItemMaterial>();
		ProcessUpgradedSkillLevelConsume(skillNodeIdList, currentLevels, targetLevels, totalMaterials);
		List<IMaterialGroup> materialGroups = GroupMaterialsByType(totalMaterials);
		return BuildDetailItemData(roleId, materialGroups, ERoleDevMainPage.Skill);
	}

	private static void ProcessUpgradedSkillLevelConsume(int[] skillNodeIdList, int[] currentLevels, int[] targetLevels, List<IItemMaterial> totalMaterials)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < skillNodeIdList.Length; i++)
		{
			int num = currentLevels[i];
			int num2 = targetLevels[i];
			for (int j = num + 1; j <= num2; j++)
			{
				IEnumerable<Nullable> roleSkillTreeConsume = RoleSkillConfig.Instance.GetRoleSkillTreeConsume(skillNodeIdList[i], j);
				if (roleSkillTreeConsume == null)
				{
					continue;
				}
				foreach (Nullable item in roleSkillTreeConsume)
				{
					DicIntInt value = item.Value;
					int key = value.Key;
					value = item.Value;
					int value2 = value.Value;
					if (!ShouldSkipItem(key))
					{
						AddOrUpdateMaterial(totalMaterials, key, value2);
					}
				}
			}
		}
	}

	private static bool ShouldSkipItem(int itemId)
	{
		if (itemId != 1)
		{
			return itemId == 2;
		}
		return true;
	}

	private static void AddOrUpdateMaterial(List<IItemMaterial> totalMaterials, int itemId, int count)
	{
		IItemMaterial itemMaterial = null;
		foreach (IItemMaterial totalMaterial in totalMaterials)
		{
			if (totalMaterial.ItemId == itemId)
			{
				itemMaterial = totalMaterial;
				break;
			}
		}
		if (itemMaterial != null)
		{
			itemMaterial.RequiredCount += count;
			return;
		}
		totalMaterials.Add(new ItemMaterial
		{
			ItemId = itemId,
			RequiredCount = count
		});
	}

	public static bool GetDefaultSkillPlanByRoleId(int roleId)
	{
		if (GetRoleTypeTagByRoleId(roleId) == ERoleTypeTag.Forecast)
		{
			return true;
		}
		return false;
	}

	public static void OpenWeaponReplaceView(int roleId, int weaponIncId)
	{
		RoleViewViewModel roleViewViewModel = new RoleViewViewModel(roleId, isNeedLoadRole: false);
		roleViewViewModel.WeaponIncId = weaponIncId;
		roleViewViewModel.NeedShowOnViewPlayingStartSequence = true;
		roleViewViewModel.NeedHideOnViewPlayingCloseSequence = true;
		roleViewViewModel.FadeInCurveId = ERoleFadeCurveDefine.RoleFadeInCurve;
		roleViewViewModel.FadeOutCurveId = ERoleFadeCurveDefine.RoleFadeOutCurve;
		RoleStatePlayContext roleStatePlayContext = new RoleStatePlayContext();
		roleStatePlayContext.RoleState = EPerformanceRoleState.Weapon;
		roleStatePlayContext.ReLoop = true;
		roleViewViewModel.RoleStatePlayContextOnShow = roleStatePlayContext;
		RoleStatePlayContext roleStatePlayContext2 = new RoleStatePlayContext();
		roleStatePlayContext2.RoleState = EPerformanceRoleState.Attribute;
		roleViewViewModel.RoleStatePlayContextOnHide = roleStatePlayContext2;
		RoleController.Instance.OpenRoleViewByViewModel(EUiViewName.WeaponReplaceView, roleViewViewModel);
	}
}
