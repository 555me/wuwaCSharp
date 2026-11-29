using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapFrameTaskQueue;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant;

public class MapMarkContainer
{
	private readonly MapMarkPreemptiveFrameQueue MapMarkPreemptiveFrameQueue = new MapMarkPreemptiveFrameQueue(50);

	private readonly Dictionary<EMarkType, Dictionary<int, MarkItem>> MarkItems = new Dictionary<EMarkType, Dictionary<int, MarkItem>>();

	private readonly Dictionary<EMarkType, Dictionary<int, MarkItem>> DiffMapMarkItems = new Dictionary<EMarkType, Dictionary<int, MarkItem>>();

	private readonly Dictionary<int, HashSet<MarkItem>> MarkItemInGrid = new Dictionary<int, HashSet<MarkItem>>();

	private readonly HashSet<MarkItem> MarkItemTracking = new HashSet<MarkItem>();

	private readonly HashSet<MarkItem> TrackDeleteItems = new HashSet<MarkItem>();

	private readonly HashSet<MarkItem> CurrentUpdateSet = new HashSet<MarkItem>();

	private readonly HashSet<MarkItem> LastUpdateSet = new HashSet<MarkItem>();

	private readonly List<MarkItem> TempDeleteList = new List<MarkItem>();

	public void Tick()
	{
		MapMarkPreemptiveFrameQueue.Process();
	}

	public void ClearMarkItems(EMarkType? type, bool? recycleToPoolImmediately)
	{
		if (type.HasValue && type.Value != EMarkType.None)
		{
			if (MarkItems.TryGetValue(type.Value, out Dictionary<int, MarkItem> value))
			{
				foreach (MarkItem value3 in value.Values)
				{
					value3.Destroy(recycleToPoolImmediately ?? true);
					DeleteItemInGrid(value3);
				}
				value.Clear();
			}
			if (DiffMapMarkItems.TryGetValue(type.Value, out Dictionary<int, MarkItem> value2))
			{
				foreach (MarkItem value4 in value2.Values)
				{
					value4.Destroy(recycleToPoolImmediately ?? true);
				}
				value2.Clear();
			}
			MapMarkPreemptiveFrameQueue.CancelMapTaskByType(type.Value);
		}
		else
		{
			RemoveMarkItems(MarkItems, recycleToPoolImmediately);
			RemoveMarkItems(DiffMapMarkItems, recycleToPoolImmediately);
			MarkItemTracking.Clear();
			TrackDeleteItems.Clear();
			CurrentUpdateSet.Clear();
			LastUpdateSet.Clear();
			MarkItems.Clear();
			DiffMapMarkItems.Clear();
			MarkItemInGrid.Clear();
			MapMarkPreemptiveFrameQueue.Dispose();
		}
	}

	public void AddMarkItem(EMarkType markType, MarkItem markItem)
	{
		if (markItem == null)
		{
			return;
		}
		if (markItem.IsTracked && markItem.MarkType != EMarkType.Quest)
		{
			TrackMapMarkParams trackMapMarkParams = new TrackMapMarkParams
			{
				MarkType = markItem.MarkType,
				MarkId = markItem.MarkId,
				Track = true
			};
			if (!MapModel.Instance.IsEqualToCurTrack(trackMapMarkParams))
			{
				MapModel.Instance.SetCurTrackMark(trackMapMarkParams);
			}
			MarkItemTracking.Add(markItem);
		}
		if (markItem.IsInConsistentDistrict())
		{
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("markType", markType);
			buffer[1] = ("markId", markItem.MarkId);
			buffer[2] = ("MapType", markItem.MapType);
			buffer[3] = ("InstanceDungeonId", markItem.InstanceDungeonId);
			buffer[4] = ("MapId", markItem.MapId);
			MapLogger.Debug((ELogAuthor)87, "标记系统->MapMarkContainer.AddMarkItem, 被添加到跨地图列表，将不会显示在地图上", buffer);
			AddDiffMapMarkItem(markType, markItem);
			return;
		}
		if (!MarkItems.TryGetValue(markType, out Dictionary<int, MarkItem> value))
		{
			value = new Dictionary<int, MarkItem>();
			MarkItems[markType] = value;
		}
		if (value.TryAdd(markItem.MarkId, markItem))
		{
			AddItemInGrid(markItem);
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("markType", markType);
			buffer2[1] = ("markId", markItem.MarkId);
			buffer2[2] = ("MapType", markItem.MapType);
			MapLogger.Debug((ELogAuthor)87, "标记系统->MapMarkContainer.AddMarkItem", buffer2);
			EventSystem.Instance.Emit(EEventName.AddMapMark, markItem);
		}
		else if (WorldMapModel.Instance.EnableDebug)
		{
			MapLogger.ErrorOnce(markItem.MarkId, (ELogAuthor)87, "重复添加标记_MarkMgr", ("MarkId", (object)markItem.MarkId));
		}
	}

	private void AddDiffMapMarkItem(EMarkType markType, MarkItem markItem)
	{
		if (!DiffMapMarkItems.TryGetValue(markType, out Dictionary<int, MarkItem> value))
		{
			value = new Dictionary<int, MarkItem>();
			DiffMapMarkItems[markType] = value;
		}
		value[markItem.MarkId] = markItem;
	}

	public MarkItem? RemoveMarkItem(EMarkType markType, int markId)
	{
		MapMarkPreemptiveFrameQueue.CancelMapTask(markType, markId);
		if (!MarkItems.TryGetValue(markType, out Dictionary<int, MarkItem> value) || value.Count == 0)
		{
			return null;
		}
		if (value.Remove(markId, out var value2))
		{
			DeleteItemInGrid(value2);
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("markType", markType);
			buffer[1] = ("markId", markId);
			MapLogger.Debug((ELogAuthor)87, "标记系统->MapMarkContainer.RemoveMarkItem", buffer);
			return value2;
		}
		return null;
	}

	public void CollectViews(List<MarkPanelBase> result)
	{
		CollectViewsFrom(MarkItems, result);
		CollectViewsFrom(DiffMapMarkItems, result);
	}

	private static void CollectViewsFrom(Dictionary<EMarkType, Dictionary<int, MarkItem>> markItemMap, List<MarkPanelBase> result)
	{
		foreach (Dictionary<int, MarkItem> value in markItemMap.Values)
		{
			foreach (MarkItem value2 in value.Values)
			{
				if (value2.View != null)
				{
					result.Add(value2.View);
				}
			}
		}
	}

	private void RemoveMarkItems(Dictionary<EMarkType, Dictionary<int, MarkItem>> markItemMap, bool? recycleToPoolImmediately)
	{
		foreach (Dictionary<int, MarkItem> value in markItemMap.Values)
		{
			foreach (MarkItem value2 in value.Values)
			{
				value2.Destroy(recycleToPoolImmediately ?? true);
			}
		}
	}

	private void AddItemInGrid(MarkItem mark)
	{
		int num = MapUtil.ConvertWorldPositionToIndex(mark.WorldPosition);
		if (!MarkItemInGrid.TryGetValue(num, out HashSet<MarkItem> value))
		{
			HashSet<MarkItem> value2 = new HashSet<MarkItem> { mark };
			MarkItemInGrid[num] = value2;
		}
		else
		{
			ApplyAddItemToGridSet(value, mark);
		}
		mark.GridId = num;
	}

	private void ApplyAddItemToGridSet(HashSet<MarkItem> markSet, MarkItem mark)
	{
		if (!markSet.Add(mark))
		{
			MapLogger.ErrorOnce(mark.MarkId, (ELogAuthor)87, "重复添加标记到格子集合中_MarkMarkContainer", ("MarkId", (object)mark.MarkId));
		}
	}

	private void DeleteItemInGrid(MarkItem mark)
	{
		int gridId = mark.GridId;
		if (MarkItemInGrid.TryGetValue(gridId, out HashSet<MarkItem> value))
		{
			value.Remove(mark);
		}
	}

	public bool ExistMarkItem(EMarkType markType, int markId)
	{
		return GetMarkItemPurely(markType, markId) != null;
	}

	public bool ExistMarkItemTask(EMarkType markType, int markId)
	{
		return MapMarkPreemptiveFrameQueue.HasTask(markType, markId);
	}

	public MarkItem? GetMarkItem(EMarkType markType, int markId)
	{
		MapMarkPreemptiveFrameQueue.ForceExecuteTask(markType, markId);
		return GetMarkItemPurely(markType, markId);
	}

	public MarkItem? GetMarkItemPurely(EMarkType markType, int markId)
	{
		if (markType == EMarkType.None)
		{
			return GetMarkItemById(markId);
		}
		Dictionary<int, MarkItem> markItemsByType = GetMarkItemsByType(markType);
		if (markItemsByType == null)
		{
			return null;
		}
		if (markItemsByType.TryGetValue(markId, out var value))
		{
			return value;
		}
		return GetDifferMapMarkItem(markType, markId);
	}

	public MarkItem? GetMarkItemById(int markId, bool withCrossMap = false)
	{
		MarkItem markItem = FindMarkItemFunc(MarkItems);
		if ((markItem == null) & withCrossMap)
		{
			markItem = FindMarkItemFunc(DiffMapMarkItems);
		}
		return markItem;
		MarkItem? FindMarkItemFunc(Dictionary<EMarkType, Dictionary<int, MarkItem>> allMarkItemMap)
		{
			foreach (Dictionary<int, MarkItem> value2 in allMarkItemMap.Values)
			{
				if (value2.TryGetValue(markId, out var value))
				{
					return value;
				}
			}
			return null;
		}
	}

	public MarkItem? GetDifferMapMarkItem(EMarkType markType, int markId)
	{
		if (DiffMapMarkItems.TryGetValue(markType, out Dictionary<int, MarkItem> value))
		{
			value.TryGetValue(markId, out var value2);
			return value2;
		}
		return null;
	}

	public Dictionary<int, MarkItem>? GetMarkItemsByType(EMarkType markType, bool withCrossMap = true)
	{
		MarkItems.TryGetValue(markType, out Dictionary<int, MarkItem> value);
		if ((value == null || value.Count <= 0) & withCrossMap)
		{
			return GetDifferMapMarkItemsByType(markType);
		}
		return value;
	}

	public Dictionary<int, MarkItem>? GetDifferMapMarkItemsByType(EMarkType markType)
	{
		DiffMapMarkItems.TryGetValue(markType, out Dictionary<int, MarkItem> value);
		return value;
	}

	public Dictionary<EMarkType, Dictionary<int, MarkItem>> GetAllMarkItems()
	{
		return MarkItems;
	}

	public Dictionary<EMarkType, Dictionary<int, MarkItem>> GetAllDiffMapMarkItems()
	{
		return DiffMapMarkItems;
	}

	public List<MarkItem> GetMarkItemsByClickPosition(Vector position, int cellRadius = 1)
	{
		HashSet<int> aroundIndexByCellRadius = MapUtil.GetAroundIndexByCellRadius(MapUtil.ConvertWorldPositionToIndex(MapUtil.UiPosition2WorldPosition(position)), cellRadius);
		List<MarkItem> list = new List<MarkItem>();
		foreach (int item in aroundIndexByCellRadius)
		{
			if (MarkItemInGrid.TryGetValue(item, out HashSet<MarkItem> value))
			{
				list.AddRange(value);
			}
		}
		return list;
	}

	public void UpdateNearbyMarkItem(Vector center, Action<MarkItem> updateFunction, Action<MarkItem> onExitFunction)
	{
		MapMarkPreemptiveFrameQueue.Flush();
		HashSet<int> updateAroundIndex = MapUtil.GetUpdateAroundIndex(MapUtil.ConvertWorldPositionToIndex(center));
		CurrentUpdateSet.Clear();
		foreach (int item in updateAroundIndex)
		{
			if (MarkItemInGrid.TryGetValue(item, out HashSet<MarkItem> value))
			{
				CurrentUpdateSet.UnionWith(value);
			}
		}
		foreach (EMarkType item2 in MarkDefine.PermanentUpdateTypeSet)
		{
			Dictionary<int, MarkItem> markItemsByType = GetMarkItemsByType(item2);
			if (markItemsByType != null)
			{
				CurrentUpdateSet.UnionWith(markItemsByType.Values);
			}
		}
		CollectDarkTideTrackedInMiniMap();
		CurrentUpdateSet.UnionWith(MarkItemTracking);
		TempDeleteList.Clear();
		foreach (MarkItem item3 in LastUpdateSet)
		{
			if (!CurrentUpdateSet.Contains(item3) && !item3.IsDestroy)
			{
				TempDeleteList.Add(item3);
			}
		}
		foreach (MarkItem trackDeleteItem in TrackDeleteItems)
		{
			if (!CurrentUpdateSet.Contains(trackDeleteItem) && !LastUpdateSet.Contains(trackDeleteItem) && !trackDeleteItem.IsDestroy)
			{
				TempDeleteList.Add(trackDeleteItem);
			}
		}
		TrackDeleteItems.Clear();
		LastUpdateSet.Clear();
		LastUpdateSet.UnionWith(CurrentUpdateSet);
		foreach (MarkItem tempDelete in TempDeleteList)
		{
			onExitFunction(tempDelete);
		}
		foreach (MarkItem item4 in CurrentUpdateSet)
		{
			updateFunction(item4);
		}
	}

	private void CollectDarkTideTrackedInMiniMap()
	{
		EMarkType[] array = new EMarkType[2]
		{
			EMarkType.DarkTidePing,
			EMarkType.DarkTideBuilding
		};
		foreach (EMarkType markType in array)
		{
			Dictionary<int, MarkItem> markItemsByType = GetMarkItemsByType(markType);
			if (markItemsByType == null)
			{
				continue;
			}
			foreach (MarkItem value in markItemsByType.Values)
			{
				if (value.IsTracked)
				{
					CurrentUpdateSet.Add(value);
				}
			}
		}
	}

	public List<(MarkItem, double)> FindNearbyMarkItems(MarkItem markItem, float searchRadius, TFilterMarkFunction? filterFunction = null)
	{
		MapMarkPreemptiveFrameQueue.Flush();
		HashSet<int> queryNearestIndexSet = MapUtil.GetQueryNearestIndexSet(markItem.WorldPosition, searchRadius);
		List<(MarkItem, double)> list = new List<(MarkItem, double)>();
		float num = searchRadius * searchRadius;
		foreach (int item in queryNearestIndexSet)
		{
			if (!MarkItemInGrid.TryGetValue(item, out HashSet<MarkItem> value))
			{
				continue;
			}
			foreach (MarkItem item2 in value)
			{
				if (filterFunction == null || filterFunction(item2))
				{
					double num2;
					if ((markItem.MarkType == EMarkType.Custom || markItem.MarkType == EMarkType.EnrichmentArea) && MathUtils.Instance.IsNearlyZero(markItem.WorldPosition.Z, (double?)null))
					{
						Vector2D val = Vector2D.Create(item2.WorldPosition.X, item2.WorldPosition.Y);
						Vector2D val2 = Vector2D.Create(markItem.WorldPosition.X, markItem.WorldPosition.Y);
						num2 = Vector2D.DistSquared(val, val2);
					}
					else
					{
						num2 = Vector.DistSquared(item2.WorldPosition, markItem.WorldPosition);
					}
					if (num2 <= (double)num)
					{
						list.Add((item2, num2));
					}
				}
			}
		}
		if (list.Count > 0)
		{
			list.Sort(((MarkItem, double) a, (MarkItem, double) b) => a.Item2.CompareTo(b.Item2));
		}
		return list;
	}

	public void RemoveDynamicMark(EMarkType markType, int markId)
	{
		MarkItem markItem = GetMarkItem(markType, markId);
		if (markItem != null)
		{
			TrackMapMark(markType, markItem.MarkId, isTrack: false);
			RemoveMarkItem(markType, markId)?.Destroy();
		}
	}

	public void TrackMapMark(EMarkType markType, int markId, bool isTrack, bool forceTrack = false)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		ITrackData trackData = TrackModel.Instance.GetTrackData(ETrackSource.MapMark, markId);
		MarkItem markItem = GetMarkItem(markType, markId);
		if (markItem == null && trackData == null)
		{
			return;
		}
		ETrackSource type = ETrackSource.None;
		if (trackData != null)
		{
			type = trackData.TrackSource;
			trackData.IconPath = markItem?.IconPath ?? trackData.IconPath;
		}
		if (markItem != null)
		{
			type = markItem.TrackSource;
		}
		bool flag = TrackModel.Instance.IsTracking(type, markId);
		if (!forceTrack && flag == isTrack)
		{
			if (markItem != null)
			{
				EventSystem.Instance.Emit(EEventName.OnMarkItemTrackStateChange, markItem);
			}
			return;
		}
		if (isTrack)
		{
			if (markItem == null)
			{
				return;
			}
			IMarkConfig markConfig = markItem.Config;
			if (markItem.MarkType == EMarkType.HonamiScanItem)
			{
				HonamiScanItemMarkItem honamiScanItemMarkItem = markItem as HonamiScanItemMarkItem;
				Nullable configMark = MapConfig.Instance.GetConfigMark(honamiScanItemMarkItem.ConfigId);
				markConfig = (configMark.HasValue ? new MapMarkConfig(configMark.Value) : null);
			}
			TrackController.Instance.StartTrack(new TrackData
			{
				TrackSource = markItem.TrackSource,
				Id = markId,
				MarkType = markType,
				IconPath = markItem.IconPath,
				TrackTarget = markItem.TrackTarget,
				TrackInstanceId = markItem.RelativeInstanceDungeonId,
				TrackHudEnable = (markConfig != null && markConfig.TrackHudEnable == 1),
				TrackAutoCancelDistance = markConfig?.TrackAutoCancelDistance
			});
			MarkItemTracking.Add(markItem);
		}
		else
		{
			TrackController.Instance.EndTrack(type, markId);
			if (markItem == null)
			{
				return;
			}
			TrackDeleteItems.Add(markItem);
			MarkItemTracking.Remove(markItem);
		}
		EventSystem.Instance.Emit(EEventName.OnMarkItemTrackStateChange, markItem);
	}

	public void TrackMark(ITrackData trackData)
	{
		MarkItem markItem = GetMarkItem(trackData.MarkType.GetValueOrDefault(), trackData.Id);
		if (markItem != null && !markItem.IsTracked)
		{
			markItem.LogicUpdate(GeneralLogicTreeUtil.Instance.GetPlayerLocation());
		}
		if (markItem?.View != null || (markItem != null && markItem.IsTracked))
		{
			MarkItemTracking.Add(markItem);
		}
	}

	public void UnTrackMark(ITrackData trackData)
	{
		MarkItem markItem = GetMarkItem(trackData.MarkType.GetValueOrDefault(), trackData.Id);
		if (markItem != null)
		{
			MarkItemTracking.Remove(markItem);
			TrackDeleteItems.Add(markItem);
		}
	}

	public void ClearTrackMark()
	{
		foreach (MarkItem item in MarkItemTracking)
		{
			if (item.View != null)
			{
				TrackDeleteItems.Add(item);
			}
		}
		MarkItemTracking.Clear();
	}

	public List<MarkItem> GetTrackMenuMarkList()
	{
		List<MarkItem> list = new List<MarkItem>();
		Dictionary<int, MarkItem> markItemsByType = GetMarkItemsByType(EMarkType.OtherPlayers, withCrossMap: false);
		if (markItemsByType != null)
		{
			list.AddRange(markItemsByType.Values);
		}
		Dictionary<int, MarkItem> markItemsByType2 = GetMarkItemsByType(EMarkType.Quest, withCrossMap: false);
		if (markItemsByType2 != null)
		{
			foreach (MarkItem value in markItemsByType2.Values)
			{
				if (value.IsTracked)
				{
					list.Add(value);
				}
			}
		}
		foreach (MarkItem item in MarkItemTracking)
		{
			if (item.IsTracked && !item.IsInConsistentDistrict())
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<MarkItem> GetNavigateMarkList()
	{
		List<MarkItem> list = new List<MarkItem>();
		int currentWorldMapConfigId = WorldMapModel.Instance.CurrentWorldMapConfigId;
		Dictionary<int, MarkItem> markItemsByType = GetMarkItemsByType(EMarkType.OtherPlayers, withCrossMap: false);
		if (markItemsByType != null)
		{
			foreach (MarkItem value in markItemsByType.Values)
			{
				if (currentWorldMapConfigId == MapModel.Instance.GetDungeonLocateWorldMapId(value.InstanceDungeonOrMapConfigId))
				{
					list.Add(value);
				}
			}
		}
		Dictionary<int, MarkItem> differMapMarkItemsByType = GetDifferMapMarkItemsByType(EMarkType.OtherPlayers);
		if (differMapMarkItemsByType != null)
		{
			foreach (MarkItem value2 in differMapMarkItemsByType.Values)
			{
				int? dungeonLocateWorldMapId = MapModel.Instance.GetDungeonLocateWorldMapId(value2.InstanceDungeonOrMapConfigId);
				if (WorldMapConfig.Instance.IsMapInWorld(dungeonLocateWorldMapId ?? value2.MapId))
				{
					list.Add(value2);
				}
			}
		}
		Quest? curTrackedQuest = QuestNewModel.Instance.GetCurTrackedQuest();
		int valueOrDefault = (curTrackedQuest?.GetCurrentActiveChildQuestNode()?.NodeId).GetValueOrDefault();
		int valueOrDefault2 = (curTrackedQuest?.GetDefaultMark(valueOrDefault)).GetValueOrDefault();
		MarkItem markItem = GetMarkItem(EMarkType.Quest, valueOrDefault2);
		if (markItem is TaskMarkItem taskMarkItem && taskMarkItem.IsBtTypeQuest())
		{
			list.Add(markItem);
		}
		return list;
	}

	public void AddCreateMarkTask(bool inMap, EMarkType markType, int markId, TPreemptiveExecuteMethod executeMethod)
	{
		int priority = ((!inMap) ? 1 : 0);
		MapMarkPreemptiveFrameTask task = new MapMarkPreemptiveFrameTask
		{
			Priority = priority,
			MarkType = markType,
			MarkId = markId,
			Execute = executeMethod
		};
		MapMarkPreemptiveFrameQueue.AddTask(task);
	}

	public List<(MarkItem, double)> FindNearbyMarkItemsByPosition(Vector position, float searchRadius, Func<MarkItem, bool>? filterFunction = null)
	{
		MapMarkPreemptiveFrameQueue.Flush();
		HashSet<int> queryNearestIndexSet = MapUtil.GetQueryNearestIndexSet(position, searchRadius);
		List<(MarkItem, double)> list = new List<(MarkItem, double)>();
		double num = (double)searchRadius * (double)searchRadius;
		foreach (int item in queryNearestIndexSet)
		{
			if (!MarkItemInGrid.TryGetValue(item, out HashSet<MarkItem> value))
			{
				continue;
			}
			foreach (MarkItem item2 in value)
			{
				if (filterFunction == null || filterFunction(item2))
				{
					double num2 = Vector.DistSquared(item2.WorldPosition, position);
					if (num2 <= num)
					{
						list.Add((item2, num2));
					}
				}
			}
		}
		if (list.Count > 0)
		{
			list.Sort(((MarkItem, double) a, (MarkItem, double) b) => a.Item2.CompareTo(b.Item2));
		}
		return list;
	}
}
