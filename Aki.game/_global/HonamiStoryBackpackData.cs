using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryBackpackData : IHonamiStoryBackpackData
{
	protected int Width;

	protected int Capacity;

	private int OverflowCapacity;

	protected EHonamiStoryBackpackType SelfBackpackType;

	protected int SelfBackpackId = -1;

	protected List<HonamiStoryItemDataBase> ItemList = new List<HonamiStoryItemDataBase>();

	private readonly Dictionary<int, HonamiStoryItemDataBase> ItemMap = new Dictionary<int, HonamiStoryItemDataBase>();

	protected Dictionary<int, HonamiStoryItemDataBase> ItemPosMap = new Dictionary<int, HonamiStoryItemDataBase>();

	protected HashSet<int> EmptyGridSet = new HashSet<int>();

	public int BackpackId => SelfBackpackId;

	public EHonamiStoryBackpackType BackpackType => SelfBackpackType;

	public void Init(HonamiStoryBagInfo bagInfo)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Width = bagInfo.Width;
		Capacity = bagInfo.BagSize;
		ClearBackpack();
		SelfBackpackId = bagInfo.BagConfigId;
		HonamiStoryBackPack value = HonamiStoryConfig.Instance.GetHonamiStoryBackPack(bagInfo.BagConfigId).Value;
		SelfBackpackType = (EHonamiStoryBackpackType)value.Type;
		InitData((IEnumerable<HonamiStoryBagItemInfo>)bagInfo.HonamiStoryBagItemInfos);
	}

	private void InitData(IEnumerable<HonamiStoryBagItemInfo> itemInfo)
	{
		foreach (HonamiStoryBagItemInfo item in itemInfo)
		{
			UpdateItemData(item);
		}
		RefreshOverflowCapacity();
	}

	public void Update(IEnumerable<HonamiStoryBagItemInfo> updateInfo)
	{
		foreach (HonamiStoryBagItemInfo item in updateInfo)
		{
			UpdateItemData(item)?.SetNewInBackpack(value: true);
		}
		RefreshOverflowCapacity();
	}

	private HonamiStoryItemDataBase? UpdateItemData(HonamiStoryBagItemInfo itemInfo)
	{
		HonamiStoryItemDataBase honamiStoryItemDataBase = null;
		if (ItemMap.TryGetValue(itemInfo.HonamiStoryItemInfo.IncrId, out HonamiStoryItemDataBase value))
		{
			honamiStoryItemDataBase = value;
			foreach (int gridFillPosition in honamiStoryItemDataBase.GetGridFillPositionList())
			{
				ItemPosMap.Remove(gridFillPosition);
				EmptyGridSet.Add(gridFillPosition);
			}
			honamiStoryItemDataBase.Init(itemInfo.HonamiStoryItemInfo);
			honamiStoryItemDataBase.UpdatePositionInfo(itemInfo.HonamiStoryPosInfo);
		}
		else
		{
			honamiStoryItemDataBase = HonamiStoryModel.Instance.CreateHonamiStoryItemData(itemInfo.HonamiStoryItemInfo, itemInfo.HonamiStoryPosInfo);
		}
		honamiStoryItemDataBase.SetBackpackWidth(Width);
		RefreshItemMapByAddItem(honamiStoryItemDataBase);
		return honamiStoryItemDataBase;
	}

	protected void RefreshItemMapByAddItem(HonamiStoryItemDataBase itemData)
	{
		foreach (int gridFillPosition in itemData.GetGridFillPositionList())
		{
			ItemPosMap[gridFillPosition] = itemData;
			EmptyGridSet.Remove(gridFillPosition);
		}
		ItemList.Add(itemData);
		ItemMap[itemData.GetIncId()] = itemData;
	}

	public void UpdateByContext(IEnumerable<HonamiStoryBagUpdateInfo> updateInfoList)
	{
		foreach (HonamiStoryBagUpdateInfo updateInfo in updateInfoList)
		{
			if (updateInfo.Type != 0)
			{
				RemoveItemData(updateInfo);
			}
		}
		foreach (HonamiStoryBagUpdateInfo updateInfo2 in updateInfoList)
		{
			if (updateInfo2.Type != 2)
			{
				AddItemData(updateInfo2);
			}
		}
	}

	public void AddItemData(HonamiStoryBagUpdateInfo updateInfo)
	{
		HonamiStoryItemDataBase itemData = HonamiStoryModel.Instance.GetItemData(updateInfo.ItemIncrId);
		itemData.UpdatePositionInfo(updateInfo.HonamiStoryPosInfo);
		itemData.SetBackpackWidth(Width);
		RefreshItemMapByAddItem(itemData);
	}

	private void RemoveItemData(HonamiStoryBagUpdateInfo updateInfo)
	{
		HonamiStoryItemDataBase itemDataByInstanceId = GetItemDataByInstanceId(updateInfo.ItemIncrId);
		foreach (int item in itemDataByInstanceId.GetGridFillPositionByPosition(updateInfo.OriHonamiStoryPosInfo.Position, updateInfo.OriHonamiStoryPosInfo.IsCross))
		{
			ItemPosMap.Remove(item);
			EmptyGridSet.Add(item);
		}
		ItemList.Remove(itemDataByInstanceId);
		ItemMap.Remove(itemDataByInstanceId.GetIncId());
	}

	public virtual bool PushItemData(HonamiStoryItemDataBase itemData)
	{
		return false;
	}

	public void ClearBackpack()
	{
		foreach (KeyValuePair<int, HonamiStoryItemDataBase> item in ItemMap)
		{
			HonamiStoryModel.Instance.RemoveItemData(item.Key);
		}
		EmptyGridSet.Clear();
		for (int i = 0; i < GetCapacity(); i++)
		{
			EmptyGridSet.Add(i);
		}
		OverflowCapacity = 0;
		ItemList.Clear();
		ItemMap.Clear();
		ItemPosMap.Clear();
	}

	public List<HonamiStoryItemDataBase> GetItemDataList()
	{
		List<HonamiStoryItemDataBase> list = new List<HonamiStoryItemDataBase>();
		foreach (HonamiStoryItemDataBase item in ItemList)
		{
			list.Add(item);
		}
		return list;
	}

	public HonamiStoryItemDataBase? GetItemDataByInstanceId(int instanceId, bool needLog = true)
	{
		if (ItemMap.TryGetValue(instanceId, out HonamiStoryItemDataBase value))
		{
			return value;
		}
		if (needLog)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)59, $"ItemDataMap not found instanceId: {instanceId}", default(ReadOnlySpan<(string, object)>));
		}
		return null;
	}

	public HonamiStoryItemDataBase? GetItemDataByPosition(int position)
	{
		if (ItemPosMap.TryGetValue(position, out HonamiStoryItemDataBase value))
		{
			return value;
		}
		return null;
	}

	public int GetWidthCount()
	{
		return Width;
	}

	public int GetHeightCount()
	{
		return GetHeightCount(false);
	}

	public int GetHeightCount(bool needOverflow = false)
	{
		return (int)Math.Floor((double)(needOverflow ? (GetCapacity() + OverflowCapacity) : GetCapacity()) / (double)GetWidthCount());
	}

	public int GetCellWidth()
	{
		if (HonamiStoryUtil.IsMobileView())
		{
			return 134;
		}
		return 86;
	}

	public int GetCellHeight()
	{
		if (HonamiStoryUtil.IsMobileView())
		{
			return 134;
		}
		return 86;
	}

	public int GetCellHorizontalInterval()
	{
		HonamiStoryUtil.IsMobileView();
		return 2;
	}

	public int GetCellVerticalInterval()
	{
		HonamiStoryUtil.IsMobileView();
		return 2;
	}

	public void SetCapacity(int value)
	{
		Capacity = value;
	}

	public int GetCapacity()
	{
		return Capacity;
	}

	public int GetOverflowCapacity()
	{
		return OverflowCapacity;
	}

	public int RefreshOverflowCapacity()
	{
		if (BackpackType != EHonamiStoryBackpackType.Inventory)
		{
			OverflowCapacity = 0;
			return 0;
		}
		int num = Capacity / Width;
		int overflowCapacity = OverflowCapacity;
		int num2 = 0;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (HonamiStoryItemDataBase item in ItemList)
		{
			int num3 = (int)Math.Floor((double)item.GetPosition() / (double)Width);
			if (num3 + item.GetGridHeight() <= num)
			{
				continue;
			}
			num2 = Math.Max(num2, num3 + item.GetGridHeight() - num);
			foreach (int gridFillPosition in item.GetGridFillPositionList())
			{
				if (gridFillPosition >= Capacity)
				{
					hashSet.Add(gridFillPosition);
				}
			}
		}
		OverflowCapacity = num2 * Width;
		int capacity = GetCapacity();
		if (overflowCapacity > OverflowCapacity)
		{
			for (int i = OverflowCapacity; i < overflowCapacity; i++)
			{
				EmptyGridSet.Remove(capacity + i);
			}
		}
		else
		{
			for (int j = overflowCapacity; j < OverflowCapacity; j++)
			{
				if (!hashSet.Contains(capacity + j))
				{
					EmptyGridSet.Add(capacity + j);
				}
			}
		}
		return OverflowCapacity;
	}

	public int GetOccupy()
	{
		int num = 0;
		foreach (HonamiStoryItemDataBase item in ItemList)
		{
			num += item.GetGridHeight() * item.GetGridWidth();
		}
		return num;
	}

	public int GetTotalValue()
	{
		int num = 0;
		foreach (HonamiStoryItemDataBase item in ItemList)
		{
			num += item.GetSellPrice();
		}
		return num;
	}

	public bool CheckIsNewInBackpack()
	{
		foreach (HonamiStoryItemDataBase item in ItemList)
		{
			if (item.GetNewInBackpack())
			{
				return true;
			}
		}
		return false;
	}

	public void ClearNewInBackpack()
	{
		foreach (HonamiStoryItemDataBase item in ItemList)
		{
			if (item.GetNewInBackpack())
			{
				item.SetNewInBackpack(value: false);
			}
		}
	}

	public HashSet<int> GetEmptyGridSet()
	{
		return EmptyGridSet;
	}
}
