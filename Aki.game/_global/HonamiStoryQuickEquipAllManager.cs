using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.HonamiStory;
using Cysharp.Threading.Tasks;

public class HonamiStoryQuickEquipAllManager
{
	public int CurPowerLevel;

	public int CurRealPowerLevel;

	private int OldPowerLevel;

	protected bool IsDirty = true;

	private readonly HashSet<HonamiStoryItemDataBase> OccupySet = new HashSet<HonamiStoryItemDataBase>();

	private readonly Dictionary<int, HonamiStoryQuickRoleData> RoleDataMap = new Dictionary<int, HonamiStoryQuickRoleData>();

	private readonly HonamiSortOrderListClass SortOrderClass = new HonamiSortOrderListClass();

	public bool Refresh(bool force)
	{
		if (!IsDirty && !force)
		{
			return false;
		}
		IsDirty = false;
		OldPowerLevel = CurPowerLevel;
		CurPowerLevel = 0;
		CurRealPowerLevel = 0;
		OccupySet.Clear();
		List<HonamiStoryRoleEquipData> roleEquipDataList = HonamiStoryModel.Instance.GetPlayerBackpackData().GetRoleEquipDataList();
		RoleDataMap.Clear();
		for (int i = 0; i < roleEquipDataList.Count; i++)
		{
			HonamiStoryRoleEquipData roleData = roleEquipDataList[i];
			HonamiStoryQuickRoleData honamiStoryQuickRoleData = new HonamiStoryQuickRoleData();
			honamiStoryQuickRoleData.Init(roleData);
			RoleDataMap[i] = honamiStoryQuickRoleData;
		}
		Dictionary<int, List<HonamiStoryItemDataBase>> allItem = GetAllItem(roleEquipDataList);
		int num = 0;
		List<int> list = new List<int>();
		List<List<int>> sortOrderList = SortOrderClass.GetSortOrderList(roleEquipDataList.Count);
		Dictionary<int, List<HonamiStoryItemDataBase>> dictionary = new Dictionary<int, List<HonamiStoryItemDataBase>>();
		for (int j = 0; j < RoleDataMap.Count; j++)
		{
			HonamiStoryQuickRoleData honamiStoryQuickRoleData2 = RoleDataMap[j];
			if (honamiStoryQuickRoleData2.RoleId == 0)
			{
				dictionary[j] = new List<HonamiStoryItemDataBase>();
				continue;
			}
			List<HonamiStoryItemDataBase> rolePluginList = GetRolePluginList(honamiStoryQuickRoleData2.RoleId, allItem);
			dictionary[j] = rolePluginList;
		}
		foreach (List<int> item in sortOrderList)
		{
			HashSet<HonamiStoryItemDataBase> hashSet = new HashSet<HonamiStoryItemDataBase>();
			foreach (KeyValuePair<int, List<HonamiStoryItemDataBase>> item2 in dictionary)
			{
				foreach (HonamiStoryItemDataBase item3 in item2.Value)
				{
					hashSet.Add(item3);
				}
			}
			List<List<int>> list2 = new List<List<int>>();
			foreach (int item4 in item)
			{
				foreach (HonamiStoryItemDataBase item5 in dictionary[item4])
				{
					hashSet.Remove(item5);
				}
				int maxPower = RoleDataMap[item4].GetMaxPower(allItem, hashSet);
				list2.Add(new List<int> { item4, maxPower });
				foreach (HonamiStoryItemDataBase item6 in RoleDataMap[item4].BestResult)
				{
					hashSet.Add(item6);
				}
			}
			int num2 = 0;
			foreach (List<int> item7 in list2)
			{
				num2 += item7[1];
			}
			if (num2 > num)
			{
				num = num2;
				list = new List<int>(item);
			}
		}
		if (num > 0)
		{
			foreach (KeyValuePair<int, List<HonamiStoryItemDataBase>> item8 in dictionary)
			{
				foreach (HonamiStoryItemDataBase item9 in item8.Value)
				{
					OccupySet.Add(item9);
				}
			}
			foreach (int item10 in list)
			{
				foreach (HonamiStoryItemDataBase item11 in dictionary[item10])
				{
					OccupySet.Remove(item11);
				}
				RoleDataMap[item10].GetMaxPower(allItem, OccupySet);
				foreach (HonamiStoryItemDataBase item12 in RoleDataMap[item10].BestResult)
				{
					OccupySet.Add(item12);
				}
			}
		}
		foreach (KeyValuePair<int, HonamiStoryQuickRoleData> item13 in RoleDataMap)
		{
			CurPowerLevel += item13.Value.BestPower;
			CurRealPowerLevel += item13.Value.RealBestPower;
		}
		int powerLevel = HonamiStoryModel.Instance.GetPlayerData().PowerLevel;
		if (CurPowerLevel > OldPowerLevel)
		{
			return CurPowerLevel > powerLevel;
		}
		return false;
	}

	public int GetCurPowerLevel()
	{
		return CurPowerLevel;
	}

	public int GetRealPowerLevel()
	{
		return CurRealPowerLevel;
	}

	public void ApplyQuickAll()
	{
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		List<HonamiStoryRoleEquipData> roleEquipDataList = HonamiStoryModel.Instance.GetPlayerBackpackData().GetRoleEquipDataList();
		bool flag = HonamiStoryUtil.CheckInHonamiStoryDungeon();
		int num = ((!flag) ? 1 : 2);
		HashSet<HonamiStoryItemDataBase> hashSet = new HashSet<HonamiStoryItemDataBase>();
		foreach (HonamiStoryRoleEquipData item in roleEquipDataList)
		{
			foreach (HonamiStoryRoleEquipSlotData slot in item.GetSlotList())
			{
				HonamiStoryEquipItemData itemData = slot.GetItemData();
				if (itemData != null)
				{
					hashSet.Add(itemData);
				}
			}
		}
		List<HonamiStoryBagUpdateContext> list = new List<HonamiStoryBagUpdateContext>();
		HonamiStoryBagUpdateContext val = HonamiStoryBagUpdateContext.Create();
		val.BackPackConfigId = 4;
		HonamiStoryBagUpdateContext val2 = HonamiStoryBagUpdateContext.Create();
		val2.BackPackConfigId = num;
		HonamiStoryBagUpdateContext val3 = HonamiStoryBagUpdateContext.Create();
		val3.BackPackConfigId = 3;
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<int, HonamiStoryQuickRoleData> item2 in RoleDataMap)
		{
			List<int> collection = item2.Value.ApplyQuickEquip(hashSet, val, val2, val3);
			list2.AddRange(collection);
		}
		list2.Sort((int a, int b) => a.CompareTo(b));
		HashSet<int> hashSet2 = new HashSet<int>();
		if (hashSet.Count > 0)
		{
			if (!flag && hashSet.Count > list2.Count)
			{
				Log.Instance.Error((ELogModule)284, (ELogAuthor)78, "QuickAll Apply Error", default(ReadOnlySpan<(string, object)>));
			}
			HonamiStoryBackpackData backPackData = HonamiStoryModel.Instance.GetBackPackData(num);
			foreach (HonamiStoryItemDataBase item3 in hashSet)
			{
				int num2 = -1;
				if (list2.Count > 0)
				{
					num2 = list2[0];
					list2.RemoveAt(0);
				}
				if (num2 != -1 && num2 < backPackData.GetCapacity())
				{
					HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(item3);
					val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo);
					HonamiStoryBagUpdateInfo honamiStoryItemAddInfo = HonamiStoryUtil.GetHonamiStoryItemAddInfo(item3, num2);
					val2.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo);
					hashSet2.Add(num2);
					continue;
				}
				IHonamiStoryAvailablePosInfo honamiStoryAvailablePosInfo = HonamiStoryUtil.FindFirstAvailablePosition(backPackData.GetEmptyGridSet(), item3, backPackData.GetWidthCount(), hashSet2);
				if (honamiStoryAvailablePosInfo.Position == -1 || honamiStoryAvailablePosInfo.Position >= backPackData.GetCapacity())
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_NoSpaceForQuickAll");
					return;
				}
				HonamiStoryBagUpdateInfo honamiStoryItemRemoveInfo2 = HonamiStoryUtil.GetHonamiStoryItemRemoveInfo(item3);
				val.HonamiStoryBagUpdateInfo.Add(honamiStoryItemRemoveInfo2);
				HonamiStoryBagUpdateInfo honamiStoryItemAddInfo2 = HonamiStoryUtil.GetHonamiStoryItemAddInfo(item3, honamiStoryAvailablePosInfo.Position);
				val2.HonamiStoryBagUpdateInfo.Add(honamiStoryItemAddInfo2);
				hashSet2.Add(honamiStoryAvailablePosInfo.Position);
			}
		}
		if (val.HonamiStoryBagUpdateInfo.Count > 0)
		{
			list.Add(val);
		}
		if (val2.HonamiStoryBagUpdateInfo.Count > 0)
		{
			list.Add(val2);
		}
		if (val3.HonamiStoryBagUpdateInfo.Count > 0)
		{
			list.Add(val3);
		}
		if (list.Count > 0)
		{
			UniTaskExtensions.Forget<bool>(HonamiStoryController.Instance.SendHonamiStoryBagOperateRequest(list));
		}
	}

	private Dictionary<int, List<HonamiStoryItemDataBase>> GetAllItem(List<HonamiStoryRoleEquipData> roleDataList)
	{
		Dictionary<int, List<HonamiStoryItemDataBase>> dictionary = new Dictionary<int, List<HonamiStoryItemDataBase>>();
		foreach (HonamiStoryRoleEquipData roleData in roleDataList)
		{
			foreach (HonamiStoryEquipItemData plugin in roleData.GetPluginList())
			{
				if (plugin != null)
				{
					int subType = plugin.GetSubType();
					if (!dictionary.ContainsKey(subType))
					{
						dictionary[subType] = new List<HonamiStoryItemDataBase>();
					}
					dictionary[subType].Add(plugin);
				}
			}
		}
		bool flag = HonamiStoryUtil.CheckInHonamiStoryDungeon();
		int backpackId = ((!flag) ? 1 : 2);
		HonamiStoryBackpackData backPackData = HonamiStoryModel.Instance.GetBackPackData(backpackId);
		if (backPackData == null)
		{
			return dictionary;
		}
		foreach (HonamiStoryItemDataBase itemData in backPackData.GetItemDataList())
		{
			if (itemData.GetItemType() == EHonamiStoryItemType.Plugin)
			{
				int subType2 = itemData.GetSubType();
				if (!dictionary.ContainsKey(subType2))
				{
					dictionary[subType2] = new List<HonamiStoryItemDataBase>();
				}
				dictionary[subType2].Add(itemData);
			}
		}
		if (flag)
		{
			foreach (HonamiStoryItemDataBase itemData2 in HonamiStoryModel.Instance.GetBackPackData(3).GetItemDataList())
			{
				if (itemData2.GetItemType() == EHonamiStoryItemType.Plugin)
				{
					int subType3 = itemData2.GetSubType();
					if (!dictionary.ContainsKey(subType3))
					{
						dictionary[subType3] = new List<HonamiStoryItemDataBase>();
					}
					dictionary[subType3].Add(itemData2);
				}
			}
		}
		return dictionary;
	}

	public void SetDirty()
	{
		OccupySet.Clear();
		RoleDataMap.Clear();
		IsDirty = true;
	}

	public bool GetDirty()
	{
		return IsDirty;
	}

	private List<HonamiStoryItemDataBase> GetRolePluginList(int roleId, Dictionary<int, List<HonamiStoryItemDataBase>> itemMap)
	{
		List<HonamiStoryItemDataBase> list = new List<HonamiStoryItemDataBase>();
		if (roleId <= 0)
		{
			return list;
		}
		Dictionary<int, (int, HonamiStoryItemDataBase)> dictionary = new Dictionary<int, (int, HonamiStoryItemDataBase)>();
		foreach (KeyValuePair<int, List<HonamiStoryItemDataBase>> item2 in itemMap)
		{
			foreach (HonamiStoryItemDataBase item3 in item2.Value)
			{
				HonamiStoryEquipItemData honamiStoryEquipItemData = item3 as HonamiStoryEquipItemData;
				if (!HonamiStoryUtil.CheckRolePowerValid(roleId, honamiStoryEquipItemData.GetRoleId()))
				{
					continue;
				}
				int groupId = honamiStoryEquipItemData.GetGroupId();
				int num = honamiStoryEquipItemData.GetBaseEnhance() + honamiStoryEquipItemData.GetRoleEnhance();
				if (dictionary.ContainsKey(groupId))
				{
					int item = dictionary[groupId].Item1;
					if (num > item)
					{
						dictionary[groupId] = (num, item3);
					}
				}
				else
				{
					dictionary[groupId] = (num, item3);
				}
			}
		}
		foreach (KeyValuePair<int, (int, HonamiStoryItemDataBase)> item4 in dictionary)
		{
			list.Add(item4.Value.Item2);
		}
		return list;
	}
}
