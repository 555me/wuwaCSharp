using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;

public class RoleDevelopProjectData : RoleDevelopProjectBaseData
{
	public RoleDevelopProjectData(int id, RoleDevelopRoleBaseData developRoleData)
		: base(id, developRoleData)
	{
	}

	public override ERoleDevelopRoleType GetRoleType()
	{
		return ERoleDevelopRoleType.Normal;
	}

	public RoleDevProject GetRoleDevProjectConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return RoleDevConfig.Instance.GetRoleDevProjectConfig(Id).GetValueOrDefault();
	}

	public RoleDevCultivateProject GetCultivateProject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return RoleDevelopUtil.GetCultivateProject(Id).GetValueOrDefault();
	}

	public RoleDataBase GetRoleData()
	{
		int id = Id;
		return RoleModel.Instance.GetRoleDataById(id);
	}

	public int GetRoleLevel()
	{
		if (RoleModel.Instance.IsRoleOwned(Id))
		{
			return GetRoleData().GetLevelData().GetLevel();
		}
		return 1;
	}

	public int GetRoleBreachLevel()
	{
		if (RoleModel.Instance.IsRoleOwned(Id))
		{
			return GetRoleData().GetLevelData().GetBreachLevel();
		}
		return 0;
	}

	public int GetRoleExp()
	{
		if (RoleModel.Instance.IsRoleOwned(Id))
		{
			return GetRoleData().GetLevelData().GetExp();
		}
		return 0;
	}

	public bool IsRoleMaxLevel()
	{
		if (RoleModel.Instance.IsRoleOwned(Id))
		{
			return GetRoleData().GetLevelData().GetRoleIsMaxLevel();
		}
		return false;
	}

	public bool IsRoleNeedBreakUp()
	{
		if (RoleModel.Instance.IsRoleOwned(Id))
		{
			return GetRoleData().GetLevelData().GetRoleNeedBreakUp();
		}
		return true;
	}

	public override int GetRoleTargetLevel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleDevCultivateProject cultivateProject = GetCultivateProject();
		return cultivateProject.RoleLevel;
	}

	public int GetRoleTargetBreachLevel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleDevCultivateProject cultivateProject = GetCultivateProject();
		return cultivateProject.RoleBreachLevel;
	}

	public override int GetRoleUpgradeExp()
	{
		int num = 0;
		int id = Id;
		int roleTargetLevel = GetRoleTargetLevel();
		int roleLevel = GetRoleLevel();
		int roleExp = GetRoleExp();
		for (int i = roleLevel + 1; i <= roleTargetLevel; i++)
		{
			num += RoleModel.Instance.GetRoleLevelUpExp(id, i);
		}
		return num + GetRoleBreachOverflowExp() - roleExp;
	}

	public int GetRoleBreachOverflowExp()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		int roleBreachLevel = GetRoleBreachLevel();
		int num = GetRoleTargetBreachLevel() - roleBreachLevel;
		if (num <= 0)
		{
			return 0;
		}
		RoleDevConfig instance = RoleDevConfig.Instance;
		int? num2;
		if (instance == null)
		{
			num2 = null;
		}
		else
		{
			Nullable roleDevStaticConfig = instance.GetRoleDevStaticConfig();
			if (!roleDevStaticConfig.HasValue)
			{
				num2 = null;
			}
			else
			{
				RoleDevCulProjectConfig valueOrDefault = roleDevStaticConfig.GetValueOrDefault();
				num2 = valueOrDefault.OverflowExperience;
			}
		}
		int num3 = num2 ?? 1;
		return num * num3;
	}

	public override List<RoleDevelopNeedItem> GetRoleUpgradeNeedItems()
	{
		List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
		foreach (ISelectedData sortedRoleExpItem in GetSortedRoleExpItemList())
		{
			list.Add(new RoleDevelopNeedItem
			{
				ItemId = sortedRoleExpItem.ItemId,
				Count = sortedRoleExpItem.Count
			});
		}
		return RoleDevelopUtil.CalcUpgradeNeedItems(GetRoleUpgradeExp(), list, (int itemId) => RoleModel.Instance.GetRoleExpItemExp(itemId) ?? 0);
	}

	public override List<RoleDevelopNeedItem> GetRoleBreachNeedItems()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		int id = Id;
		Dictionary<int, RoleDevelopNeedItem> dictionary = new Dictionary<int, RoleDevelopNeedItem>();
		int roleBreachLevel = GetRoleBreachLevel();
		int roleTargetBreachLevel = GetRoleTargetBreachLevel();
		for (int i = roleBreachLevel + 1; i <= roleTargetBreachLevel; i++)
		{
			Nullable roleBreachConfig = RoleConfig.Instance.GetRoleBreachConfig(id, i);
			if (!roleBreachConfig.HasValue)
			{
				continue;
			}
			RoleBreach value = roleBreachConfig.Value;
			foreach (DicIntInt item in value.BreachConsumeIter())
			{
				DicIntInt current = item;
				int key = current.Key;
				int value2 = current.Value;
				if (!IsShouldSkipItem(key))
				{
					if (dictionary.TryGetValue(key, out var value3))
					{
						value3.Count += value2;
						continue;
					}
					dictionary[key] = new RoleDevelopNeedItem
					{
						ItemId = key,
						Count = value2
					};
				}
			}
		}
		return new List<RoleDevelopNeedItem>(dictionary.Values);
	}

	public override List<RoleDevelopNeedItem> GetRoleDevelopNeedItems()
	{
		Dictionary<int, RoleDevelopNeedItem> dictionary = new Dictionary<int, RoleDevelopNeedItem>();
		List<RoleDevelopNeedItem> roleUpgradeNeedItems = GetRoleUpgradeNeedItems();
		List<RoleDevelopNeedItem> roleBreachNeedItems = GetRoleBreachNeedItems();
		foreach (RoleDevelopNeedItem item in roleUpgradeNeedItems)
		{
			if (dictionary.TryGetValue(item.ItemId, out var value))
			{
				value.Count += item.Count;
				continue;
			}
			dictionary[item.ItemId] = new RoleDevelopNeedItem
			{
				ItemId = item.ItemId,
				Count = item.Count
			};
		}
		foreach (RoleDevelopNeedItem item2 in roleBreachNeedItems)
		{
			if (dictionary.TryGetValue(item2.ItemId, out var value2))
			{
				value2.Count += item2.Count;
				continue;
			}
			dictionary[item2.ItemId] = new RoleDevelopNeedItem
			{
				ItemId = item2.ItemId,
				Count = item2.Count
			};
		}
		return new List<RoleDevelopNeedItem>(dictionary.Values);
	}

	public override List<RoleDevelopProjectMaterialItemData> GetRoleDevelopProjectViewItems()
	{
		List<RoleDevelopProjectMaterialItemData> list = new List<RoleDevelopProjectMaterialItemData>();
		List<RoleDevelopNeedItem> list2 = new List<RoleDevelopNeedItem>();
		list2.AddRange(GetRoleUpgradeNeedItems());
		list2.AddRange(GetRoleBreachNeedItems());
		foreach (RoleDevelopItemGroup item in RoleDevelopUtil.BuildGroupItemDataByNeedItems(list2))
		{
			list.Add(new RoleDevelopProjectMaterialItemData
			{
				GroupItem = item,
				JumpCallback = HandleItemJumpCallback
			});
		}
		return list;
	}

	public override int GetWeaponType()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleDevProject roleDevProjectConfig = GetRoleDevProjectConfig();
		return roleDevProjectConfig.WeaponType;
	}

	public override int GetWeaponTargetLevel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoleDevCultivateProject cultivateProject = GetCultivateProject();
		return cultivateProject.WeaponLevel;
	}

	public override int GetWeaponUpgradeExp()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (!RoleModel.Instance.IsRoleOwned(Id))
		{
			Nullable roleDevProjectConfig = RoleDevConfig.Instance.GetRoleDevProjectConfig(GetId());
			RoleDevConfig instance = RoleDevConfig.Instance;
			RoleDevProject value = roleDevProjectConfig.Value;
			Nullable roleDevWeaponItemConfig = instance.GetRoleDevWeaponItemConfig(value.WeaponType);
			int currentProjectNum = RoleDevelopUtil.GetCurrentProjectNum();
			RoleDevWeaponItem value2 = roleDevWeaponItemConfig.Value;
			return value2.WeaponTypeExperience(currentProjectNum);
		}
		RoleDevelopRoleBaseData developRoleData = DevelopRoleData;
		int num = 0;
		WeaponInstance weaponInstance = developRoleData.GetWeaponInstance();
		if (weaponInstance == null)
		{
			return 0;
		}
		int weaponTargetLevel = GetWeaponTargetLevel();
		int weaponLevel = developRoleData.GetWeaponLevel();
		int weaponExp = developRoleData.GetWeaponExp();
		for (int i = weaponLevel; i < weaponTargetLevel; i++)
		{
			num += weaponInstance.GetLevelExp(i);
		}
		return num + GetWeaponBreachOverflowExp() - weaponExp;
	}

	private int GetWeaponBreachOverflowExp()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopRoleBaseData developRoleData = DevelopRoleData;
		WeaponInstance weaponInstance = developRoleData.GetWeaponInstance();
		if (weaponInstance == null)
		{
			return 0;
		}
		int breachLevel = weaponInstance.GetBreachLevel();
		int num = developRoleData.GetWeaponTargetBreachLevel() - breachLevel;
		if (num <= 0)
		{
			return 0;
		}
		RoleDevConfig instance = RoleDevConfig.Instance;
		int? num2;
		if (instance == null)
		{
			num2 = null;
		}
		else
		{
			Nullable roleDevStaticConfig = instance.GetRoleDevStaticConfig();
			if (!roleDevStaticConfig.HasValue)
			{
				num2 = null;
			}
			else
			{
				RoleDevCulProjectConfig valueOrDefault = roleDevStaticConfig.GetValueOrDefault();
				num2 = valueOrDefault.OverflowExperience;
			}
		}
		int num3 = num2 ?? 1;
		return num * num3;
	}

	public override List<RoleDevelopNeedItem> GetWeaponUpgradeNeedItems()
	{
		if (RoleModel.Instance.IsRoleOwned(Id))
		{
			WeaponInstance weaponInstance = DevelopRoleData.GetWeaponInstance();
			if (weaponInstance != null && !WeaponModel.Instance.IsWeaponHighQuality(weaponInstance))
			{
				return new List<RoleDevelopNeedItem>();
			}
		}
		List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
		foreach (ISelectedData sortedWeaponExpItem in GetSortedWeaponExpItemList())
		{
			list.Add(new RoleDevelopNeedItem
			{
				ItemId = sortedWeaponExpItem.ItemId,
				Count = sortedWeaponExpItem.Count
			});
		}
		return RoleDevelopUtil.CalcUpgradeNeedItems(GetWeaponUpgradeExp(), list, (int itemId) => WeaponModel.Instance.GetWeaponItemExp(0, itemId));
	}

	public override List<RoleDevelopNeedItem> GetWeaponBreachNeedItems()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopRoleBaseData developRoleData = DevelopRoleData;
		int weaponTargetBreachLevel = developRoleData.GetWeaponTargetBreachLevel();
		Dictionary<int, RoleDevelopNeedItem> dictionary = new Dictionary<int, RoleDevelopNeedItem>();
		WeaponBreach value3;
		if (!RoleModel.Instance.IsRoleOwned(Id))
		{
			RoleDevProject value = RoleDevConfig.Instance.GetRoleDevProjectConfig(GetId()).Value;
			int weaponType = value.WeaponType;
			Nullable roleDevWeaponItemConfig = RoleDevConfig.Instance.GetRoleDevWeaponItemConfig(weaponType);
			for (int i = 0; i <= weaponTargetBreachLevel; i++)
			{
				WeaponConfig instance = WeaponConfig.Instance;
				RoleDevWeaponItem value2 = roleDevWeaponItemConfig.Value;
				Nullable weaponBreach = instance.GetWeaponBreach(value2.WeaponItemGroup, i);
				if (!weaponBreach.HasValue)
				{
					continue;
				}
				value3 = weaponBreach.Value;
				foreach (DicIntInt item in value3.ConsumeIter())
				{
					DicIntInt current = item;
					int key = current.Key;
					int value4 = current.Value;
					if (!IsShouldSkipItem(key))
					{
						if (dictionary.TryGetValue(key, out var value5))
						{
							value5.Count += value4;
							continue;
						}
						dictionary[key] = new RoleDevelopNeedItem
						{
							ItemId = key,
							Count = value4
						};
					}
				}
			}
			return new List<RoleDevelopNeedItem>(dictionary.Values);
		}
		WeaponInstance weaponInstance = developRoleData.GetWeaponInstance();
		if (weaponInstance == null)
		{
			return new List<RoleDevelopNeedItem>();
		}
		if (!WeaponModel.Instance.IsWeaponHighQuality(weaponInstance))
		{
			return new List<RoleDevelopNeedItem>();
		}
		Nullable weaponConfig = weaponInstance.GetWeaponConfig();
		for (int j = weaponInstance.GetBreachLevel(); j < weaponTargetBreachLevel; j++)
		{
			WeaponConfig instance2 = WeaponConfig.Instance;
			WeaponConf value6 = weaponConfig.Value;
			Nullable weaponBreach2 = instance2.GetWeaponBreach(value6.BreachId, j);
			if (!weaponBreach2.HasValue)
			{
				continue;
			}
			value3 = weaponBreach2.Value;
			foreach (DicIntInt item2 in value3.ConsumeIter())
			{
				DicIntInt current2 = item2;
				int key2 = current2.Key;
				int value7 = current2.Value;
				if (!IsShouldSkipItem(key2))
				{
					if (dictionary.TryGetValue(key2, out var value8))
					{
						value8.Count += value7;
						continue;
					}
					dictionary[key2] = new RoleDevelopNeedItem
					{
						ItemId = key2,
						Count = value7
					};
				}
			}
		}
		return new List<RoleDevelopNeedItem>(dictionary.Values);
	}

	public override List<RoleDevelopProjectMaterialItemData> GetWeaponDevelopProjectViewItems()
	{
		List<RoleDevelopProjectMaterialItemData> list = new List<RoleDevelopProjectMaterialItemData>();
		List<RoleDevelopNeedItem> list2 = new List<RoleDevelopNeedItem>();
		list2.AddRange(GetWeaponUpgradeNeedItems());
		list2.AddRange(GetWeaponBreachNeedItems());
		foreach (RoleDevelopItemGroup item in RoleDevelopUtil.BuildGroupItemDataByNeedItems(list2))
		{
			list.Add(new RoleDevelopProjectMaterialItemData
			{
				GroupItem = item,
				JumpCallback = HandleItemJumpCallback
			});
		}
		return list;
	}

	public override List<RoleDevelopSkillData> GetSkillDevelopData()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		int id = Id;
		RoleDevCultivateProject cultivateProject = GetCultivateProject();
		int[] prefectSkillLevelArray = cultivateProject.GetPrefectSkillLevelArray();
		int[] canLevelUpSkillNodeIndexList = RoleDevConfig.Instance.GetCanLevelUpSkillNodeIndexList();
		if (canLevelUpSkillNodeIndexList.Length != prefectSkillLevelArray.Length)
		{
			Log.Instance.Error((ELogModule)292, (ELogAuthor)98, "LevelUpSkillNodeIndexList长度与PrefectSkillLevel长度不一致", default(ReadOnlySpan<(string, object)>));
			return new List<RoleDevelopSkillData>();
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(id);
		bool flag = RoleModel.Instance.IsRoleOwned(id);
		RoleInfo value;
		SkillTree value2;
		for (int i = 0; i < canLevelUpSkillNodeIndexList.Length; i++)
		{
			int nodeIndex = canLevelUpSkillNodeIndexList[i];
			RoleSkillConfig instance = RoleSkillConfig.Instance;
			value = roleConfig.Value;
			value2 = instance.GetSkillTreeNodeByGroupIdAndIndex(value.SkillTreeGroupId, nodeIndex).Value;
			int id2 = value2.Id;
			list3.Add(id2);
			if (flag)
			{
				list.Add(RoleModel.Instance.GetRoleSkillTreeNodeLevel(id, id2));
			}
			else
			{
				list.Add(1);
			}
			list2.Add(prefectSkillLevelArray[i]);
		}
		int[] skillTreeConfigArrayArray = cultivateProject.GetSkillTreeConfigArrayArray();
		if (skillTreeConfigArrayArray != null)
		{
			int[] array = skillTreeConfigArrayArray;
			foreach (int nodeIndex2 in array)
			{
				RoleSkillConfig instance2 = RoleSkillConfig.Instance;
				value = roleConfig.Value;
				value2 = instance2.GetSkillTreeNodeByGroupIdAndIndex(value.SkillTreeGroupId, nodeIndex2).Value;
				int id3 = value2.Id;
				list3.Add(id3);
				if (flag)
				{
					list.Add(RoleModel.Instance.GetRoleSkillTreeNodeLevel(id, id3));
				}
				else
				{
					list.Add(0);
				}
				list2.Add(1);
			}
		}
		List<RoleDevelopSkillData> list4 = new List<RoleDevelopSkillData>();
		for (int k = 0; k < list3.Count; k++)
		{
			RoleDevelopSkillData item = new RoleDevelopSkillData
			{
				RoleId = id,
				SkillNodeId = list3[k],
				CurrentLevel = list[k],
				TargetLevel = list2[k],
				Index = k
			};
			list4.Add(item);
		}
		return list4;
	}

	public override bool IsSkillPlanFinished()
	{
		if (!RoleModel.Instance.IsRoleOwned(Id))
		{
			return false;
		}
		return GetSkillDevelopData().TrueForAll((RoleDevelopSkillData skill) => skill.CurrentLevel >= skill.TargetLevel);
	}

	public override List<RoleDevelopNeedItem> GetSkillPlanNeedItems()
	{
		Dictionary<int, RoleDevelopNeedItem> dictionary = new Dictionary<int, RoleDevelopNeedItem>();
		bool flag = RoleModel.Instance.IsRoleOwned(Id);
		foreach (RoleDevelopSkillData skillDevelopDatum in GetSkillDevelopData())
		{
			int skillNodeId = skillDevelopDatum.SkillNodeId;
			int currentLevel = (flag ? RoleModel.Instance.GetRoleSkillTreeNodeLevel(Id, skillNodeId) : skillDevelopDatum.CurrentLevel);
			int targetLevel = skillDevelopDatum.TargetLevel;
			CollectSkillNodeNeedItems(skillNodeId, currentLevel, targetLevel, dictionary);
		}
		return new List<RoleDevelopNeedItem>(dictionary.Values);
	}

	private void CollectSkillNodeNeedItems(int skillNodeId, int currentLevel, int targetLevel, Dictionary<int, RoleDevelopNeedItem> needItemMap)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (targetLevel - currentLevel <= 0)
		{
			return;
		}
		for (int i = currentLevel + 1; i <= targetLevel; i++)
		{
			IEnumerable<Nullable> roleSkillTreeConsume = RoleSkillConfig.Instance.GetRoleSkillTreeConsume(skillNodeId, i);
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
				if (!IsShouldSkipItem(key))
				{
					if (needItemMap.TryGetValue(key, out RoleDevelopNeedItem value3))
					{
						value3.Count += value2;
						continue;
					}
					needItemMap[key] = new RoleDevelopNeedItem
					{
						ItemId = key,
						Count = value2
					};
				}
			}
		}
	}

	public override List<RoleDevelopProjectMaterialItemData> GetSkillDevelopProjectViewItems()
	{
		List<RoleDevelopProjectMaterialItemData> list = new List<RoleDevelopProjectMaterialItemData>();
		foreach (RoleDevelopItemGroup item in RoleDevelopUtil.BuildGroupItemDataByNeedItems(GetSkillPlanNeedItems()))
		{
			list.Add(new RoleDevelopProjectMaterialItemData
			{
				GroupItem = item,
				JumpCallback = HandleItemJumpCallback
			});
		}
		return list;
	}

	public override bool IsShowUpgradeHint(ERoleDevelopCategoryType categoryType)
	{
		if (RoleModel.Instance.IsRoleOwned(Id))
		{
			switch (categoryType)
			{
			case ERoleDevelopCategoryType.Role:
				if (IsRoleDevelopFinished())
				{
					return false;
				}
				return RoleDevelopUtil.CheckIsAllNeedItemsEnoughOrCanBeFilled(GetRoleDevelopNeedItems());
			case ERoleDevelopCategoryType.Weapon:
			{
				WeaponInstance weaponInstance = DevelopRoleData.GetWeaponInstance();
				if (weaponInstance == null || !WeaponModel.Instance.IsWeaponHighQuality(weaponInstance) || IsWeaponDevelopFinished())
				{
					return false;
				}
				List<RoleDevelopNeedItem> list = new List<RoleDevelopNeedItem>();
				list.AddRange(GetWeaponUpgradeNeedItems());
				list.AddRange(GetWeaponBreachNeedItems());
				return RoleDevelopUtil.CheckIsAllNeedItemsEnoughOrCanBeFilled(list);
			}
			case ERoleDevelopCategoryType.Phantom:
				return false;
			case ERoleDevelopCategoryType.Skill:
				if (IsSkillPlanFinished())
				{
					return false;
				}
				return RoleDevelopUtil.CheckIsAllNeedItemsEnoughOrCanBeFilled(GetSkillPlanNeedItems());
			}
		}
		return false;
	}

	public override bool IsShowFinishHint(ERoleDevelopCategoryType categoryType)
	{
		if (RoleModel.Instance.IsRoleOwned(Id))
		{
			switch (categoryType)
			{
			case ERoleDevelopCategoryType.Role:
				return IsRoleDevelopFinished();
			case ERoleDevelopCategoryType.Weapon:
			{
				WeaponInstance weaponInstance = DevelopRoleData.GetWeaponInstance();
				if (weaponInstance == null || !WeaponModel.Instance.IsWeaponHighQuality(weaponInstance))
				{
					return false;
				}
				return IsWeaponDevelopFinished();
			}
			case ERoleDevelopCategoryType.Phantom:
				return false;
			case ERoleDevelopCategoryType.Skill:
				return IsSkillPlanFinished();
			}
		}
		return false;
	}

	public override bool IsShowCanImproveHint(ERoleDevelopCategoryType categoryType)
	{
		if (RoleModel.Instance.IsRoleOwned(Id))
		{
			switch (categoryType)
			{
			case ERoleDevelopCategoryType.Role:
				return RoleDevelopUtil.GetRoleState(Id) == ERoleDevelopRoleState.LevelNotEnough;
			case ERoleDevelopCategoryType.Weapon:
			{
				ERoleDevelopWeaponState weaponState = RoleDevelopUtil.GetWeaponState(Id);
				if ((uint)(weaponState - 2) <= 1u)
				{
					return true;
				}
				return false;
			}
			case ERoleDevelopCategoryType.Phantom:
				return RoleDevelopUtil.GetPhantomState(Id) != ERoleDevelopPhantomState.Complete;
			case ERoleDevelopCategoryType.Skill:
				return RoleDevelopUtil.GetSkillState(Id) == ERoleDevelopSkillState.PlanNotFinished;
			}
		}
		return false;
	}

	public override bool IsRoleDevelopFinished()
	{
		if (IsRoleReachTargetLevel())
		{
			return IsRoleReachBreachLevel();
		}
		return false;
	}

	public override bool IsWeaponDevelopFinished()
	{
		if (IsWeaponReachTargetLevel())
		{
			return IsWeaponReachBreachLevel();
		}
		return false;
	}

	public override bool IsRoleReachTargetLevel()
	{
		return GetRoleLevel() >= GetRoleTargetLevel();
	}

	public override bool IsRoleReachBreachLevel()
	{
		return GetRoleBreachLevel() >= GetRoleTargetBreachLevel();
	}

	public override bool IsWeaponReachTargetLevel()
	{
		return DevelopRoleData.GetWeaponLevel() >= GetWeaponTargetLevel();
	}

	public override bool IsWeaponReachBreachLevel()
	{
		return DevelopRoleData.GetWeaponBreachLevel() >= DevelopRoleData.GetWeaponTargetBreachLevel();
	}
}
