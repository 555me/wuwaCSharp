using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.HonamiStory.Data;

public class HonamiStoryQuickRoleData
{
	public int RoleId;

	public HonamiStoryRoleEquipData RoleData;

	public List<int> SuitNeedList = new List<int>();

	public Dictionary<int, List<int>> SuitNeedMap = new Dictionary<int, List<int>>();

	public int SlotUnlockCount;

	private List<int> WeaponTags = new List<int>();

	private readonly Dictionary<int, List<HonamiStoryItemDataBase>> SortMap = new Dictionary<int, List<HonamiStoryItemDataBase>>();

	public List<HonamiStoryItemDataBase> BestResult = new List<HonamiStoryItemDataBase>();

	public int BestPower;

	public int RealBestPower;

	private readonly HonamiSortOrderListClass SortOrder = new HonamiSortOrderListClass();

	public void Init(HonamiStoryRoleEquipData roleData)
	{
		Clear();
		RoleData = roleData;
		RoleId = RoleData.GetParentRoleId();
		InitSuitList();
		SlotUnlockCount = RoleData.GetUnlockCounts();
		HonamiStoryWeaponData weaponData = HonamiStoryModel.Instance.GetWeaponData(RoleData.GetWeaponId());
		if (weaponData != null)
		{
			WeaponTags = new List<int>(weaponData.PluginTags);
		}
	}

	public void Clear()
	{
		SortMap.Clear();
		WeaponTags.Clear();
		SuitNeedList.Clear();
		SuitNeedMap.Clear();
	}

	private void InitSuitList()
	{
		if (RoleData.GetParentRoleId() <= 0)
		{
			return;
		}
		int weaponId = RoleData.GetWeaponId();
		if (weaponId <= 0)
		{
			return;
		}
		HonamiStoryWeaponData weaponData = HonamiStoryModel.Instance.GetWeaponData(weaponId);
		if (weaponData == null)
		{
			return;
		}
		SuitNeedList = new List<int>(weaponData.SuitId);
		foreach (int suitNeed in SuitNeedList)
		{
			HonamiStoryWeaponSuitData weaponSuitData = HonamiStoryModel.Instance.GetWeaponSuitData(suitNeed);
			int weaponPluginType = weaponSuitData.WeaponPluginType;
			if (!SuitNeedMap.ContainsKey(weaponPluginType))
			{
				SuitNeedMap[weaponPluginType] = new List<int>();
			}
			SuitNeedMap[weaponPluginType].Add(weaponSuitData.NeedNum);
		}
	}

	public int GetMaxPower(Dictionary<int, List<HonamiStoryItemDataBase>> itemMap, HashSet<HonamiStoryItemDataBase>? occupySet)
	{
		BestResult.Clear();
		BestPower = 0;
		List<IHonamiStoryQuickSubType> list = new List<IHonamiStoryQuickSubType>();
		for (int i = 0; i < 3; i++)
		{
			list.Add(new HonamiStoryQuickSubType
			{
				SubType = i + 1,
				ItemList = new List<HonamiStoryEquipItemData>()
			});
		}
		foreach (KeyValuePair<int, List<HonamiStoryItemDataBase>> item in itemMap)
		{
			int key = item.Key;
			if (!SortMap.ContainsKey(key))
			{
				List<HonamiStoryItemDataBase> list2 = new List<HonamiStoryItemDataBase>(item.Value);
				Dictionary<HonamiStoryItemDataBase, int> itemSortIndexMap = new Dictionary<HonamiStoryItemDataBase, int>();
				for (int j = 0; j < list2.Count; j++)
				{
					itemSortIndexMap[list2[j]] = j;
				}
				list2.Sort((HonamiStoryItemDataBase a, HonamiStoryItemDataBase b) => ItemSort(a, b, itemSortIndexMap));
				SortMap[key] = list2;
			}
			HonamiStoryQuickSubType honamiStoryQuickSubType = new HonamiStoryQuickSubType
			{
				SubType = key,
				ItemList = new List<HonamiStoryEquipItemData>()
			};
			List<HonamiStoryItemDataBase> itemList = SortMap[key];
			honamiStoryQuickSubType.ItemList = GetBestList(itemList, SlotUnlockCount * 2, occupySet ?? new HashSet<HonamiStoryItemDataBase>());
			list[key - 1] = honamiStoryQuickSubType;
		}
		BestPower = GetBest(list);
		List<HonamiStoryEquipItemData> list3 = new List<HonamiStoryEquipItemData>();
		foreach (HonamiStoryItemDataBase item2 in BestResult)
		{
			list3.Add(item2 as HonamiStoryEquipItemData);
		}
		RealBestPower = RoleData.GetPowerLevelByItemList(list3, isForShow: true);
		return BestPower;
	}

	protected int GetPower(HonamiStoryItemDataBase item, bool needPlus = true)
	{
		HonamiStoryEquipItemData honamiStoryEquipItemData = item as HonamiStoryEquipItemData;
		int num = honamiStoryEquipItemData.GetBaseEnhance();
		if (!needPlus)
		{
			return num;
		}
		if (WeaponTags.Contains(honamiStoryEquipItemData.GetWeaponTag()))
		{
			num += honamiStoryEquipItemData.GetWeaponEnhance();
		}
		if (HonamiStoryUtil.CheckRolePowerValid(RoleId, honamiStoryEquipItemData.GetRoleId()))
		{
			num += honamiStoryEquipItemData.GetRoleEnhance() + 100;
		}
		return num;
	}

	private int ItemSort(HonamiStoryItemDataBase a, HonamiStoryItemDataBase b, Dictionary<HonamiStoryItemDataBase, int> itemSortIndexMap)
	{
		int power = GetPower(b);
		int power2 = GetPower(a);
		if (power == power2)
		{
			HonamiStoryEquipItemData honamiStoryEquipItemData = a as HonamiStoryEquipItemData;
			bool flag = HonamiStoryUtil.CheckRolePowerValid(RoleId, honamiStoryEquipItemData.GetRoleId());
			HonamiStoryEquipItemData honamiStoryEquipItemData2 = b as HonamiStoryEquipItemData;
			bool flag2 = HonamiStoryUtil.CheckRolePowerValid(RoleId, honamiStoryEquipItemData2.GetRoleId());
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			itemSortIndexMap.TryGetValue(a, out var value);
			itemSortIndexMap.TryGetValue(b, out var value2);
			if (value == value2)
			{
				return 0;
			}
			if (value >= value2)
			{
				return 1;
			}
			return -1;
		}
		return power - power2;
	}

	private int ItemSortNoPlus(HonamiStoryItemDataBase a, HonamiStoryItemDataBase b)
	{
		int power = GetPower(b, needPlus: false);
		int power2 = GetPower(a, needPlus: false);
		return power - power2;
	}

	private int GetBest(List<IHonamiStoryQuickSubType> powerList)
	{
		int num = 0;
		foreach (List<int> sortOrder in SortOrder.GetSortOrderList(3))
		{
			int index = sortOrder[0];
			int index2 = sortOrder[1];
			int index3 = sortOrder[2];
			for (int i = 0; i <= SlotUnlockCount; i++)
			{
				HashSet<int> groupList = new HashSet<int>();
				(HashSet<int>, List<HonamiStoryEquipItemData>) lastList = GetLastList(powerList[index].ItemList, groupList, i);
				groupList = lastList.Item1;
				List<HonamiStoryEquipItemData> item = lastList.Item2;
				for (int j = 0; j <= SlotUnlockCount - i; j++)
				{
					HashSet<int> groupList2 = new HashSet<int>(groupList);
					(HashSet<int>, List<HonamiStoryEquipItemData>) lastList2 = GetLastList(powerList[index2].ItemList, groupList2, j);
					groupList2 = lastList2.Item1;
					List<HonamiStoryEquipItemData> item2 = lastList2.Item2;
					(HashSet<int>, List<HonamiStoryEquipItemData>) lastList3 = GetLastList(powerList[index3].ItemList, groupList2, SlotUnlockCount - i - j);
					groupList2 = lastList3.Item1;
					List<HonamiStoryEquipItemData> item3 = lastList3.Item2;
					List<HonamiStoryEquipItemData> list = new List<HonamiStoryEquipItemData>();
					list.AddRange(item);
					list.AddRange(item2);
					list.AddRange(item3);
					int powerLevelByItemList = RoleData.GetPowerLevelByItemList(list, isForShow: false);
					if (powerLevelByItemList <= num)
					{
						continue;
					}
					BestResult.Clear();
					foreach (HonamiStoryEquipItemData item4 in list)
					{
						BestResult.Add(item4);
					}
					num = powerLevelByItemList;
				}
			}
		}
		return num;
	}

	private List<HonamiStoryEquipItemData> GetBestList(List<HonamiStoryItemDataBase> itemList, int length, HashSet<HonamiStoryItemDataBase> ignoreSet)
	{
		int num = 0;
		HashSet<int> hashSet = new HashSet<int>();
		List<HonamiStoryEquipItemData> list = new List<HonamiStoryEquipItemData>();
		List<HonamiStoryEquipItemData> list2 = new List<HonamiStoryEquipItemData>();
		while (num < itemList.Count && list.Count < length)
		{
			HonamiStoryEquipItemData honamiStoryEquipItemData = itemList[num] as HonamiStoryEquipItemData;
			if (ignoreSet.Contains(honamiStoryEquipItemData))
			{
				num++;
				continue;
			}
			int groupId = honamiStoryEquipItemData.GetGroupId();
			if (groupId != 0 && !hashSet.Contains(groupId))
			{
				list.Add(honamiStoryEquipItemData);
				hashSet.Add(groupId);
			}
			else
			{
				list2.Add(honamiStoryEquipItemData);
			}
			num++;
		}
		list2.Sort(ItemSortNoPlus);
		return CompareList(list, list2, length);
	}

	private List<HonamiStoryEquipItemData> CompareList(List<HonamiStoryEquipItemData> goodItemList, List<HonamiStoryEquipItemData> badItemList, int length)
	{
		List<HonamiStoryEquipItemData> list = new List<HonamiStoryEquipItemData>();
		int num = 0;
		int num2 = 0;
		while ((num < goodItemList.Count || num2 < badItemList.Count) && list.Count < length)
		{
			if (num < goodItemList.Count && num2 < badItemList.Count)
			{
				bool flag = GetPower(goodItemList[num]) >= GetPower(badItemList[num2], needPlus: false);
				list.Add(flag ? goodItemList[num] : badItemList[num2]);
				num += (flag ? 1 : 0);
				num2 += ((!flag) ? 1 : 0);
			}
			else if (num >= goodItemList.Count)
			{
				list.Add(badItemList[num2]);
				num2++;
			}
			else if (num2 >= badItemList.Count)
			{
				list.Add(goodItemList[num]);
				num++;
			}
		}
		return list;
	}

	private (HashSet<int>, List<HonamiStoryEquipItemData>) GetLastList(List<HonamiStoryEquipItemData> itemList, HashSet<int> groupList, int length)
	{
		HashSet<int> hashSet = new HashSet<int>(groupList);
		List<HonamiStoryEquipItemData> list = new List<HonamiStoryEquipItemData>();
		List<HonamiStoryEquipItemData> list2 = new List<HonamiStoryEquipItemData>();
		foreach (HonamiStoryEquipItemData item in itemList)
		{
			if (item.GetRoleId() == RoleId && RoleId != 0)
			{
				if (hashSet.Contains(item.GetGroupId()))
				{
					list2.Add(item);
					continue;
				}
				hashSet.Add(item.GetGroupId());
				list.Add(item);
			}
			else
			{
				list.Add(item);
			}
		}
		List<HonamiStoryEquipItemData> list3 = CompareList(list, list2, length);
		foreach (HonamiStoryEquipItemData item2 in list3)
		{
			if (item2.GetGroupId() != 0)
			{
				groupList.Add(item2.GetGroupId());
			}
		}
		return (groupList, list3);
	}

	public List<int> ApplyQuickEquip(HashSet<HonamiStoryItemDataBase> itemSet, HonamiStoryBagUpdateContext playerContext, HonamiStoryBagUpdateContext bagContext, HonamiStoryBagUpdateContext pickContext)
	{
		int honamiStoryPluginPosition = RoleData.GetHonamiStoryPluginPosition(0);
		List<int> list = new List<int>();
		HonamiStoryBackpackData honamiStoryBackpackData = (HonamiStoryUtil.CheckInHonamiStoryDungeon() ? HonamiStoryModel.Instance.GetBackPackData(2) : null);
		for (int i = 0; i < BestResult.Count; i++)
		{
			int num = honamiStoryPluginPosition + i;
			HonamiStoryItemDataBase honamiStoryItemDataBase = BestResult[i];
			if (itemSet.Contains(honamiStoryItemDataBase) && num == honamiStoryItemDataBase.GetPosition())
			{
				itemSet.Remove(honamiStoryItemDataBase);
				continue;
			}
			if (itemSet.Contains(honamiStoryItemDataBase))
			{
				itemSet.Remove(honamiStoryItemDataBase);
				HonamiStoryBagUpdateInfo honamiStoryItemSwapInfo = HonamiStoryUtil.GetHonamiStoryItemSwapInfo(honamiStoryItemDataBase, num);
				playerContext.HonamiStoryBagUpdateInfo.Add(honamiStoryItemSwapInfo);
				continue;
			}
			HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(honamiStoryItemDataBase);
			if (honamiStoryBackpackData != null)
			{
				if (honamiStoryBackpackData.GetItemDataByInstanceId(honamiStoryItemDataBase.GetIncId(), needLog: false) != null)
				{
					list.Add(honamiStoryItemDataBase.GetPosition());
					bagContext.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
				}
				else
				{
					pickContext.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
				}
			}
			else
			{
				list.Add(honamiStoryItemDataBase.GetPosition());
				bagContext.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
			}
			HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(honamiStoryItemDataBase, num);
			playerContext.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
		}
		return list;
	}
}
