using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.HonamiStory.Data;

public class HonamiStoryRoleEquipData
{
	private int RoleId;

	private int WeaponId = -1;

	private readonly List<HonamiStoryRoleEquipSlotData> SlotData = new List<HonamiStoryRoleEquipSlotData>();

	private readonly int RolePosition;

	private readonly Dictionary<int, HonamiStoryEquipItemData?> ItemDataMap = new Dictionary<int, HonamiStoryEquipItemData>();

	public HonamiStoryRoleEquipData(int rolePosition)
	{
		RolePosition = rolePosition;
	}

	public List<HonamiStoryEquipItemData> GetEquipItemDataList()
	{
		List<HonamiStoryEquipItemData> list = new List<HonamiStoryEquipItemData>();
		foreach (HonamiStoryRoleEquipSlotData slotDatum in SlotData)
		{
			HonamiStoryEquipItemData itemData = slotDatum.GetItemData();
			if (itemData != null)
			{
				list.Add(itemData);
			}
		}
		return list;
	}

	public int GetCurPowerLevel(bool isForShow = true)
	{
		List<HonamiStoryEquipItemData> equipItemDataList = GetEquipItemDataList();
		return GetPowerLevelByItemList(equipItemDataList, isForShow);
	}

	public int GetPowerLevelByItemList(List<HonamiStoryEquipItemData> itemList, bool isForShow)
	{
		if (RoleId <= 0)
		{
			return 0;
		}
		int num = 0;
		HonamiStoryWeaponData weaponData = HonamiStoryModel.Instance.GetWeaponData(WeaponId);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num2 = ((!isForShow) ? 100 : 0);
		foreach (HonamiStoryEquipItemData item in itemList)
		{
			num += item.GetBaseEnhance();
			int groupId = item.GetGroupId();
			if (HonamiStoryUtil.CheckRolePowerValid(item.GetRoleId(), GetParentRoleId()))
			{
				if (groupId == 0)
				{
					num += item.GetRoleEnhance() + num2;
				}
				else
				{
					if (!dictionary.TryGetValue(groupId, out var value))
					{
						value = 0;
					}
					dictionary[groupId] = Math.Max(value, item.GetRoleEnhance() + num2);
				}
			}
			if (weaponData == null || !weaponData.PluginTags.Contains(item.GetWeaponTag()))
			{
				continue;
			}
			if (groupId == 0)
			{
				num += item.GetWeaponEnhance();
				continue;
			}
			if (!dictionary.TryGetValue(groupId, out var value2))
			{
				value2 = 0;
			}
			dictionary[groupId] = Math.Max(value2, item.GetWeaponEnhance());
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			num += item2.Value;
		}
		if (weaponData == null)
		{
			return num;
		}
		int num3 = 0;
		foreach (int item3 in weaponData.SuitId)
		{
			if (IsSuitActivate(item3, itemList).IsActive)
			{
				HonamiStoryWeaponSuitData weaponSuitData = HonamiStoryModel.Instance.GetWeaponSuitData(item3);
				num += weaponSuitData.Enhance;
				num3++;
			}
		}
		foreach (KeyValuePair<int, int> item4 in weaponData.ExtraSuitAddEnhanceLevel)
		{
			if (item4.Key <= num3)
			{
				num += item4.Value;
			}
		}
		return num;
	}

	public int GetParentRoleId()
	{
		return HonamiStoryModel.Instance.GetParentRoleId(RoleId);
	}

	public bool CheckItemBuffIsActive(HonamiStoryEquipItemData itemData)
	{
		if (itemData.GetRoleId() != 0)
		{
			return CheckRoleItemBuffIsActive(itemData);
		}
		if (itemData.GetGroupId() == 0)
		{
			return true;
		}
		bool result = false;
		List<HonamiStoryEquipItemData> equipItemDataList = GetEquipItemDataList();
		Dictionary<int, HonamiStoryEquipItemData> dictionary = new Dictionary<int, HonamiStoryEquipItemData>();
		foreach (HonamiStoryEquipItemData item in equipItemDataList)
		{
			int groupId = item.GetGroupId();
			if (groupId == 0)
			{
				continue;
			}
			if (dictionary.TryGetValue(groupId, out var value))
			{
				int quality = value.GetQuality();
				int quality2 = item.GetQuality();
				if (quality >= quality2)
				{
					continue;
				}
			}
			dictionary[groupId] = item;
		}
		int groupId2 = itemData.GetGroupId();
		if (dictionary.TryGetValue(groupId2, out var value2) && value2.GetIncId() == itemData.GetIncId())
		{
			result = true;
		}
		return result;
	}

	public bool CheckRoleItemBuffIsActive(HonamiStoryEquipItemData itemData)
	{
		int groupId = itemData.GetGroupId();
		int roleId = itemData.GetRoleId();
		if (groupId == 0 && HonamiStoryUtil.CheckRolePowerValid(roleId, GetParentRoleId()))
		{
			return true;
		}
		bool result = false;
		List<HonamiStoryEquipItemData> equipItemDataList = GetEquipItemDataList();
		Dictionary<int, HonamiStoryEquipItemData> dictionary = new Dictionary<int, HonamiStoryEquipItemData>();
		foreach (HonamiStoryEquipItemData item in equipItemDataList)
		{
			int groupId2 = item.GetGroupId();
			if (groupId2 == 0 || !HonamiStoryUtil.CheckRolePowerValid(item.GetRoleId(), GetParentRoleId()))
			{
				continue;
			}
			if (dictionary.TryGetValue(groupId2, out var value))
			{
				int quality = value.GetQuality();
				int quality2 = item.GetQuality();
				if (quality >= quality2)
				{
					continue;
				}
			}
			dictionary[groupId2] = item;
		}
		int groupId3 = itemData.GetGroupId();
		if (dictionary.TryGetValue(groupId3, out var value2) && value2.GetIncId() == itemData.GetIncId())
		{
			result = true;
		}
		return result;
	}

	public void SetItemData(int position, HonamiStoryEquipItemData? itemData)
	{
		ItemDataMap[position] = itemData;
		int honamiStoryPluginIndex = GetHonamiStoryPluginIndex(position);
		SlotData[honamiStoryPluginIndex].SetItemData(itemData);
	}

	public HonamiStoryEquipItemData? GetItemDataByPosition(int position)
	{
		if (ItemDataMap.TryGetValue(position, out HonamiStoryEquipItemData value))
		{
			return value;
		}
		return null;
	}

	public void RemoveItemData(int position)
	{
		ItemDataMap.Remove(position);
		int honamiStoryPluginIndex = GetHonamiStoryPluginIndex(position);
		SlotData[honamiStoryPluginIndex].SetItemData(null);
	}

	public void SetEquipData(HonamiStoryRackInfo? info)
	{
		if (info == null)
		{
			return;
		}
		RoleId = info.RoleId;
		WeaponId = info.DressWeapon;
		List<HonamiStorySlotInfo> list = new List<HonamiStorySlotInfo>((IEnumerable<HonamiStorySlotInfo>)info.HonamiStorySlotInfos);
		list.Sort((HonamiStorySlotInfo a, HonamiStorySlotInfo b) => a.SlotId.CompareTo(b.SlotId));
		foreach (HonamiStorySlotInfo item in list)
		{
			int num = item.SlotId - 1;
			if (num >= SlotData.Count)
			{
				HonamiStoryRoleEquipSlotData honamiStoryRoleEquipSlotData = new HonamiStoryRoleEquipSlotData(item.SlotId);
				honamiStoryRoleEquipSlotData.SetIsUnlock(item.IsUnlock);
				SlotData.Add(honamiStoryRoleEquipSlotData);
			}
			else
			{
				SlotData[num].SetIsUnlock(item.IsUnlock);
			}
		}
	}

	public void SetRoleInfo(int roleId)
	{
		RoleId = roleId;
	}

	public void SetWeaponInfo(int weaponId)
	{
		WeaponId = weaponId;
	}

	public int GetRoleId()
	{
		return RoleId;
	}

	public int GetPosition()
	{
		return RolePosition;
	}

	public int GetHonamiStoryPluginPosition(int pluginIndex)
	{
		return (RolePosition + 1) * 100 + pluginIndex + 1;
	}

	public int GetHonamiStoryPluginIndex(int pluginPosition)
	{
		return pluginPosition - (RolePosition + 1) * 100 - 1;
	}

	public List<HonamiStoryEquipItemData?> GetPluginList()
	{
		List<HonamiStoryEquipItemData> list = new List<HonamiStoryEquipItemData>();
		foreach (HonamiStoryRoleEquipSlotData slotDatum in SlotData)
		{
			list.Add(slotDatum.GetItemData());
		}
		return list;
	}

	public int GetWeaponId()
	{
		return WeaponId;
	}

	public int GetUnlockCounts()
	{
		int num = 0;
		foreach (HonamiStoryRoleEquipSlotData slotDatum in SlotData)
		{
			num += (slotDatum.GetIsUnlock() ? 1 : 0);
		}
		return num;
	}

	public List<HonamiStoryRoleEquipSlotData> GetSlotList()
	{
		return SlotData;
	}

	public List<HonamiStoryEquipItemData> GetEquipRoleItemList()
	{
		List<HonamiStoryEquipItemData> list = new List<HonamiStoryEquipItemData>();
		foreach (KeyValuePair<int, HonamiStoryEquipItemData> item in ItemDataMap)
		{
			if (item.Value != null && item.Value.GetRoleId() != 0)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public HonamiStoryWeaponSuitActiveData IsSuitActivate(int suitId, List<HonamiStoryEquipItemData>? itemList = null)
	{
		HonamiStoryWeaponSuitData weaponSuitData = HonamiStoryModel.Instance.GetWeaponSuitData(suitId);
		if (weaponSuitData == null)
		{
			return new HonamiStoryWeaponSuitActiveData
			{
				IsActive = false,
				CurCount = 0,
				NeedCount = 0
			};
		}
		int weaponPluginType = weaponSuitData.WeaponPluginType;
		int needNum = weaponSuitData.NeedNum;
		int num = 0;
		if (itemList != null)
		{
			foreach (HonamiStoryEquipItemData item in itemList)
			{
				if (item.GetSubType() == weaponPluginType)
				{
					num++;
				}
			}
		}
		else
		{
			foreach (KeyValuePair<int, HonamiStoryEquipItemData> item2 in ItemDataMap)
			{
				HonamiStoryEquipItemData value = item2.Value;
				if (value != null && value.GetSubType() == weaponPluginType)
				{
					num++;
				}
			}
		}
		return new HonamiStoryWeaponSuitActiveData
		{
			IsActive = (num >= needNum),
			CurCount = num,
			NeedCount = needNum
		};
	}

	public int CheckEquipOnEmpty(HonamiStoryEquipItemData itemData)
	{
		List<HonamiStoryEquipItemData> list = new List<HonamiStoryEquipItemData>();
		int num = 0;
		foreach (HonamiStoryRoleEquipSlotData slotDatum in SlotData)
		{
			HonamiStoryEquipItemData itemData2 = slotDatum.GetItemData();
			if (itemData2 != null)
			{
				list.Add(itemData2);
			}
			if (slotDatum.GetIsUnlock())
			{
				num++;
				continue;
			}
			break;
		}
		if (list.Count >= num)
		{
			return 0;
		}
		list.Add(itemData);
		return GetPowerLevelByItemList(list, isForShow: false) - GetCurPowerLevel(isForShow: false);
	}

	public int GetNextEmptySlot()
	{
		foreach (HonamiStoryRoleEquipSlotData slotDatum in SlotData)
		{
			if (slotDatum.GetIsUnlock() && slotDatum.GetItemData() == null)
			{
				return GetHonamiStoryPluginPosition(slotDatum.GetSlotId() - 1);
			}
		}
		return -1;
	}

	public (int, int, HonamiStoryEquipItemData?) CheckEquipInstead(HonamiStoryEquipItemData itemData)
	{
		int num = -1;
		int num2 = GetCurPowerLevel();
		HonamiStoryEquipItemData item = null;
		List<HonamiStoryEquipItemData> list = new List<HonamiStoryEquipItemData>();
		foreach (HonamiStoryRoleEquipSlotData slotDatum in SlotData)
		{
			HonamiStoryEquipItemData itemData2 = slotDatum.GetItemData();
			if (itemData2 != null)
			{
				list.Add(itemData2);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			List<HonamiStoryEquipItemData> list2 = new List<HonamiStoryEquipItemData>();
			for (int j = 0; j < list.Count; j++)
			{
				if (i == j)
				{
					list2.Add(itemData);
				}
				else
				{
					list2.Add(list[j]);
				}
			}
			int powerLevelByItemList = GetPowerLevelByItemList(list2, isForShow: false);
			if (powerLevelByItemList > num2)
			{
				num = i;
				num2 = powerLevelByItemList;
				item = list[i];
			}
		}
		int item2 = ((num != -1) ? GetHonamiStoryPluginPosition(num) : (-1));
		int item3 = Math.Max(0, num2 - GetCurPowerLevel(isForShow: false));
		return (item2, item3, item);
	}
}
