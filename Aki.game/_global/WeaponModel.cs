using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.RoleUi;
using Google.Protobuf.Collections;
using UnrealEngine;

[Model(0)]
public class WeaponModel : ModelBase
{
	private readonly Dictionary<int, WeaponInstance> WeaponDataMap = new Dictionary<int, WeaponInstance>();

	private readonly Dictionary<int, int> RoleWeaponDataMap = new Dictionary<int, int>();

	private EWeaponViewName CurSelectViewName;

	private readonly ConditionalWeakTable<USkeletalMeshComponent, object> WeaponBreachLevelMap = new ConditionalWeakTable<USkeletalMeshComponent, object>();

	public int BlueprintWeaponEquippedRoleId;

	public bool LevelUpConfirmTipsNotShow;

	private static WeaponModel? _Instance;

	public static WeaponModel Instance => _Instance;

	public void AddWeaponData(WeaponItem weaponItem)
	{
		WeaponInstance weaponInstance = CreateWeaponInstance(weaponItem);
		int? incId = weaponInstance.GetIncId();
		WeaponDataMap[incId.Value] = weaponInstance;
		if (weaponInstance.HasRole())
		{
			int roleId = weaponInstance.GetRoleId();
			RoleWeaponDataMap[roleId] = incId.Value;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("roleId", roleId);
			buffer[1] = ("incId", incId);
			instance.Info((ELogModule)63, (ELogAuthor)44, "武器设置", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void RemoveWeaponData(int incId)
	{
		if (WeaponDataMap.TryGetValue(incId, out WeaponInstance value))
		{
			if (value.HasRole())
			{
				int roleId = value.GetRoleId();
				RoleWeaponDataMap.Remove(roleId);
			}
			WeaponDataMap.Remove(incId);
		}
	}

	protected WeaponInstance CreateWeaponInstance(WeaponItem weaponItem)
	{
		WeaponInstance weaponInstance = new WeaponInstance();
		weaponInstance.SetWeaponItem(weaponItem);
		return weaponInstance;
	}

	public void SetWeaponLevelData(int incId, int exp, int level)
	{
		if (WeaponDataMap.TryGetValue(incId, out WeaponInstance value))
		{
			value.SetExp(exp);
			value.SetLevel(level);
		}
	}

	public void SetWeaponBreachData(int incId, int breach)
	{
		if (WeaponDataMap.TryGetValue(incId, out WeaponInstance value))
		{
			value.SetBreachLevel(breach);
		}
	}

	public void SetWeaponResonanceData(int incId, int resonanceLevel)
	{
		if (WeaponDataMap.TryGetValue(incId, out WeaponInstance value))
		{
			value.SetResonanceLevel(resonanceLevel);
		}
	}

	public int GetWeaponLevelById(int incId)
	{
		if (WeaponDataMap.TryGetValue(incId, out WeaponInstance value))
		{
			return value.GetLevel();
		}
		return 0;
	}

	public WeaponDataBase GetWeaponDataByRoleDataId(int roleDataId, bool isSelf = true)
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleDataId, isSelf);
		if (roleDataById.IsTrialRole())
		{
			return (roleDataById as RoleRobotData).GetWeaponData();
		}
		if (roleDataById.IsOnlineRole())
		{
			return (roleDataById as RoleOnlineInstanceData).GetWeaponData();
		}
		WeaponInstance weaponInstanceByRoleId = GetWeaponInstanceByRoleId(roleDataId);
		if (weaponInstanceByRoleId != null)
		{
			return weaponInstanceByRoleId;
		}
		Log.Instance.Error((ELogModule)63, (ELogAuthor)59, "获取不到武器数据", new ReadOnlySpan<(string, object)>(("roleDataId", (object)roleDataId)));
		return null;
	}

	public int? GetWeaponIdByRoleDataId(int roleDataId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleDataId);
		if (roleDataById == null)
		{
			RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleDataId).Value;
			return value.InitWeaponItemId;
		}
		if (roleDataById.IsTrialRole())
		{
			return (roleDataById as RoleRobotData).GetWeaponData().GetItemId();
		}
		WeaponInstance weaponInstanceByRoleId = GetWeaponInstanceByRoleId(roleDataId);
		if (weaponInstanceByRoleId != null)
		{
			return weaponInstanceByRoleId.GetItemId();
		}
		Log.Instance.Error((ELogModule)63, (ELogAuthor)59, "获取不到武器数据", new ReadOnlySpan<(string, object)>(("roleDataId", (object)roleDataId)));
		return null;
	}

	public WeaponInstance GetWeaponInstanceByRoleId(int roleId)
	{
		if (RoleWeaponDataMap.TryGetValue(roleId, out var value) && WeaponDataMap.TryGetValue(value, out WeaponInstance value2))
		{
			return value2;
		}
		return null;
	}

	public WeaponInstance GetWeaponDataByIncId(int incId)
	{
		if (WeaponDataMap.TryGetValue(incId, out WeaponInstance value))
		{
			return value;
		}
		return null;
	}

	public void WeaponRoleLoadEquip(RepeatedField<RoleLoadEquipData> weaponEquipDataList)
	{
		if (weaponEquipDataList == null)
		{
			return;
		}
		foreach (RoleLoadEquipData weaponEquipData in weaponEquipDataList)
		{
			int roleID = weaponEquipData.RoleID;
			int equipIncID = weaponEquipData.EquipIncID;
			ChangeWeaponEquip(equipIncID, roleID);
		}
		EventSystem.Instance.Emit(EEventName.EquipWeapon);
		foreach (RoleLoadEquipData weaponEquipData2 in weaponEquipDataList)
		{
			if (weaponEquipData2.RoleID > 0)
			{
				EventSystem.Instance.Emit(EEventName.WeaponRoleEquipChanged, weaponEquipData2.RoleID);
			}
		}
	}

	public void WeaponLevelUpResponse(WeaponLevelUpResponse response)
	{
		SetWeaponLevelData(response.IncId, response.WeaponExp, response.WeaponLevel);
		EventSystem.Instance.Emit(EEventName.WeaponLevelUp);
		if (WeaponDataMap.TryGetValue(response.IncId, out WeaponInstance value) && value.HasRole())
		{
			EventSystem.Instance.Emit(EEventName.WeaponRoleLevelUp, value.GetRoleId());
		}
		WeaponLevelUpReceiveItem(response.ItemMap);
	}

	private void WeaponLevelUpReceiveItem(MapField<int, int> itemMap)
	{
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in itemMap)
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(item2.Key, 0), item2.Value);
			list.Add(item);
		}
		EventSystem.Instance.Emit(EEventName.WeaponLevelUpReceiveItem, (IReadOnlyList<TItem>)list);
	}

	public void ChangeWeaponEquip(int incId, int roleId)
	{
		if (WeaponDataMap.TryGetValue(incId, out WeaponInstance value))
		{
			int roleId2 = value.GetRoleId();
			if (roleId2 > 0)
			{
				RoleWeaponDataMap[roleId2] = 0;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("lastRoleId", roleId2);
				buffer[1] = ("incId", 0);
				instance.Info((ELogModule)63, (ELogAuthor)44, "武器设置", (ReadOnlySpan<(string, object)>)buffer);
			}
			value.SetRoleId(roleId);
			if (roleId > 0)
			{
				RoleWeaponDataMap[roleId] = incId;
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("roleId", roleId);
				buffer2[1] = ("incId", incId);
				instance2.Info((ELogModule)63, (ELogAuthor)44, "武器设置", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
	}

	public float GetCurveValue(int curveId, float baseValue, int level, int breach)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable weaponPropertyGrowthConfig = WeaponConfig.Instance.GetWeaponPropertyGrowthConfig(curveId, level, breach);
		int num;
		if (!weaponPropertyGrowthConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			WeaponPropertyGrowth valueOrDefault = weaponPropertyGrowthConfig.GetValueOrDefault();
			num = valueOrDefault.CurveValue;
		}
		return baseValue * ((float)num / 10000f);
	}

	public List<WeaponItemData> GetWeaponListFromReplace(int weaponType)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		List<WeaponItemData> list = new List<WeaponItemData>();
		foreach (WeaponItemData weaponItemData in InventoryModel.Instance.GetWeaponItemDataList())
		{
			WeaponConf value = GetWeaponDataByIncId(weaponItemData.GetUniqueId()).GetWeaponConfig().Value;
			if (value.WeaponType == weaponType)
			{
				list.Add(weaponItemData);
			}
		}
		return list;
	}

	public List<ItemDataBase> GetResonanceMaterialList(int incId)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		InventoryModel instance = InventoryModel.Instance;
		WeaponInstance weaponDataByIncId = GetWeaponDataByIncId(incId);
		int itemId = weaponDataByIncId.GetItemId();
		HashSet<ItemDataBase> itemDataBaseByMainType = instance.GetItemDataBaseByMainType(InventoryDefine.EItemMainTypeId.Weapon);
		List<ItemDataBase> list = new List<ItemDataBase>();
		foreach (ItemDataBase item in itemDataBaseByMainType)
		{
			if (item.GetConfigId() == itemId && item.GetUniqueId() != incId && !GetWeaponDataByIncId(item.GetUniqueId()).HasRole())
			{
				list.Add(item);
			}
		}
		WeaponReson value = weaponDataByIncId.GetResonanceConfig().Value;
		int[] array = value.AlternativeConsume();
		if (array != null && array.Length != 0)
		{
			int[] array2 = array;
			foreach (int configId in array2)
			{
				foreach (ItemDataBase item2 in instance.GetItemDataBaseByConfigId(configId))
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public List<ItemInfo> GetWeaponExpMaterialList()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ItemDataBase item in InventoryModel.Instance.GetItemDataBaseByMainType(InventoryDefine.EItemMainTypeId.Weapon))
		{
			if (item.GetType() == InventoryDefine.EItemType.WeaponMaterial)
			{
				Nullable config = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(item.GetConfigId());
				if (config.HasValue)
				{
					list.Add(config.Value);
				}
			}
		}
		list.Sort((ItemInfo a, ItemInfo b) => b.QualityId - a.QualityId);
		return list;
	}

	public Dictionary<int, int> GetCanChangeMaterialList(int overExp)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<ItemInfo> list = ConfigCommon.ToList<ItemInfo>(CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfigListByItemType(4));
		list.Sort(ExpItemDataListSort);
		int num = overExp;
		foreach (ItemInfo item in list)
		{
			ItemInfo current = item;
			Nullable weaponExpItemConfig = WeaponConfig.Instance.GetWeaponExpItemConfig(current.Id);
			int num2 = num;
			WeaponExpItem value = weaponExpItemConfig.Value;
			if (num2 >= value.BasicExp)
			{
				float num3 = num;
				value = weaponExpItemConfig.Value;
				double num4 = Math.Floor(num3 / (float)value.BasicExp);
				dictionary[current.Id] = (int)num4;
				int num5 = num;
				value = weaponExpItemConfig.Value;
				num = num5 % value.BasicExp;
			}
		}
		return dictionary;
	}

	private int ExpItemDataListSort(ItemInfo a, ItemInfo b)
	{
		return b.QualityId - a.QualityId;
	}

	public int GetResonanceNeedMoney(int resonanceId, int startLevel, int endLevel)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		for (int i = startLevel; i < endLevel; i++)
		{
			int num2 = num;
			WeaponReson value = WeaponConfig.Instance.GetWeaponResonanceConfig(resonanceId, i).Value;
			num = num2 + value.GoldConsume;
		}
		return num;
	}

	public int GetWeaponBreachMaxLevel(int breachId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WeaponBreach> weaponBreachList = WeaponConfig.Instance.GetWeaponBreachList(breachId);
		int count = weaponBreachList.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			WeaponBreach val = weaponBreachList[i];
			if (val.Level > num)
			{
				num = val.Level;
			}
		}
		return num;
	}

	public int GetWeaponItemBaseExp(ItemDataBase itemData)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (itemData.GetType() == InventoryDefine.EItemType.WeaponMaterial)
		{
			WeaponExpItem value = WeaponConfig.Instance.GetWeaponExpItemConfig(itemData.GetConfigId()).Value;
			return value.BasicExp;
		}
		WeaponQualityInfo value2 = WeaponConfig.Instance.GetWeaponQualityInfo(itemData.GetQuality()).Value;
		return value2.BasicExp;
	}

	public string[] GetWeaponConfigDescParams(WeaponConf weaponConfig, int resonanceLevel)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		StringArray[] array = weaponConfig.DescParams();
		for (int i = 0; i < array.Length; i++)
		{
			StringArray val = array[i];
			if (((object)val/*cast due to constrained. prefix*/).ToString() != "")
			{
				int num = ((resonanceLevel >= val.ArrayStringLength) ? val.ArrayStringLength : resonanceLevel);
				string item = val.ArrayString(num - 1);
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public EWeaponViewName GetCurSelectViewName()
	{
		return CurSelectViewName;
	}

	public void SetCurSelectViewName(EWeaponViewName name)
	{
		CurSelectViewName = name;
	}

	public void SetWeaponBreachLevelForMesh(USkeletalMeshComponent meshComp, int breachLevel)
	{
		WeaponBreachLevelMap.AddOrUpdate(meshComp, breachLevel);
	}

	public int GetWeaponBreachLevelForMesh(USkeletalMeshComponent? meshComp)
	{
		if (meshComp != null && WeaponBreachLevelMap.TryGetValue(meshComp, out object value) && value is int)
		{
			return (int)value;
		}
		return 0;
	}

	public bool IsWeaponUsedByUncommonRole(int incId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		WeaponInstance weaponDataByIncId = Instance.GetWeaponDataByIncId(incId);
		if (weaponDataByIncId != null)
		{
			RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(weaponDataByIncId.GetRoleId());
			if (roleInstanceById != null)
			{
				RoleInfo roleConfig = roleInstanceById.GetRoleConfig();
				if (roleConfig.RoleType != 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CanItemUseAsExpItem(ItemDataBase itemData)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (itemData.GetType() == InventoryDefine.EItemType.Weapon && itemData.GetUniqueId() > 0)
		{
			WeaponInstance weaponDataByIncId = GetWeaponDataByIncId(itemData.GetUniqueId());
			if (!weaponDataByIncId.HasRole())
			{
				WeaponConf itemConfig = weaponDataByIncId.GetItemConfig();
				if (itemConfig.QualityId < 5)
				{
					goto IL_0042;
				}
			}
			return false;
		}
		goto IL_0042;
		IL_0042:
		return true;
	}

	public bool IsWeaponHighQuality(WeaponInstance weaponInstance)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		int weaponQualityCheck = WeaponConfig.Instance.GetWeaponQualityCheck();
		WeaponConf itemConfig = weaponInstance.GetItemConfig();
		return itemConfig.QualityId > weaponQualityCheck;
	}

	public bool IsWeaponHighLevel(WeaponInstance weaponInstance)
	{
		int weaponLevelCheck = WeaponConfig.Instance.GetWeaponLevelCheck();
		return weaponInstance.GetLevel() > weaponLevelCheck;
	}

	public bool IsWeaponHighResonanceLevel(WeaponInstance weaponInstance)
	{
		int weaponResonanceCheck = WeaponConfig.Instance.GetWeaponResonanceCheck();
		return weaponInstance.GetResonanceLevel() > weaponResonanceCheck;
	}

	public bool HasWeaponResonance(WeaponInstance weaponInstance)
	{
		return weaponInstance.GetResonanceLevel() > 1;
	}

	public int GetWeaponItemExp(int incId, int configId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (incId > 0)
		{
			WeaponInstance weaponDataByIncId = GetWeaponDataByIncId(incId);
			if (weaponDataByIncId != null)
			{
				return weaponDataByIncId.GetMaterialExp();
			}
		}
		WeaponExpItem value = WeaponConfig.Instance.GetWeaponExpItemConfig(configId).Value;
		return value.BasicExp;
	}

	public int GetWeaponItemExpCost(int incId, int configId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (incId > 0)
		{
			WeaponInstance weaponDataByIncId = GetWeaponDataByIncId(incId);
			if (weaponDataByIncId != null)
			{
				return weaponDataByIncId.GetMaterialCost();
			}
		}
		WeaponExpItem value = WeaponConfig.Instance.GetWeaponExpItemConfig(configId).Value;
		return value.Cost;
	}

	public int GetWeaponExpItemListCost(TCommonMultipleConsumeData[] itemList)
	{
		int num = 0;
		for (int i = 0; i < itemList.Length; i++)
		{
			TCommonMultipleConsumeData tCommonMultipleConsumeData = itemList[i];
			if (tCommonMultipleConsumeData.ItemData.ItemId == 0)
			{
				break;
			}
			int weaponItemExpCost = GetWeaponItemExpCost(tCommonMultipleConsumeData.ItemData.IncId, tCommonMultipleConsumeData.ItemData.ItemId);
			num += weaponItemExpCost * tCommonMultipleConsumeData.Count;
		}
		return num;
	}

	public List<ItemDataBase> GetWeaponExpItemList(int? incId)
	{
		List<ItemDataBase> list = new List<ItemDataBase>();
		foreach (ItemDataBase item in InventoryModel.Instance.GetItemDataBaseByMainType(InventoryDefine.EItemMainTypeId.Weapon))
		{
			if (CanItemUseAsExpItem(item) && incId != item.GetUniqueId())
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<ItemDataBase> GetWeaponExpItemListUseToAuto(int? incId)
	{
		List<ItemDataBase> list = new List<ItemDataBase>();
		foreach (ItemDataBase weaponExpItem in GetWeaponExpItemList(incId))
		{
			if (weaponExpItem.GetIsLock())
			{
				continue;
			}
			if (weaponExpItem.GetType() == InventoryDefine.EItemType.Weapon)
			{
				WeaponInstance weaponDataByIncId = GetWeaponDataByIncId(weaponExpItem.GetUniqueId());
				if (IsWeaponHighResonanceLevel(weaponDataByIncId) || IsWeaponHighLevel(weaponDataByIncId))
				{
					continue;
				}
			}
			list.Add(weaponExpItem);
		}
		GetWeaponExpItemListWithSort(list);
		return list;
	}

	public List<ItemDataBase> GetWeaponExpItemListWithSort(List<ItemDataBase> dataList)
	{
		HashSet<int> hashSet = new HashSet<int>();
		hashSet.Add(2);
		hashSet.Add(10);
		hashSet.Add(8);
		SortModel.Instance.SortDataByData(dataList, ESortDataType.Weapon, hashSet, isAscending: true);
		return dataList;
	}

	public List<ISelectedData> AutoAddExpItem(int needExp, int maxCount, ISelectedData[] sourceList, Func<ISelectedData, int> getExp)
	{
		int num = needExp;
		List<ISelectedData> list = new List<ISelectedData>();
		foreach (ISelectedData selectedData in sourceList)
		{
			if (list.Count >= maxCount || num <= 0)
			{
				break;
			}
			int num2 = getExp(selectedData);
			int val = (int)Math.Ceiling((float)num / (float)num2);
			int val2 = selectedData.Count - selectedData.SelectedCount;
			int num3 = selectedData.SelectedCount + Math.Min(val, val2);
			if (num3 > 0)
			{
				SelectedData item = new SelectedData
				{
					IncId = selectedData.IncId,
					ItemId = selectedData.ItemId,
					Count = selectedData.Count,
					SelectedCount = num3
				};
				list.Add(item);
				num -= num3 * num2;
			}
		}
		return list;
	}

	public bool CheckSatisfyExp(int needExp, int maxCount, ISelectedData[] sourceList, Func<ISelectedData, int> getExp)
	{
		int num = needExp;
		int num2 = 0;
		foreach (ISelectedData selectedData in sourceList)
		{
			if (num2 >= maxCount || num <= 0)
			{
				break;
			}
			int num3 = getExp(selectedData);
			int val = (int)Math.Ceiling((float)num / (float)num3);
			int val2 = selectedData.Count - selectedData.SelectedCount;
			int num4 = selectedData.SelectedCount + Math.Min(val, val2);
			if (num4 > 0)
			{
				num2++;
				num -= num4 * num3;
			}
		}
		return num <= 0;
	}

	public void AutoAddExpItemEx(int needExp, ISelectedData[] sourceList, Func<ISelectedData, int> getExp)
	{
		int num = needExp;
		foreach (ISelectedData selectedData in sourceList)
		{
			if (num > 0)
			{
				int num2 = getExp(selectedData);
				int val = (int)Math.Ceiling((float)num / (float)num2);
				int val2 = selectedData.Count - selectedData.SelectedCount;
				num -= (selectedData.SelectedCount += Math.Min(val, val2)) * num2;
				continue;
			}
			break;
		}
	}

	public IWeaponAttributeParam[] GetWeaponAttributeParamList(WeaponConf weaponConfig)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		return new IWeaponAttributeParam[2]
		{
			new WeaponAttributeParam
			{
				PropId = weaponConfig.FirstPropId.Value,
				CurveId = weaponConfig.FirstCurve
			},
			new WeaponAttributeParam
			{
				PropId = weaponConfig.SecondPropId.Value,
				CurveId = weaponConfig.SecondCurve
			}
		};
	}

	public EWeaponBreachState GetWeaponBreachState(int incId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		WeaponInstance weaponDataByIncId = GetWeaponDataByIncId(incId);
		Nullable breachConfig = weaponDataByIncId.GetBreachConfig();
		LevelGeneralController instance = LevelGeneralController.Instance;
		WeaponBreach value = breachConfig.Value;
		if (!instance.CheckCondition(value.ConditionId.ToString(), null, true))
		{
			return EWeaponBreachState.NoEnoughCondition;
		}
		Nullable breachConsume = weaponDataByIncId.GetBreachConsume();
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = breachConsume.Value;
			if (num2 >= value.ConsumeLength)
			{
				break;
			}
			value = breachConsume.Value;
			Nullable val = value.Consume(num);
			DicIntInt value2 = val.Value;
			int key = value2.Key;
			value2 = val.Value;
			int value3 = value2.Value;
			if (InventoryModel.Instance.GetItemCountByConfigId(key) < value3)
			{
				return EWeaponBreachState.NoEnoughMaterial;
			}
			num++;
		}
		value = breachConfig.Value;
		int goldConsume = value.GoldConsume;
		if (InventoryModel.Instance.GetItemCountByConfigId(2) < goldConsume)
		{
			return EWeaponBreachState.NoEnoughMoney;
		}
		return EWeaponBreachState.CanBreach;
	}

	public bool RedDotWeaponBreachCondition(int roleId)
	{
		WeaponInstance weaponInstanceByRoleId = GetWeaponInstanceByRoleId(roleId);
		if (weaponInstanceByRoleId == null || !weaponInstanceByRoleId.CanGoBreach())
		{
			return false;
		}
		return GetWeaponBreachState(weaponInstanceByRoleId.GetIncId().Value) == EWeaponBreachState.CanBreach;
	}

	public bool RedDotWeaponResonanceCondition(int weaponIncId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		WeaponInstance weaponDataByIncId = GetWeaponDataByIncId(weaponIncId);
		if (weaponDataByIncId == null)
		{
			return false;
		}
		int resonanceLevel = weaponDataByIncId.GetResonanceLevel();
		WeaponConf value = weaponDataByIncId.GetWeaponConfig().Value;
		int resonLevelLimit = value.ResonLevelLimit;
		if (resonanceLevel >= resonLevelLimit)
		{
			return false;
		}
		Nullable resonanceConfig = weaponDataByIncId.GetResonanceConfig();
		if (!resonanceConfig.HasValue)
		{
			return false;
		}
		WeaponReson value2 = resonanceConfig.Value;
		if (value2.MaterialPlaceType != 1)
		{
			return false;
		}
		value2 = resonanceConfig.Value;
		if (value2.AlternativeConsume().Length == 0)
		{
			return false;
		}
		InventoryModel instance = InventoryModel.Instance;
		value2 = resonanceConfig.Value;
		if (instance.GetCommonItemCount(value2.AlternativeConsume()[0]) <= 0)
		{
			return false;
		}
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(2);
		value2 = resonanceConfig.Value;
		return itemCountByConfigId >= value2.GoldConsume;
	}

	public bool RedDotWeaponResonanceConditionByRole(int roleId)
	{
		int? num = GetWeaponInstanceByRoleId(roleId)?.GetIncId();
		if (!num.HasValue || num == 0)
		{
			return false;
		}
		return RedDotWeaponResonanceCondition(num.Value);
	}

	public List<ISelectedData> GetExpItemInInventory()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		List<ISelectedData> list = new List<ISelectedData>();
		foreach (ItemInfo weaponExpItemConfig in GetWeaponExpItemConfigList())
		{
			ItemInfo current = weaponExpItemConfig;
			SelectedData item = new SelectedData
			{
				IncId = 0,
				ItemId = current.Id,
				Count = InventoryModel.Instance.GetCommonItemCount(current.Id),
				SelectedCount = 0
			};
			list.Add(item);
		}
		return list;
	}

	public List<ItemInfo> GetWeaponExpItemConfigList()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		List<ItemInfo> list = new List<ItemInfo>();
		List<WeaponExpItem> weaponExpItemList = WeaponConfig.Instance.GetWeaponExpItemList();
		if (weaponExpItemList != null)
		{
			foreach (WeaponExpItem item in weaponExpItemList)
			{
				WeaponExpItem current = item;
				Nullable config = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(current.Id);
				if (config.HasValue)
				{
					list.Add(config.Value);
				}
			}
		}
		return list;
	}

	public static WeaponModel GetOrCreateInstance()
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
		_Instance = new WeaponModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeaponModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
