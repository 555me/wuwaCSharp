using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;

public class ItemSort : CommonSort<EItemSortWayType>
{
	private int SortConfigIdAscending(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemViewData obj = a as ItemViewData;
		ItemViewData itemViewData = b as ItemViewData;
		int configId = obj.GetConfigId();
		int configId2 = itemViewData.GetConfigId();
		return configId - configId2;
	}

	private int SortConfigId(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemViewData itemViewData = a as ItemViewData;
		ItemViewData obj = b as ItemViewData;
		int configId = itemViewData.GetConfigId();
		return (obj.GetConfigId() - configId) * ((!isAscending) ? 1 : (-1));
	}

	private int SortLevel(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemViewData itemViewData = a as ItemViewData;
		ItemViewData obj = b as ItemViewData;
		int attributeLevel = itemViewData.GetAttributeLevel();
		return (obj.GetAttributeLevel() - attributeLevel) * ((!isAscending) ? 1 : (-1));
	}

	private int SortQuality(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemViewData itemViewData = a as ItemViewData;
		ItemViewData obj = b as ItemViewData;
		int quality = itemViewData.GetQuality();
		return (obj.GetQuality() - quality) * ((!isAscending) ? 1 : (-1));
	}

	private int SortCount(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemViewData itemViewData = a as ItemViewData;
		ItemViewData obj = b as ItemViewData;
		int count = itemViewData.GetCount();
		int count2 = obj.GetCount();
		return (count - count2) * ((!isAscending) ? 1 : (-1));
	}

	private int SortSortIndex(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemViewData itemViewData = a as ItemViewData;
		ItemViewData obj = b as ItemViewData;
		int sortIndex = itemViewData.GetSortIndex();
		int sortIndex2 = obj.GetSortIndex();
		return (sortIndex - sortIndex2) * ((!isAscending) ? 1 : (-1));
	}

	private int SortUniqueId(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemViewData itemViewData = a as ItemViewData;
		ItemViewData obj = b as ItemViewData;
		int uniqueId = itemViewData.GetUniqueId();
		int uniqueId2 = obj.GetUniqueId();
		return (uniqueId - uniqueId2) * ((!isAscending) ? 1 : (-1));
	}

	private int SortTimeLimit(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemViewData itemViewData = a as ItemViewData;
		ItemViewData obj = b as ItemViewData;
		ItemDataBase itemDataBase = itemViewData.GetItemDataBase();
		ItemDataBase itemDataBase2 = obj.GetItemDataBase();
		int num = 0;
		int num2 = 0;
		if (itemDataBase is CommonItemData commonItemData)
		{
			num = (commonItemData.IsLimitTimeItem() ? 1 : 0);
		}
		if (itemDataBase2 is CommonItemData commonItemData2)
		{
			num2 = (commonItemData2.IsLimitTimeItem() ? 1 : 0);
		}
		return num2 - num;
	}

	private int GetItemShowTypeSortValue(ItemViewData itemData)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemData.GetConfigId());
		if (itemConfigData?.ShowTypes == null || itemConfigData.ShowTypes.Length == 0)
		{
			return 0;
		}
		int showItemType = itemConfigData.ShowTypes[0];
		Nullable itemShowTypeConfig = InventoryConfig.Instance.GetItemShowTypeConfig(showItemType);
		if (!itemShowTypeConfig.HasValue)
		{
			return 0;
		}
		ItemShowType value = itemShowTypeConfig.Value;
		return value.ItemSort;
	}

	private int SortItemShowType(object a, object b, bool isAscending, object[]? param = null)
	{
		ItemViewData itemData = a as ItemViewData;
		ItemViewData itemData2 = b as ItemViewData;
		int itemShowTypeSortValue = GetItemShowTypeSortValue(itemData);
		return GetItemShowTypeSortValue(itemData2) - itemShowTypeSortValue;
	}

	protected override void OnInitSortMap()
	{
		SortMap.Add(EItemSortWayType.ConfigId, SortConfigId);
		SortMap.Add(EItemSortWayType.Count, SortCount);
		SortMap.Add(EItemSortWayType.Level, SortLevel);
		SortMap.Add(EItemSortWayType.Quality, SortQuality);
		SortMap.Add(EItemSortWayType.SortIndex, SortSortIndex);
		SortMap.Add(EItemSortWayType.UniqueId, SortUniqueId);
		SortMap.Add(EItemSortWayType.ConfigIdAscending, SortConfigIdAscending);
		SortMap.Add(EItemSortWayType.IsTimeLimit, SortTimeLimit);
		SortMap.Add(EItemSortWayType.ItemShowTypeSort, SortItemShowType);
	}
}
