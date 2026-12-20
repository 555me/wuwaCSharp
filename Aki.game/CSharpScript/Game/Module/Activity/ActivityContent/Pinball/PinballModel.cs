using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball;

[Model(0)]
public class PinballModel : ModelBase
{
	private int ActivityDataIdInternal = -1;

	public int CurLevelConfigId;

	public int CurLevelId;

	private UUIItem? BattleCenterRootItem;

	public List<int> SelectRoleHandleList = new List<int>();

	public int CurrentFormationLevel;

	private static PinballModel? _Instance;

	public PinballActivityData ActivityData => ActivityModel.Instance.GetActivityById(ActivityDataIdInternal) as PinballActivityData;

	public static PinballModel Instance => _Instance;

	public void SetActivityId(int id)
	{
		ActivityDataIdInternal = id;
	}

	public PinballActivityData? GetActivityDataByActivityId(int activityId)
	{
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(activityId);
		if (activityById == null)
		{
			return null;
		}
		return activityById as PinballActivityData;
	}

	public List<PinballWeaponData> GetAllWeaponDataList()
	{
		return ActivityData.GetWeaponDataAll();
	}

	public PinballWeaponData? GetWeaponDataByIncId(int incId)
	{
		return ActivityData.GetWeaponDataByIncId(incId);
	}

	public void RemoveWeaponData(List<int> incIdList)
	{
		ActivityData.RemoveWeaponData(incIdList);
		ActivityData.UpdateRoleWeaponRedDot();
	}

	public int GetWeaponItemCount(int configId)
	{
		return ActivityData?.GetWeaponCountByConfigId(configId) ?? 0;
	}

	public string GetFormatAttributeValueString(PinballPropertyIndex config, float attributeValue)
	{
		float num = attributeValue;
		if (config.ShowCoefficient > 1)
		{
			num /= (float)config.ShowCoefficient;
		}
		if (config.IsPercent)
		{
			int num2 = 100;
			return MathUtils.Instance.GetFloatPointFloorString((double)(num / (float)num2), 1) + "%";
		}
		return ((int)Math.Floor(num)).ToString();
	}

	public int GetMaxLevelByGroupId(int groupId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PinballRoleLevelConfig> pinballRoleLevelConfigListByGroupId = PinballConfig.Instance.GetPinballRoleLevelConfigListByGroupId(groupId);
		int num = 0;
		if (pinballRoleLevelConfigListByGroupId != null)
		{
			foreach (PinballRoleLevelConfig item in pinballRoleLevelConfigListByGroupId)
			{
				PinballRoleLevelConfig current = item;
				num = Math.Max(num, current.Level);
			}
		}
		return num;
	}

	public int GetMaxLevelByPinballRoleConfig(PinballRoleConfig roleConfig)
	{
		return GetMaxLevelByGroupId(roleConfig.GradeUpGroup);
	}

	public int GetMaxLevelByPinballByRoleId(int roleId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(roleId);
		if (!pinballRoleConfigById.HasValue)
		{
			return 0;
		}
		return GetMaxLevelByPinballRoleConfig(pinballRoleConfigById.Value);
	}

	public string GetRoleNameByPinballRoleConfig(PinballRoleConfig roleConfig)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig2 = RoleConfig.Instance.GetRoleConfig(roleConfig.RoleId);
		object obj;
		if (!roleConfig2.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig2.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetRoleNameByPinballRoleId(int roleId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(roleId);
		if (!pinballRoleConfigById.HasValue)
		{
			return "";
		}
		return GetRoleNameByPinballRoleConfig(pinballRoleConfigById.Value);
	}

	public int GetRoleLevelUpCostItemId(int activityId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballActivityConfigByActivityId = PinballConfig.Instance.GetPinballActivityConfigByActivityId(activityId);
		if (!pinballActivityConfigByActivityId.HasValue)
		{
			return 0;
		}
		PinballActivity value = pinballActivityConfigByActivityId.Value;
		return value.ExpItemId;
	}

	public int GetRoleLevelUpCostCount(int gradeUpGroup, int curLevel, int targetLevel)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		for (int i = curLevel; i < targetLevel; i++)
		{
			Nullable pinballRoleLevelConfigByGroupIdAndLevel = PinballConfig.Instance.GetPinballRoleLevelConfigByGroupIdAndLevel(gradeUpGroup, i);
			if (pinballRoleLevelConfigByGroupIdAndLevel.HasValue)
			{
				int num2 = num;
				PinballRoleLevelConfig value = pinballRoleLevelConfigByGroupIdAndLevel.Value;
				num = num2 + value.Consume;
			}
		}
		return num;
	}

	public bool IsRoleMaxLevel(int roleId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(roleId);
		if (!pinballRoleConfigById.HasValue)
		{
			return false;
		}
		int maxLevelByPinballRoleConfig = GetMaxLevelByPinballRoleConfig(pinballRoleConfigById.Value);
		PinballRoleData roleData = Instance.ActivityData.GetRoleData(roleId);
		if (roleData == null)
		{
			return false;
		}
		return roleData.GetLevel() >= maxLevelByPinballRoleConfig;
	}

	public int GetPinballWeaponPackageCapacity()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int itemTypeId = 10;
		ItemMainType value = InventoryConfig.Instance.GetItemMainTypeConfig(itemTypeId).Value;
		int packageId = value.PackageId;
		PackageCapacity value2 = InventoryConfig.Instance.GetPackageConfig(packageId).Value;
		return value2.Capacity;
	}

	public void SetBattleCenterRootItem(UUIItem item)
	{
		BattleCenterRootItem = item;
	}

	public UUIItem? GetBattleCenterRootItem()
	{
		return BattleCenterRootItem;
	}

	public void ClearBattleCenterRootItem()
	{
		BattleCenterRootItem = null;
	}

	public int GetSelectRoleFormationNumber(int roleId)
	{
		return SelectRoleHandleList.IndexOf(roleId) + 1;
	}

	public void UnSelectRoleInHandleList(int roleId)
	{
		SelectRoleHandleList.RemoveAll((int id) => id == roleId);
	}

	public void SelectRoleInHandleList(int roleId)
	{
		SelectRoleHandleList.Add(roleId);
	}

	public List<int> GetPinballCanSelectRoleList()
	{
		return ActivityData?.GetUnlockRoleList() ?? new List<int>();
	}

	public int GetPinballSelectRoleLevelAverage(List<int> roleIdList)
	{
		if (roleIdList.Count <= 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int roleId in roleIdList)
		{
			num += GetRoleLevel(roleId);
		}
		return num / roleIdList.Count;
	}

	public List<int> GetPinballLevelLastSelectedRoleList(int formationGroup)
	{
		PinballActivityData activityData = ActivityData;
		if (activityData != null && activityData.LevelFormationMap.TryGetValue(formationGroup, out int[] value))
		{
			return new List<int>(value);
		}
		return new List<int>();
	}

	public PinballRoleData? GetRoleData(int roleId)
	{
		return ActivityData?.GetRoleData(roleId);
	}

	public bool IsRoleUnlock(int roleId)
	{
		return ActivityData?.GetRoleData(roleId) != null;
	}

	public int GetRoleLevel(int roleId)
	{
		return (ActivityData?.GetRoleData(roleId)?.GetLevel()).GetValueOrDefault();
	}

	public PinballWeaponData? GetRoleWeapon(int roleId)
	{
		return ActivityData?.GetRoleData(roleId)?.GetWeaponData();
	}

	public bool IsRecommendRole(int roleId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentFormationLevel == 0)
		{
			return false;
		}
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(CurrentFormationLevel);
		if (!pinballLevelConfigById.HasValue)
		{
			return false;
		}
		PinballLevelConfig value = pinballLevelConfigById.Value;
		int recommendRoleLength = value.RecommendRoleLength;
		for (int i = 0; i < recommendRoleLength; i++)
		{
			value = pinballLevelConfigById.Value;
			if (value.RecommendRole(i) == roleId)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsRoleFunctionOpen()
	{
		return ActivityData?.IsRoleFunctionOpen() ?? false;
	}

	public bool GetRoleRedDot(int activityId, int roleId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		PinballActivityData activityDataByActivityId = GetActivityDataByActivityId(activityId);
		if (activityDataByActivityId == null)
		{
			return false;
		}
		PinballRoleData roleData = activityDataByActivityId.GetRoleData(roleId);
		if (roleData == null)
		{
			return false;
		}
		if (roleData.IsLocked())
		{
			return false;
		}
		PinballRoleConfig config = roleData.GetConfig();
		int subId = config.SubId;
		return ActivityModel.Instance.GetActivityCacheData(activityId, 0, subId, 0, 0) == 0;
	}

	public HashSet<int> CollectMonsterTypesByLevel(int levelId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		IReadOnlyList<PinballWaveConfig> pinballWaveConfigListByLevel = PinballConfig.Instance.GetPinballWaveConfigListByLevel(levelId);
		if (pinballWaveConfigListByLevel == null)
		{
			return hashSet;
		}
		foreach (PinballWaveConfig item in pinballWaveConfigListByLevel)
		{
			PinballWaveConfig current = item;
			int monsterSpawnGroupLength = current.MonsterSpawnGroupLength;
			for (int i = 0; i < monsterSpawnGroupLength; i++)
			{
				int id = current.MonsterSpawnGroup(i);
				Nullable pinballSpawnConfigById = PinballConfig.Instance.GetPinballSpawnConfigById(id);
				if (pinballSpawnConfigById.HasValue)
				{
					PinballSpawnConfig value = pinballSpawnConfigById.Value;
					int monsterIdsLength = value.MonsterIdsLength;
					for (int j = 0; j < monsterIdsLength; j++)
					{
						value = pinballSpawnConfigById.Value;
						int id2 = value.MonsterIds(j);
						Nullable pinballMonsterConfigById = PinballConfig.Instance.GetPinballMonsterConfigById(id2);
						PinballMonster value2 = pinballMonsterConfigById.Value;
						hashSet.Add(value2.MonsterType);
					}
				}
			}
		}
		return hashSet;
	}

	public BuffView? CreateBuffView(int buffId, int buffCount)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballBuffConfigById = PinballConfig.Instance.GetPinballBuffConfigById(buffId);
		if (!pinballBuffConfigById.HasValue)
		{
			return null;
		}
		BuffView buffView = new BuffView
		{
			BuffId = buffId
		};
		PinballBuffConfig value = pinballBuffConfigById.Value;
		buffView.BuffType = (EPinballBuffType)value.BuffType;
		buffView.BuffCount = buffCount;
		value = pinballBuffConfigById.Value;
		buffView.Sort = value.Sort;
		return buffView;
	}

	public List<IBuffView> GetBuffViewList(List<IBuffView> rawBuffViewList, int targetCount = -1)
	{
		int num = ((targetCount >= 0) ? targetCount : rawBuffViewList.Count);
		List<IBuffView> list = new List<IBuffView>();
		List<IBuffView> list2 = new List<IBuffView>();
		foreach (IBuffView rawBuffView in rawBuffViewList)
		{
			if (rawBuffView.BuffType == EPinballBuffType.Special)
			{
				list2.Add(rawBuffView);
			}
		}
		list2.Sort((IBuffView a, IBuffView b) => b.Sort - a.Sort);
		list.AddRange(list2);
		MergeBuffByType(rawBuffViewList, EPinballBuffType.Critical, list);
		MergeBuffByType(rawBuffViewList, EPinballBuffType.Attack, list);
		MergeBuffByType(rawBuffViewList, EPinballBuffType.Defense, list);
		if (list.Count > num)
		{
			return list.GetRange(0, num);
		}
		return list;
	}

	private void MergeBuffByType(List<IBuffView> rawBuffViewList, EPinballBuffType buffType, List<IBuffView> buffViewList)
	{
		List<IBuffView> list = new List<IBuffView>();
		foreach (IBuffView rawBuffView in rawBuffViewList)
		{
			if (rawBuffView.BuffType == buffType)
			{
				list.Add(rawBuffView);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		int num = 0;
		foreach (IBuffView item2 in list)
		{
			num += item2.BuffCount;
		}
		BuffView item = new BuffView
		{
			BuffId = 0,
			BuffType = buffType,
			BuffCount = num,
			Sort = 0
		};
		buffViewList.Add(item);
	}

	public int GetPersonWeaponType(int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(roleId);
		if (!pinballRoleConfigById.HasValue)
		{
			return 0;
		}
		PinballRoleConfig value = pinballRoleConfigById.Value;
		return value.PersonWeaponType;
	}

	public bool CheckWeaponCanEquip(PinballWeaponData weaponData, int weaponType, int personWeaponType)
	{
		if (weaponData.Type != weaponType)
		{
			return false;
		}
		if (weaponData.GetIsPersonWeapon() && weaponData.PersonType != personWeaponType)
		{
			return false;
		}
		return true;
	}

	public bool GetWeaponRedDot(int activityId, int roleId)
	{
		return GetActivityDataByActivityId(activityId)?.GetRoleWeaponRedDot(roleId) ?? false;
	}

	public static PinballModel GetOrCreateInstance()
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
		_Instance = new PinballModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PinballModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
