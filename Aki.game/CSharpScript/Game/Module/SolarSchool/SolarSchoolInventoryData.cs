using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolInventoryData : SolarSchoolRecordBase
{
	private readonly Dictionary<int, SolarSchoolItemData> itemMap = new Dictionary<int, SolarSchoolItemData>();

	private readonly HashSet<int> acquiredItemIds = new HashSet<int>();

	public IReadOnlyDictionary<int, SolarSchoolItemData> Items => itemMap;

	public SolarSchoolItemData? GetItemData(int itemId)
	{
		return itemMap.GetValueOrDefault(itemId);
	}

	public int GetItemCount(int itemId)
	{
		return GetItemData(itemId)?.Count ?? 0;
	}

	public bool HasAcquiredItem(int itemId)
	{
		return acquiredItemIds.Contains(itemId);
	}

	public bool CanAddItem(int itemId, int value, int stackLimit)
	{
		if (value > 0)
		{
			return (long)GetItemCount(itemId) + (long)value <= stackLimit;
		}
		return false;
	}

	public void AddInheritedItem(int itemId, int count)
	{
		if (count > 0)
		{
			itemMap[itemId] = new SolarSchoolItemData(itemId, count);
			acquiredItemIds.Add(itemId);
		}
	}

	public int AddItem(int itemId, int value, int stackLimit, out bool firstAcquired)
	{
		firstAcquired = false;
		int itemCount = GetItemCount(itemId);
		int num = (int)Math.Clamp((long)itemCount + (long)value, 0L, stackLimit);
		if (num == itemCount)
		{
			return num;
		}
		SolarSchoolItemData value2;
		if (num == 0)
		{
			itemMap.Remove(itemId);
		}
		else if (itemMap.TryGetValue(itemId, out value2))
		{
			value2.SetCount(num);
		}
		else
		{
			itemMap.Add(itemId, new SolarSchoolItemData(itemId, num));
		}
		firstAcquired = num > itemCount && acquiredItemIds.Add(itemId);
		SolarSchoolController.Instance.EnqueueItemChange(itemId, num - itemCount);
		EventSystem.Instance.Emit(EEventName.SolarSchoolItemChanged, itemId);
		return num;
	}

	public override void Serialize(SolarSchoolSaveGamePb gameData)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolInventoryDataPb val = SolarSchoolInventoryDataPb.Create();
		foreach (KeyValuePair<int, SolarSchoolItemData> item in itemMap)
		{
			SolarSchoolIdCountPb val2 = SolarSchoolIdCountPb.Create();
			val2.Id = item.Key;
			val2.Count = item.Value.Count;
			val.Items.Add(val2);
		}
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		foreach (SolarSchoolItem item2 in SolarSchoolConfig.Instance.GetItemListByActivityId(activityId))
		{
			SolarSchoolItem current2 = item2;
			if (acquiredItemIds.Contains(current2.Id))
			{
				SolarSchoolUtils.SetSaveBit(val.GotItemBit, current2.BitFlag);
			}
		}
		gameData.Inventory = val;
	}

	public override void Deserialize(SolarSchoolSaveGamePb gameData)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		itemMap.Clear();
		acquiredItemIds.Clear();
		if (gameData.Inventory == null)
		{
			return;
		}
		foreach (SolarSchoolIdCountPb item in gameData.Inventory.Items)
		{
			if (item.Count > 0)
			{
				itemMap[item.Id] = new SolarSchoolItemData(item.Id, item.Count);
			}
		}
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		foreach (SolarSchoolItem item2 in SolarSchoolConfig.Instance.GetItemListByActivityId(activityId))
		{
			SolarSchoolItem current2 = item2;
			if (SolarSchoolUtils.GetSaveBit(gameData.Inventory.GotItemBit, current2.BitFlag))
			{
				acquiredItemIds.Add(current2.Id);
			}
		}
	}
}
