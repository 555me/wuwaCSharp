using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBackpackData
{
	private int ActivityId;

	private PanelPos[][] PanelPosDoublyList = Array.Empty<PanelPos[]>();

	private readonly Dictionary<PanelPos, DangoBrawlBackpackGridData> GridDataMap = new Dictionary<PanelPos, DangoBrawlBackpackGridData>();

	private readonly Dictionary<int, DangoBrawlBackpackItemData> ItemDataMap = new Dictionary<int, DangoBrawlBackpackItemData>();

	public int MyActivityId => ActivityId;

	public void Init(int activityId, DangoBrawlBackPackServerData serverData)
	{
		ActivityId = activityId;
		InitPanelPosDoublyList();
		InitGridDataMap();
		InitItemBlockDataMap(serverData);
	}

	private void InitPanelPosDoublyList()
	{
		DangoBrawlGridSize panelSizeById = DangoBrawlConfig.Instance.GetPanelSizeById(ActivityId);
		PanelPosDoublyList = new PanelPos[panelSizeById.Height][];
		for (int i = 0; i < panelSizeById.Height; i++)
		{
			PanelPosDoublyList[i] = new PanelPos[panelSizeById.Width];
			for (int j = 0; j < panelSizeById.Width; j++)
			{
				PanelPosDoublyList[i][j] = new PanelPos(i, j);
			}
		}
	}

	private void InitGridDataMap()
	{
		GridDataMap.Clear();
		DangoBrawlGridSize panelSizeById = DangoBrawlConfig.Instance.GetPanelSizeById(ActivityId);
		for (int i = 0; i < panelSizeById.Height; i++)
		{
			for (int j = 0; j < panelSizeById.Width; j++)
			{
				PanelPos panelPos = PanelPosDoublyList[i][j];
				DangoBrawlBackpackGridData value = new DangoBrawlBackpackGridData(panelPos);
				GridDataMap[panelPos] = value;
			}
		}
	}

	private void InitItemBlockDataMap(DangoBrawlBackPackServerData serverData)
	{
		ItemDataMap.Clear();
		List<DangoBrawlBackPackItemServerData> itemList = serverData.GetItemList();
		List<DangoBrawlBackpackItemData> list = new List<DangoBrawlBackpackItemData>(itemList.Count);
		List<DangoBrawlBackpackItemData> list2 = new List<DangoBrawlBackpackItemData>();
		for (int i = 0; i < itemList.Count; i++)
		{
			DangoBrawlBackpackItemData dangoBrawlBackpackItemData = new DangoBrawlBackpackItemData(itemList[i]);
			if (dangoBrawlBackpackItemData.MyTemplateType == EDangoBrawlTemplateType.Bag)
			{
				list.Add(dangoBrawlBackpackItemData);
			}
			else
			{
				list2.Add(dangoBrawlBackpackItemData);
			}
		}
		list.AddRange(list2);
		foreach (DangoBrawlBackpackItemData item in list)
		{
			AddItemData(item, emitEvent: false);
		}
	}

	public bool AddItemData(DangoBrawlBackpackItemData data, bool emitEvent = true)
	{
		List<DangoBrawlBackpackGridData> occupyGridList = GetOccupyGridList(data);
		if (occupyGridList == null)
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[AddItemData] : 物品占位格越级！", new ReadOnlySpan<(string, object)>(("data", (object)data)));
			return false;
		}
		foreach (DangoBrawlBackpackGridData item in occupyGridList)
		{
			if (!item.IsCanEquipBagPackItem(data.MyTemplateType))
			{
				Log.Instance.Warn((ELogModule)345, (ELogAuthor)107, "[AddItemData] : 物品校验不规范！", new ReadOnlySpan<(string, object)>(("data", (object)data)));
				return false;
			}
		}
		ItemDataMap[data.MyUid] = data;
		foreach (DangoBrawlBackpackGridData item2 in occupyGridList)
		{
			item2.EquipBagPackItem(data.MyUid, data.MyTemplateType);
		}
		data.MyLastAnchor = new ItemSucAnchor
		{
			SourceKind = EDragSourceKind.Bag,
			BagPos = (new PanelPos(data.MyLeftTopPos.RowIndex, data.MyLeftTopPos.ColIndex), data.MyRotation)
		};
		if (emitEvent)
		{
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBackpackModified, EDangoBrawlModifyType.Add, data.MyUid);
		}
		return true;
	}

	public bool RemoveItemData(int uid, bool emitEvent = true)
	{
		if (!ItemDataMap.TryGetValue(uid, out DangoBrawlBackpackItemData value))
		{
			return false;
		}
		List<DangoBrawlBackpackGridData> occupyGridList = GetOccupyGridList(value);
		if (occupyGridList != null)
		{
			foreach (DangoBrawlBackpackGridData item in occupyGridList)
			{
				if (((value.MyTemplateType == EDangoBrawlTemplateType.Bag) ? item.GridEquipBagId : item.GridEquipBagItemId) == uid)
				{
					item.UnEquipBagPackItem(value.MyTemplateType);
				}
			}
		}
		ItemDataMap.Remove(uid);
		if (emitEvent)
		{
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBackpackModified, EDangoBrawlModifyType.Remove, uid);
		}
		return true;
	}

	public bool ModifyItem(int uid, PanelPos leftTopPos, EDangoBrawlRotate rotate, bool emitEvent = true)
	{
		if (!ItemDataMap.TryGetValue(uid, out DangoBrawlBackpackItemData value))
		{
			return false;
		}
		value.MyLeftTopPos = leftTopPos;
		value.MyRotation = rotate;
		if (emitEvent)
		{
			EventSystem.Instance.Emit(EEventName.OnDangoBrawlBackpackModified, EDangoBrawlModifyType.Modify, uid);
		}
		return true;
	}

	private List<PanelPos> GetAbsoluteOccupyPosList(PanelPos itemPos, PanelPos[] panelPosList)
	{
		List<PanelPos> list = new List<PanelPos>(panelPosList.Length);
		for (int i = 0; i < panelPosList.Length; i++)
		{
			PanelPos panelPos = panelPosList[i];
			list.Add(new PanelPos(itemPos.RowIndex + panelPos.RowIndex, itemPos.ColIndex + panelPos.ColIndex));
		}
		return list;
	}

	private List<DangoBrawlBackpackGridData>? GetOccupyGridList(DangoBrawlBackpackItemData data)
	{
		List<PanelPos> absoluteOccupyPosList = GetAbsoluteOccupyPosList(data.MyLeftTopPos, data.MyPanelPosList);
		int num = PanelPosDoublyList.Length;
		int num2 = ((num > 0) ? PanelPosDoublyList[0].Length : 0);
		List<DangoBrawlBackpackGridData> list = new List<DangoBrawlBackpackGridData>();
		foreach (PanelPos item in absoluteOccupyPosList)
		{
			int rowIndex = item.RowIndex;
			int colIndex = item.ColIndex;
			if (rowIndex < 0 || rowIndex >= num || colIndex < 0 || colIndex >= num2)
			{
				return null;
			}
			PanelPos key = PanelPosDoublyList[rowIndex][colIndex];
			if (!GridDataMap.TryGetValue(key, out DangoBrawlBackpackGridData value))
			{
				return null;
			}
			list.Add(value);
		}
		return list;
	}

	public DangoBrawlBackpackItemData? GetItem(int uid)
	{
		if (!ItemDataMap.TryGetValue(uid, out DangoBrawlBackpackItemData value))
		{
			return null;
		}
		return value;
	}

	public List<DangoBrawlBackpackItemData> GetItemList()
	{
		return new List<DangoBrawlBackpackItemData>(ItemDataMap.Values);
	}

	public int GetCurrentWeight()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (DangoBrawlBackpackItemData value in ItemDataMap.Values)
		{
			Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(value.MyConfigId);
			int num2 = num;
			int num3;
			if (!dangoBrawlItemById.HasValue)
			{
				num3 = 0;
			}
			else
			{
				DangoBrawlItem valueOrDefault = dangoBrawlItemById.GetValueOrDefault();
				num3 = valueOrDefault.Cost;
			}
			num = num2 + num3;
		}
		return num;
	}

	public PanelPos[][] GetPanelPosDoublyList()
	{
		return PanelPosDoublyList;
	}

	public bool HasBagItemAt(PanelPos val)
	{
		if (GridDataMap.TryGetValue(val, out DangoBrawlBackpackGridData value))
		{
			return value.GridEquipBagItemId != -1;
		}
		return false;
	}

	public int GetBagItemIdAt(PanelPos val)
	{
		if (!GridDataMap.TryGetValue(val, out DangoBrawlBackpackGridData value))
		{
			return -1;
		}
		return value.GridEquipBagItemId;
	}

	public int GetBagIdAt(PanelPos val)
	{
		if (!GridDataMap.TryGetValue(val, out DangoBrawlBackpackGridData value))
		{
			return -1;
		}
		return value.GridEquipBagId;
	}

	public bool CanPlaceItem(PanelPos leftTopPos, PanelPos[] panelPosList, EDangoBrawlTemplateType type, int excludeUid = -1)
	{
		int num = PanelPosDoublyList.Length;
		int num2 = ((num > 0) ? PanelPosDoublyList[0].Length : 0);
		DangoBrawlBackpackItemData dangoBrawlBackpackItemData = ((excludeUid != -1) ? GetItem(excludeUid) : null);
		HashSet<DangoBrawlBackpackGridData> hashSet = ((dangoBrawlBackpackItemData != null) ? new HashSet<DangoBrawlBackpackGridData>(GetOccupyGridList(dangoBrawlBackpackItemData) ?? new List<DangoBrawlBackpackGridData>()) : null);
		for (int i = 0; i < panelPosList.Length; i++)
		{
			PanelPos panelPos = panelPosList[i];
			int num3 = leftTopPos.RowIndex + panelPos.RowIndex;
			int num4 = leftTopPos.ColIndex + panelPos.ColIndex;
			if (num3 < 0 || num3 >= num || num4 < 0 || num4 >= num2)
			{
				return false;
			}
			PanelPos key = PanelPosDoublyList[num3][num4];
			if (!GridDataMap.TryGetValue(key, out DangoBrawlBackpackGridData value))
			{
				return false;
			}
			if ((hashSet == null || !hashSet.Contains(value)) && !value.IsCanEquipBagPackItem(type))
			{
				return false;
			}
		}
		return true;
	}

	public bool CanPlaceItem(PanelPos leftTopPos, PanelPos[] panelPosList, EDangoBrawlTemplateType type, IReadOnlyCollection<int> excludeUids)
	{
		int num = PanelPosDoublyList.Length;
		int num2 = ((num > 0) ? PanelPosDoublyList[0].Length : 0);
		HashSet<DangoBrawlBackpackGridData> hashSet = new HashSet<DangoBrawlBackpackGridData>();
		foreach (int excludeUid in excludeUids)
		{
			if (excludeUid == -1)
			{
				continue;
			}
			DangoBrawlBackpackItemData item = GetItem(excludeUid);
			if (item == null)
			{
				continue;
			}
			List<DangoBrawlBackpackGridData> occupyGridList = GetOccupyGridList(item);
			if (occupyGridList == null)
			{
				continue;
			}
			foreach (DangoBrawlBackpackGridData item2 in occupyGridList)
			{
				hashSet.Add(item2);
			}
		}
		for (int i = 0; i < panelPosList.Length; i++)
		{
			PanelPos panelPos = panelPosList[i];
			int num3 = leftTopPos.RowIndex + panelPos.RowIndex;
			int num4 = leftTopPos.ColIndex + panelPos.ColIndex;
			if (num3 < 0 || num3 >= num || num4 < 0 || num4 >= num2)
			{
				return false;
			}
			PanelPos key = PanelPosDoublyList[num3][num4];
			if (!GridDataMap.TryGetValue(key, out DangoBrawlBackpackGridData value))
			{
				return false;
			}
			if (!hashSet.Contains(value) && !value.IsCanEquipBagPackItem(type))
			{
				return false;
			}
		}
		return true;
	}

	public List<DangoBrawlBackpackItemData>? GetOverlapItems(PanelPos leftTopPos, PanelPos[] panelPosList, EDangoBrawlTemplateType type, int[]? excludeUids = null)
	{
		int num = PanelPosDoublyList.Length;
		int num2 = ((num > 0) ? PanelPosDoublyList[0].Length : 0);
		HashSet<int> hashSet = new HashSet<int>();
		if (excludeUids != null)
		{
			foreach (int num3 in excludeUids)
			{
				if (num3 != -1)
				{
					hashSet.Add(num3);
				}
			}
		}
		HashSet<int> hashSet2 = new HashSet<int>();
		for (int i = 0; i < panelPosList.Length; i++)
		{
			PanelPos panelPos = panelPosList[i];
			int num4 = leftTopPos.RowIndex + panelPos.RowIndex;
			int num5 = leftTopPos.ColIndex + panelPos.ColIndex;
			if (num4 < 0 || num4 >= num || num5 < 0 || num5 >= num2)
			{
				return null;
			}
			PanelPos key = PanelPosDoublyList[num4][num5];
			if (!GridDataMap.TryGetValue(key, out DangoBrawlBackpackGridData value))
			{
				return null;
			}
			int num6 = ((type == EDangoBrawlTemplateType.Bag) ? value.GridEquipBagId : value.GridEquipBagItemId);
			if (num6 != -1 && !hashSet.Contains(num6))
			{
				hashSet2.Add(num6);
			}
		}
		List<DangoBrawlBackpackItemData> list = new List<DangoBrawlBackpackItemData>();
		foreach (int item in hashSet2)
		{
			if (!ItemDataMap.TryGetValue(item, out DangoBrawlBackpackItemData value2))
			{
				return null;
			}
			if (value2.MyTemplateType != type)
			{
				return null;
			}
			list.Add(value2);
		}
		return list;
	}

	public List<DangoBrawlBackpackItemData> GetBagFollowerItems(int bagUid)
	{
		if (!ItemDataMap.TryGetValue(bagUid, out DangoBrawlBackpackItemData value) || value.MyTemplateType != EDangoBrawlTemplateType.Bag)
		{
			return new List<DangoBrawlBackpackItemData>();
		}
		HashSet<string> hashSet = new HashSet<string>();
		PanelPos[] myPanelPosList = value.MyPanelPosList;
		for (int i = 0; i < myPanelPosList.Length; i++)
		{
			PanelPos panelPos = myPanelPosList[i];
			hashSet.Add($"{value.MyLeftTopPos.RowIndex + panelPos.RowIndex},{value.MyLeftTopPos.ColIndex + panelPos.ColIndex}");
		}
		List<DangoBrawlBackpackItemData> list = new List<DangoBrawlBackpackItemData>();
		foreach (DangoBrawlBackpackItemData value2 in ItemDataMap.Values)
		{
			if (value2.MyTemplateType == EDangoBrawlTemplateType.Bag)
			{
				continue;
			}
			myPanelPosList = value2.MyPanelPosList;
			for (int i = 0; i < myPanelPosList.Length; i++)
			{
				PanelPos panelPos2 = myPanelPosList[i];
				if (hashSet.Contains($"{value2.MyLeftTopPos.RowIndex + panelPos2.RowIndex},{value2.MyLeftTopPos.ColIndex + panelPos2.ColIndex}"))
				{
					list.Add(value2);
					break;
				}
			}
		}
		return list;
	}

	public List<StarMatch> CollectStarMatches()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		List<StarMatch> list = new List<StarMatch>();
		foreach (DangoBrawlBackpackItemData value2 in ItemDataMap.Values)
		{
			PanelPos[] myStarPanelPosList = value2.MyStarPanelPosList;
			if (myStarPanelPosList.Length == 0)
			{
				continue;
			}
			Nullable dangoBrawlItemById = DangoBrawlConfig.Instance.GetDangoBrawlItemById(value2.MyConfigId);
			if (!dangoBrawlItemById.HasValue)
			{
				continue;
			}
			HashSet<int> hashSet = new HashSet<int>();
			int num = 0;
			DangoBrawlItem value;
			while (true)
			{
				int num2 = num;
				value = dangoBrawlItemById.Value;
				if (num2 >= value.EffectItemTagLength)
				{
					break;
				}
				value = dangoBrawlItemById.Value;
				hashSet.Add(value.EffectItemTag(num));
				num++;
			}
			if (hashSet.Count == 0)
			{
				continue;
			}
			value = dangoBrawlItemById.Value;
			bool effectNoSameItem = value.EffectNoSameItem;
			List<(int, PanelPos, int)> list2 = new List<(int, PanelPos, int)>(myStarPanelPosList.Length);
			for (int i = 0; i < myStarPanelPosList.Length; i++)
			{
				PanelPos panelPos = new PanelPos(value2.MyLeftTopPos.RowIndex + myStarPanelPosList[i].RowIndex, value2.MyLeftTopPos.ColIndex + myStarPanelPosList[i].ColIndex);
				list2.Add((i, panelPos, GetBagItemIdAt(panelPos)));
			}
			HashSet<int> hashSet2 = new HashSet<int>();
			HashSet<int> hashSet3 = new HashSet<int>();
			NoLinq.SortStable<(int, PanelPos, int)>(list2, (Comparison<(int, PanelPos, int)>)(((int Idx, PanelPos Pos, int Uid) left, (int Idx, PanelPos Pos, int Uid) right) =>
			{
				int num5 = left.Pos.RowIndex.CompareTo(right.Pos.RowIndex);
				return (num5 == 0) ? left.Pos.ColIndex.CompareTo(right.Pos.ColIndex) : num5;
			}));
			foreach (var item2 in list2)
			{
				if (item2.Item3 == -1 || item2.Item3 == value2.MyUid || !hashSet2.Add(item2.Item3))
				{
					continue;
				}
				DangoBrawlBackpackItemData item = GetItem(item2.Item3);
				if (item == null)
				{
					continue;
				}
				Nullable dangoBrawlItemById2 = DangoBrawlConfig.Instance.GetDangoBrawlItemById(item.MyConfigId);
				if (!dangoBrawlItemById2.HasValue)
				{
					continue;
				}
				bool flag = false;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					value = dangoBrawlItemById2.Value;
					if (num4 >= value.ItemTagsLength)
					{
						break;
					}
					value = dangoBrawlItemById2.Value;
					if (hashSet.Contains(value.ItemTags(num3)))
					{
						flag = true;
						break;
					}
					num3++;
				}
				if (flag && (!effectNoSameItem || hashSet3.Add(item.MyConfigId)))
				{
					list.Add(new StarMatch(value2.MyUid, item2.Item1, item2.Item3));
				}
			}
		}
		return list;
	}

	public bool AreAllCellsHaveBag(PanelPos leftTopPos, PanelPos[] panelPosList)
	{
		int num = PanelPosDoublyList.Length;
		int num2 = ((num > 0) ? PanelPosDoublyList[0].Length : 0);
		for (int i = 0; i < panelPosList.Length; i++)
		{
			PanelPos panelPos = panelPosList[i];
			int num3 = leftTopPos.RowIndex + panelPos.RowIndex;
			int num4 = leftTopPos.ColIndex + panelPos.ColIndex;
			if (num3 < 0 || num3 >= num || num4 < 0 || num4 >= num2)
			{
				return false;
			}
			PanelPos key = PanelPosDoublyList[num3][num4];
			if (!GridDataMap.TryGetValue(key, out DangoBrawlBackpackGridData value))
			{
				return false;
			}
			if ((value.GridState & EDangoBrawlGridEquipState.Bag) == 0)
			{
				return false;
			}
		}
		return true;
	}
}
