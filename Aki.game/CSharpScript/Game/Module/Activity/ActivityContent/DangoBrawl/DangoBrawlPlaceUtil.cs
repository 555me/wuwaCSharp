using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public static class DangoBrawlPlaceUtil
{
	public static EDangoBrawlPlaceMode EvaluateMode(DangoBrawlBackpackData bag, IDragVisual visual, PanelPos leftTop, EDangoBrawlRotate rotate)
	{
		DangoBrawlPlacementResult result;
		return EvaluateCore(bag, visual, leftTop, rotate, collectDetail: false, out result);
	}

	public static DangoBrawlPlacementResult EvaluatePlan(DangoBrawlBackpackData bag, IDragVisual visual, PanelPos leftTop, EDangoBrawlRotate rotate, bool followerBestEffort = false, bool skipFollowers = false)
	{
		EvaluateCore(bag, visual, leftTop, rotate, collectDetail: true, out DangoBrawlPlacementResult result, skipFollowers, followerBestEffort);
		return result;
	}

	public static EDangoBrawlPlaceMode EvaluatePrimaryMode(DangoBrawlBackpackData bag, IDragVisual visual, PanelPos leftTop, EDangoBrawlRotate rotate)
	{
		DangoBrawlPlacementResult result;
		return EvaluateCore(bag, visual, leftTop, rotate, collectDetail: false, out result, skipFollowers: true);
	}

	private static EDangoBrawlPlaceMode EvaluateCore(DangoBrawlBackpackData bag, IDragVisual visual, PanelPos leftTop, EDangoBrawlRotate rotate, bool collectDetail, out DangoBrawlPlacementResult? result, bool skipFollowers = false, bool followerBestEffort = false)
	{
		result = (collectDetail ? new DangoBrawlPlacementResult() : null);
		DangoBrawlBackpackItemData dangoBrawlBackpackItemData = bag.GetItem(visual.SourceUid) ?? (visual.DraggableItem?.MyItemData as DangoBrawlBackpackItemData);
		PanelPos[] primaryPanelPosList = GetPrimaryPanelPosList(visual, rotate, dangoBrawlBackpackItemData);
		if (primaryPanelPosList == null)
		{
			return FinishMode(result, EDangoBrawlPlaceMode.Cannot);
		}
		List<int> list = CollectExcludeUids(visual);
		if (collectDetail)
		{
			result.PrimaryLeftTop = leftTop;
			result.PrimaryRotate = rotate;
			result.PrimaryDraggingPos = primaryPanelPosList;
			result.PlacedCells = CollectPlacedCells(bag, visual, leftTop, rotate, primaryPanelPosList, dangoBrawlBackpackItemData);
		}
		List<DangoBrawlBackpackItemData> overlapItems = bag.GetOverlapItems(leftTop, primaryPanelPosList, visual.TemplateType, list.ToArray());
		if (overlapItems == null)
		{
			return FinishMode(result, EDangoBrawlPlaceMode.Cannot);
		}
		if (overlapItems.Count == 0)
		{
			if (!bag.CanPlaceItem(leftTop, primaryPanelPosList, visual.TemplateType, list))
			{
				return FinishMode(result, EDangoBrawlPlaceMode.Cannot);
			}
		}
		else if (visual.TemplateType != EDangoBrawlTemplateType.Bag && !bag.AreAllCellsHaveBag(leftTop, primaryPanelPosList))
		{
			return FinishMode(result, EDangoBrawlPlaceMode.Cannot);
		}
		HashSet<(int, int)> hashSet = ((visual.TemplateType == EDangoBrawlTemplateType.Bag) ? BuildAbsCellSet(leftTop, primaryPanelPosList) : null);
		HashSet<int> seenUids = new HashSet<int>();
		List<DangoBrawlBackpackItemData> evictions = new List<DangoBrawlBackpackItemData>();
		List<int> list2 = new List<int>();
		foreach (DangoBrawlBackpackItemData item2 in overlapItems)
		{
			TryPush(item2);
			if (visual.TemplateType != EDangoBrawlTemplateType.Bag)
			{
				continue;
			}
			list2.Add(item2.MyUid);
			HashSet<(int, int)> hashSet2 = BuildAbsCellSet(item2.MyLeftTopPos, item2.MyPanelPosList);
			foreach (DangoBrawlBackpackItemData bagFollowerItem in bag.GetBagFollowerItems(item2.MyUid))
			{
				if (list.Contains(bagFollowerItem.MyUid))
				{
					continue;
				}
				bool flag = true;
				if (hashSet != null)
				{
					PanelPos[] myPanelPosList = bagFollowerItem.MyPanelPosList;
					for (int i = 0; i < myPanelPosList.Length; i++)
					{
						PanelPos panelPos = myPanelPosList[i];
						(int, int) item = (bagFollowerItem.MyLeftTopPos.RowIndex + panelPos.RowIndex, bagFollowerItem.MyLeftTopPos.ColIndex + panelPos.ColIndex);
						if (hashSet2.Contains(item) && !hashSet.Contains(item))
						{
							flag = false;
							break;
						}
					}
				}
				else
				{
					flag = false;
				}
				if (!flag)
				{
					TryPush(bagFollowerItem);
				}
			}
		}
		EDangoBrawlPlaceMode primaryMode = ((evictions.Count != 0) ? EDangoBrawlPlaceMode.ByReplace : EDangoBrawlPlaceMode.Direct);
		if (collectDetail)
		{
			result.PrimaryMode = primaryMode;
		}
		if (!skipFollowers)
		{
			List<DangoBrawlFollowerVerdict> list3 = (collectDetail ? new List<DangoBrawlFollowerVerdict>() : null);
			List<DangoBrawlBackpackItemData> list4 = TryCollectFollowerEvictions(bag, visual, leftTop, rotate, primaryPanelPosList, list, list2, followerBestEffort, list3);
			if (collectDetail)
			{
				result.FollowerVerdicts = list3.ToArray();
			}
			if (list4 == null)
			{
				if (result != null)
				{
					result.Mode = EDangoBrawlPlaceMode.Cannot;
				}
				return EDangoBrawlPlaceMode.Cannot;
			}
			foreach (DangoBrawlBackpackItemData item3 in list4)
			{
				TryPush(item3);
			}
		}
		EDangoBrawlPlaceMode eDangoBrawlPlaceMode = ((evictions.Count != 0) ? EDangoBrawlPlaceMode.ByReplace : EDangoBrawlPlaceMode.Direct);
		if (!collectDetail)
		{
			return eDangoBrawlPlaceMode;
		}
		result.Mode = eDangoBrawlPlaceMode;
		result.ItemsToReplace = BuildReplacedItems(evictions);
		return eDangoBrawlPlaceMode;
		void TryPush(DangoBrawlBackpackItemData it)
		{
			if (seenUids.Add(it.MyUid))
			{
				evictions.Add(it);
			}
		}
	}

	private static EDangoBrawlPlaceMode FinishMode(DangoBrawlPlacementResult? result, EDangoBrawlPlaceMode mode)
	{
		if (result != null)
		{
			result.Mode = mode;
			result.PrimaryMode = mode;
		}
		return mode;
	}

	private static DangoBrawlReplacedItem[] BuildReplacedItems(List<DangoBrawlBackpackItemData> evictions)
	{
		if (evictions.Count == 0)
		{
			return Array.Empty<DangoBrawlReplacedItem>();
		}
		DangoBrawlReplacedItem[] array = new DangoBrawlReplacedItem[evictions.Count];
		for (int i = 0; i < evictions.Count; i++)
		{
			DangoBrawlBackpackItemData dangoBrawlBackpackItemData = evictions[i];
			array[i] = new DangoBrawlReplacedItem
			{
				Item = dangoBrawlBackpackItemData,
				OwnerUid = dangoBrawlBackpackItemData.MyUid,
				OccupiedCells = AbsCells(dangoBrawlBackpackItemData.MyLeftTopPos, dangoBrawlBackpackItemData.MyPanelPosList)
			};
		}
		return array;
	}

	private static DangoBrawlPlacedCell[] CollectPlacedCells(DangoBrawlBackpackData bag, IDragVisual visual, PanelPos leftTop, EDangoBrawlRotate rotate, PanelPos[] draggingPos, DangoBrawlBackpackItemData? primaryItem)
	{
		List<DangoBrawlPlacedCell> list = new List<DangoBrawlPlacedCell>();
		int ownerUid = ((visual.SourceUid > 0) ? visual.SourceUid : (primaryItem?.MyUid ?? (-1)));
		PanelPos[] array = draggingPos;
		for (int i = 0; i < array.Length; i++)
		{
			PanelPos panelPos = array[i];
			list.Add(new DangoBrawlPlacedCell
			{
				Pos = new PanelPos(leftTop.RowIndex + panelPos.RowIndex, leftTop.ColIndex + panelPos.ColIndex),
				OwnerUid = ownerUid
			});
		}
		List<(DangoBrawlBackpackItemData, PanelPos, PanelPos[])> list2 = CollectFollowerPlacements(bag, visual, leftTop, rotate);
		if (list2 != null)
		{
			foreach (var item3 in list2)
			{
				DangoBrawlBackpackItemData item = item3.Item1;
				PanelPos item2 = item3.Item2;
				array = item3.Item3;
				for (int i = 0; i < array.Length; i++)
				{
					PanelPos panelPos2 = array[i];
					list.Add(new DangoBrawlPlacedCell
					{
						Pos = new PanelPos(item2.RowIndex + panelPos2.RowIndex, item2.ColIndex + panelPos2.ColIndex),
						OwnerUid = item.MyUid
					});
				}
			}
		}
		return list.ToArray();
	}

	private static PanelPos[] AbsCells(PanelPos leftTop, PanelPos[] rels)
	{
		PanelPos[] array = new PanelPos[rels.Length];
		for (int i = 0; i < rels.Length; i++)
		{
			array[i] = new PanelPos(leftTop.RowIndex + rels[i].RowIndex, leftTop.ColIndex + rels[i].ColIndex);
		}
		return array;
	}

	private static List<int> CollectExcludeUids(IDragVisual visual)
	{
		List<int> list = new List<int>();
		if (visual.Source == EDragSourceKind.Bag || visual.Source == EDragSourceKind.Bench)
		{
			list.Add(visual.SourceUid);
		}
		DragPayloadFollower[] followers = visual.Followers;
		for (int i = 0; i < followers.Length; i++)
		{
			int? num = followers[i].View.MyItemData?.MyUid;
			if (num.HasValue && num.Value > 0)
			{
				list.Add(num.Value);
			}
		}
		return list;
	}

	private static HashSet<(int Row, int Col)> BuildAbsCellSet(PanelPos leftTop, PanelPos[] relPositions)
	{
		HashSet<(int, int)> hashSet = new HashSet<(int, int)>(relPositions.Length);
		for (int i = 0; i < relPositions.Length; i++)
		{
			PanelPos panelPos = relPositions[i];
			hashSet.Add((leftTop.RowIndex + panelPos.RowIndex, leftTop.ColIndex + panelPos.ColIndex));
		}
		return hashSet;
	}

	private static PanelPos[]? GetPrimaryPanelPosList(IDragVisual visual, EDangoBrawlRotate rotate, DangoBrawlBackpackItemData? item)
	{
		if (visual.ConfigId <= 0)
		{
			return null;
		}
		if (item != null)
		{
			if (visual.TemplateType == EDangoBrawlTemplateType.Bag && item.MyRotation == rotate)
			{
				return item.MyPanelPosList;
			}
		}
		return DangoBrawlUtil.RotatePanelPosList(visual.ConfigId, rotate);
	}

	public static List<DangoBrawlBackpackItemData>? TryCollectFollowerEvictions(DangoBrawlBackpackData bag, IDragVisual visual, PanelPos targetLT, EDangoBrawlRotate targetRotate, PanelPos[] primaryDraggingPos, IReadOnlyCollection<int> excludeUids, IReadOnlyCollection<int>? removedBagUids = null, bool followerBestEffort = false, List<DangoBrawlFollowerVerdict>? verdictsOut = null)
	{
		List<DangoBrawlBackpackItemData> list = new List<DangoBrawlBackpackItemData>();
		List<(DangoBrawlBackpackItemData, PanelPos, PanelPos[])> list2 = CollectFollowerPlacements(bag, visual, targetLT, targetRotate);
		if (list2 == null)
		{
			return null;
		}
		if (list2.Count == 0)
		{
			return list;
		}
		PanelPos[][] panelPosDoublyList = bag.GetPanelPosDoublyList();
		int num = panelPosDoublyList.Length;
		int num2 = ((num > 0) ? panelPosDoublyList[0].Length : 0);
		HashSet<(int, int)> hashSet = BuildAbsCellSet(targetLT, primaryDraggingPos);
		HashSet<int> hashSet2 = new HashSet<int>(excludeUids);
		HashSet<int> hashSet3 = ((removedBagUids != null) ? new HashSet<int>(removedBagUids) : null);
		HashSet<int> hashSet4 = new HashSet<int>();
		foreach (var item5 in list2)
		{
			DangoBrawlBackpackItemData item = item5.Item1;
			PanelPos item2 = item5.Item2;
			PanelPos[] item3 = item5.Item3;
			bool flag = true;
			List<DangoBrawlBackpackItemData> list3 = new List<DangoBrawlBackpackItemData>();
			PanelPos[] array = item3;
			for (int i = 0; i < array.Length; i++)
			{
				PanelPos panelPos = array[i];
				int num3 = item2.RowIndex + panelPos.RowIndex;
				int num4 = item2.ColIndex + panelPos.ColIndex;
				if (num3 < 0 || num3 >= num || num4 < 0 || num4 >= num2)
				{
					flag = false;
					break;
				}
				PanelPos val = panelPosDoublyList[num3][num4];
				if (!hashSet.Contains((num3, num4)))
				{
					int bagIdAt = bag.GetBagIdAt(val);
					if (bagIdAt == -1 || hashSet2.Contains(bagIdAt) || (hashSet3 != null && hashSet3.Contains(bagIdAt)))
					{
						flag = false;
						break;
					}
				}
				int bagItemIdAt = bag.GetBagItemIdAt(val);
				if (bagItemIdAt != -1 && !hashSet2.Contains(bagItemIdAt))
				{
					DangoBrawlBackpackItemData item4 = bag.GetItem(bagItemIdAt);
					if (item4 != null)
					{
						list3.Add(item4);
					}
				}
			}
			verdictsOut?.Add(new DangoBrawlFollowerVerdict
			{
				Uid = item.MyUid,
				Mode = ((!flag) ? EDangoBrawlPlaceMode.Cannot : ((list3.Count > 0) ? EDangoBrawlPlaceMode.ByReplace : EDangoBrawlPlaceMode.Direct))
			});
			if (flag)
			{
				foreach (DangoBrawlBackpackItemData item6 in list3)
				{
					if (hashSet4.Add(item6.MyUid))
					{
						list.Add(item6);
					}
				}
			}
			else if (!followerBestEffort)
			{
				return null;
			}
		}
		return list;
	}

	private static List<(DangoBrawlBackpackItemData Item, PanelPos NewLeftTop, PanelPos[] PanelPosList)>? CollectFollowerPlacements(DangoBrawlBackpackData bag, IDragVisual visual, PanelPos targetLT, EDangoBrawlRotate targetRotate)
	{
		List<(DangoBrawlBackpackItemData, PanelPos, PanelPos[])> list = new List<(DangoBrawlBackpackItemData, PanelPos, PanelPos[])>();
		if (visual.TemplateType != EDangoBrawlTemplateType.Bag || visual.Followers.Length == 0)
		{
			return list;
		}
		DangoBrawlBackpackItemData dangoBrawlBackpackItemData = bag.GetItem(visual.SourceUid) ?? (visual.DraggableItem?.MyItemData as DangoBrawlBackpackItemData);
		if (dangoBrawlBackpackItemData == null)
		{
			return list;
		}
		bool flag = dangoBrawlBackpackItemData.MyRotation != targetRotate;
		PanelPos rotatedLeftTopPos = DangoBrawlUtil.GetRotatedLeftTopPos(dangoBrawlBackpackItemData.MyLeftTopPos, dangoBrawlBackpackItemData.MyRotation, targetRotate, dangoBrawlBackpackItemData.MyConfigId);
		int num = targetLT.RowIndex - rotatedLeftTopPos.RowIndex;
		int num2 = targetLT.ColIndex - rotatedLeftTopPos.ColIndex;
		DragPayloadFollower[] followers = visual.Followers;
		foreach (DragPayloadFollower dragPayloadFollower in followers)
		{
			int? num3 = dragPayloadFollower.View.MyItemData?.MyUid;
			if (!num3.HasValue || num3.Value <= 0)
			{
				continue;
			}
			DangoBrawlBackpackItemData dangoBrawlBackpackItemData2 = bag.GetItem(num3.Value) ?? (dragPayloadFollower.View.MyItemData as DangoBrawlBackpackItemData);
			if (dangoBrawlBackpackItemData2 == null)
			{
				continue;
			}
			PanelPos item3;
			PanelPos[] array;
			if (flag)
			{
				(PanelPos Pos, EDangoBrawlRotate Rotate) tuple = DangoBrawlUtil.RotateFollower(dangoBrawlBackpackItemData2, dangoBrawlBackpackItemData.MyLeftTopPos, dangoBrawlBackpackItemData.MyConfigId, dangoBrawlBackpackItemData.MyRotation, targetRotate, num, num2);
				PanelPos item = tuple.Pos;
				EDangoBrawlRotate item2 = tuple.Rotate;
				item3 = item;
				array = DangoBrawlUtil.RotatePanelPosList(dangoBrawlBackpackItemData2.MyConfigId, item2);
				if (array == null)
				{
					return null;
				}
			}
			else
			{
				item3 = new PanelPos(dangoBrawlBackpackItemData2.MyLeftTopPos.RowIndex + num, dangoBrawlBackpackItemData2.MyLeftTopPos.ColIndex + num2);
				array = dangoBrawlBackpackItemData2.MyPanelPosList;
			}
			list.Add((dangoBrawlBackpackItemData2, item3, array));
		}
		return list;
	}
}
