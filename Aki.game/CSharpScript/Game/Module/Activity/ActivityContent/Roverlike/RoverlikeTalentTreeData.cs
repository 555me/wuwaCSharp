using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeTalentTreeData
{
	public int ActivityId;

	public int TalentPointItemId;

	public readonly Dictionary<int, RoverlikeTalentNodeData> NodeIdMap = new Dictionary<int, RoverlikeTalentNodeData>();

	public readonly List<RoverlikeTalentNodeData> NodeList = new List<RoverlikeTalentNodeData>();

	public List<List<RoverlikeTalentNodeData>> NodeColumnList = new List<List<RoverlikeTalentNodeData>>();

	public readonly Dictionary<int, int> ColumnIndexMap = new Dictionary<int, int>();

	public readonly Dictionary<int, int> LevelIdToHeadIdMap = new Dictionary<int, int>();

	public RoverlikeTalentNodeData? CurSelectNode;

	public Action<bool, RoverlikeTalentNodeData>? OnClickNode;

	public int MaxRow;

	public readonly Dictionary<int, List<RoverlikeTalentNodeData>> NodeRowMap = new Dictionary<int, List<RoverlikeTalentNodeData>>();

	public readonly List<RoverlikeTalentTreeNodeRowData> RowDataList = new List<RoverlikeTalentTreeNodeRowData>();

	public List<Dictionary<int, bool>?> LineActiveMap = new List<Dictionary<int, bool>>();

	private readonly HashSet<int> ActivatedTalentIdSet = new HashSet<int>();

	private readonly HashSet<int> UnlockedTalentIdSet = new HashSet<int>();

	private bool IsStructureBuilt;

	public static bool IsSameNode(RoverRogueTalentTree a, RoverRogueTalentTree b)
	{
		if (a.Row == b.Row)
		{
			return a.Column == b.Column;
		}
		return false;
	}

	private static int GetNodeKey(RoverRogueTalentTree config)
	{
		return config.Column * 10000 + config.Row;
	}

	public void PhraseEx(int activityId, int talentPointItemId, RoverRogueActivityData roverData)
	{
		ActivityId = activityId;
		TalentPointItemId = talentPointItemId;
		if (!IsStructureBuilt)
		{
			BuildStructure();
			IsStructureBuilt = true;
		}
		List<int> activeIds = ((roverData.ActiveTalentIdList != null) ? new List<int>((IEnumerable<int>)roverData.ActiveTalentIdList) : new List<int>());
		List<int> unlockIds = ((roverData.UnlockTalentIdList != null) ? new List<int>((IEnumerable<int>)roverData.UnlockTalentIdList) : new List<int>());
		UpdateTalentStateByServer(activeIds, unlockIds, needEmit: true);
	}

	private void BuildStructure()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		NodeIdMap.Clear();
		NodeList.Clear();
		NodeColumnList = new List<List<RoverlikeTalentNodeData>>();
		ColumnIndexMap.Clear();
		LevelIdToHeadIdMap.Clear();
		CurSelectNode = null;
		OnClickNode = null;
		IReadOnlyList<RoverRogueTalentTree> talentTreeConfigList = RoverlikeConfig.Instance.GetTalentTreeConfigList();
		if (talentTreeConfigList.Count == 0)
		{
			return;
		}
		Dictionary<int, List<RoverRogueTalentTree>> dictionary = new Dictionary<int, List<RoverRogueTalentTree>>();
		List<int> list = new List<int>();
		foreach (RoverRogueTalentTree item in talentTreeConfigList)
		{
			int nodeKey = GetNodeKey(item);
			if (!dictionary.TryGetValue(nodeKey, out var value))
			{
				value = (dictionary[nodeKey] = new List<RoverRogueTalentTree>());
				list.Add(nodeKey);
			}
			value.Add(item);
		}
		Dictionary<int, List<RoverlikeTalentNodeData>> dictionary2 = new Dictionary<int, List<RoverlikeTalentNodeData>>();
		foreach (int item2 in list)
		{
			List<RoverRogueTalentTree> list3 = dictionary[item2];
			list3.Sort((RoverRogueTalentTree a, RoverRogueTalentTree b) => (a.Consule != b.Consule) ? (a.Consule - b.Consule) : (a.Id - b.Id));
			RoverlikeTalentNodeData roverlikeTalentNodeData = new RoverlikeTalentNodeData(list3);
			Dictionary<int, RoverlikeTalentNodeData> nodeIdMap = NodeIdMap;
			RoverRogueTalentTree headConfig = roverlikeTalentNodeData.HeadConfig;
			nodeIdMap[headConfig.Id] = roverlikeTalentNodeData;
			NodeList.Add(roverlikeTalentNodeData);
			foreach (RoverRogueTalentTree item3 in list3)
			{
				RoverRogueTalentTree current3 = item3;
				Dictionary<int, int> levelIdToHeadIdMap = LevelIdToHeadIdMap;
				int id = current3.Id;
				headConfig = roverlikeTalentNodeData.HeadConfig;
				levelIdToHeadIdMap[id] = headConfig.Id;
			}
			headConfig = roverlikeTalentNodeData.HeadConfig;
			if (!dictionary2.TryGetValue(headConfig.Column, out var value2))
			{
				value2 = new List<RoverlikeTalentNodeData>();
				headConfig = roverlikeTalentNodeData.HeadConfig;
				dictionary2[headConfig.Column] = value2;
			}
			value2.Add(roverlikeTalentNodeData);
		}
		List<int> list4 = new List<int>(dictionary2.Keys);
		list4.Sort((int a, int b) => a - b);
		List<List<RoverlikeTalentNodeData>> list5 = new List<List<RoverlikeTalentNodeData>>(list4.Count);
		for (int num = 0; num < list4.Count; num++)
		{
			int key = list4[num];
			ColumnIndexMap[key] = num;
			List<RoverlikeTalentNodeData> list6 = dictionary2[key];
			list6.Sort((RoverlikeTalentNodeData a, RoverlikeTalentNodeData b) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				RoverRogueTalentTree headConfig2 = a.HeadConfig;
				int row = headConfig2.Row;
				headConfig2 = b.HeadConfig;
				return row - headConfig2.Row;
			});
			list5.Add(list6);
		}
		NodeColumnList = list5;
		NodeList.Sort((RoverlikeTalentNodeData a, RoverlikeTalentNodeData b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			RoverRogueTalentTree headConfig2 = a.HeadConfig;
			int column = headConfig2.Column;
			headConfig2 = b.HeadConfig;
			if (column != headConfig2.Column)
			{
				headConfig2 = a.HeadConfig;
				int column2 = headConfig2.Column;
				headConfig2 = b.HeadConfig;
				return column2 - headConfig2.Column;
			}
			headConfig2 = a.HeadConfig;
			int row = headConfig2.Row;
			headConfig2 = b.HeadConfig;
			return row - headConfig2.Row;
		});
		BuildRowStructure();
		RefreshLineActiveMap();
	}

	private void BuildRowStructure()
	{
		NodeRowMap.Clear();
		RowDataList.Clear();
		MaxRow = 0;
		foreach (RoverlikeTalentNodeData node in NodeList)
		{
			if (!NodeRowMap.TryGetValue(node.Row, out List<RoverlikeTalentNodeData> value))
			{
				value = new List<RoverlikeTalentNodeData>();
				NodeRowMap[node.Row] = value;
			}
			value.Add(node);
			MaxRow = Math.Max(MaxRow, node.Row);
		}
		foreach (KeyValuePair<int, List<RoverlikeTalentNodeData>> item in NodeRowMap)
		{
			int key = item.Key;
			List<RoverlikeTalentNodeData> value2 = item.Value;
			value2.Sort((RoverlikeTalentNodeData a, RoverlikeTalentNodeData b) => a.Index - b.Index);
			RowDataList.Add(new RoverlikeTalentTreeNodeRowData(key, value2));
		}
		RowDataList.Sort((RoverlikeTalentTreeNodeRowData a, RoverlikeTalentTreeNodeRowData b) => a.Row - b.Row);
	}

	public void Reset()
	{
		CurSelectNode = null;
		OnClickNode = null;
	}

	public int GetColumnIndex(int column)
	{
		if (!ColumnIndexMap.TryGetValue(column, out var value))
		{
			return -1;
		}
		return value;
	}

	public RoverlikeTalentNodeData? GetNodeData(int id)
	{
		if (!NodeIdMap.TryGetValue(id, out RoverlikeTalentNodeData value))
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)100, "获取RoverlikeTalentNodeData失败", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
			return null;
		}
		return value;
	}

	public RoverlikeTalentNodeData? GetDefaultSelectNode()
	{
		RoverlikeTalentNodeData roverlikeTalentNodeData = null;
		RoverlikeTalentNodeData roverlikeTalentNodeData2 = null;
		RoverlikeTalentNodeData roverlikeTalentNodeData3 = null;
		foreach (RoverlikeTalentNodeData node in NodeList)
		{
			if (node.IsMaxLevel)
			{
				continue;
			}
			if (!node.IsServerUnlocked)
			{
				if (IsCloserToTop(roverlikeTalentNodeData3, node))
				{
					roverlikeTalentNodeData3 = node;
				}
				continue;
			}
			if (IsDeeper(roverlikeTalentNodeData2, node))
			{
				roverlikeTalentNodeData2 = node;
			}
			if (IsTalentCanUnlock(node) && IsDeeper(roverlikeTalentNodeData, node))
			{
				roverlikeTalentNodeData = node;
			}
		}
		RoverlikeTalentNodeData roverlikeTalentNodeData4 = roverlikeTalentNodeData;
		if (roverlikeTalentNodeData4 == null)
		{
			roverlikeTalentNodeData4 = roverlikeTalentNodeData2;
			if (roverlikeTalentNodeData4 == null)
			{
				roverlikeTalentNodeData4 = roverlikeTalentNodeData3;
				if (roverlikeTalentNodeData4 == null)
				{
					if (NodeList.Count <= 0)
					{
						return null;
					}
					roverlikeTalentNodeData4 = NodeList[NodeList.Count - 1];
				}
			}
		}
		return roverlikeTalentNodeData4;
	}

	private bool IsDeeper(RoverlikeTalentNodeData? current, RoverlikeTalentNodeData candidate)
	{
		if (current == null)
		{
			return true;
		}
		if (candidate.Row == current.Row)
		{
			return candidate.Index < current.Index;
		}
		return candidate.Row > current.Row;
	}

	private bool IsCloserToTop(RoverlikeTalentNodeData? current, RoverlikeTalentNodeData candidate)
	{
		if (current == null)
		{
			return true;
		}
		if (candidate.Row == current.Row)
		{
			return candidate.Index < current.Index;
		}
		return candidate.Row < current.Row;
	}

	public void SelectNode(RoverlikeTalentNodeData node)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (node == null)
		{
			return;
		}
		if (CurSelectNode != null)
		{
			RoverRogueTalentTree headConfig = CurSelectNode.HeadConfig;
			int id = headConfig.Id;
			headConfig = node.HeadConfig;
			if (id == headConfig.Id)
			{
				return;
			}
		}
		CurSelectNode = node;
	}

	public int GetTalentCoinNum()
	{
		return RoverlikeModel.Instance.GetCurrency(TalentPointItemId);
	}

	public void UpdateTalentStateByServer(IReadOnlyList<int> activeIds, IReadOnlyList<int> unlockIds, bool needEmit = false)
	{
		MergeTalentIds(activeIds, unlockIds);
		RecomputeNodeStateFromCache();
		RefreshLineActiveMap();
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		}
	}

	public void UpdateUnlockTalentIds(IReadOnlyList<int> unlockIds, bool needEmit = true)
	{
		MergeTalentIds(new List<int>(), unlockIds);
		RecomputeNodeStateFromCache();
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		}
	}

	private void MergeTalentIds(IReadOnlyList<int> activeIds, IReadOnlyList<int> unlockIds)
	{
		foreach (int activeId in activeIds)
		{
			ActivatedTalentIdSet.Add(activeId);
			UnlockedTalentIdSet.Add(activeId);
		}
		foreach (int unlockId in unlockIds)
		{
			UnlockedTalentIdSet.Add(unlockId);
		}
	}

	private void RecomputeNodeStateFromCache()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		foreach (RoverlikeTalentNodeData value in NodeIdMap.Values)
		{
			int num = 0;
			bool flag = false;
			foreach (RoverRogueTalentTree levelConfig in value.LevelConfigs)
			{
				RoverRogueTalentTree current2 = levelConfig;
				if (ActivatedTalentIdSet.Contains(current2.Id))
				{
					num++;
				}
				if (UnlockedTalentIdSet.Contains(current2.Id))
				{
					flag = true;
				}
			}
			value.CurLevel = num;
			value.ActiveLevel = num;
			value.IsServerUnlocked = flag;
			value.IsFinishPreCondition = flag;
		}
	}

	public string GetTalentProgress()
	{
		int num = 0;
		foreach (RoverlikeTalentNodeData node in NodeList)
		{
			if (node.IsMaxLevel)
			{
				num++;
			}
		}
		return $"{num}/{NodeList.Count}";
	}

	public bool IsPreNodeAllUnlock(RoverlikeTalentNodeData node)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RoverRogueTalentTree headConfig = node.HeadConfig;
		for (int i = 0; i < headConfig.PostIdLength; i++)
		{
			int key = headConfig.PostId(i);
			if (NodeIdMap.TryGetValue(key, out RoverlikeTalentNodeData value) && !value.IsMaxLevel)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsTalentCanUnlock(RoverlikeTalentNodeData node)
	{
		if (node.IsMaxLevel)
		{
			return false;
		}
		if (!node.IsServerUnlocked)
		{
			return false;
		}
		return GetTalentCoinNum() >= node.NextLevelCost;
	}

	public bool IsTalentTreeHasRedDot()
	{
		foreach (RoverlikeTalentNodeData node in NodeList)
		{
			if (IsTalentCanUnlock(node))
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateTalentLevelByActivatedIds(IReadOnlyList<int> activatedLevelIds, bool needEmit = false)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		foreach (RoverlikeTalentNodeData value in NodeIdMap.Values)
		{
			value.CurLevel = 0;
		}
		HashSet<int> hashSet = new HashSet<int>(activatedLevelIds);
		foreach (RoverlikeTalentNodeData value2 in NodeIdMap.Values)
		{
			int num = 0;
			foreach (RoverRogueTalentTree levelConfig in value2.LevelConfigs)
			{
				RoverRogueTalentTree current2 = levelConfig;
				if (hashSet.Contains(current2.Id))
				{
					num++;
				}
			}
			value2.CurLevel = num;
		}
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		}
	}

	public bool LocalUnlockNextTalentLevel(int headTalentId)
	{
		if (!NodeIdMap.TryGetValue(headTalentId, out RoverlikeTalentNodeData value) || value.IsMaxLevel)
		{
			return false;
		}
		int nextLevelId = value.NextLevelId;
		if (nextLevelId > 0)
		{
			ActivatedTalentIdSet.Add(nextLevelId);
			UnlockedTalentIdSet.Add(nextLevelId);
		}
		value.CurLevel++;
		value.IsServerUnlocked = true;
		RefreshLineActiveMap();
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		return true;
	}

	private List<RoverlikeTalentNodeData> GetPreNodes(RoverlikeTalentNodeData node)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		List<RoverlikeTalentNodeData> list = new List<RoverlikeTalentNodeData>();
		RoverRogueTalentTree headConfig = node.HeadConfig;
		for (int i = 0; i < headConfig.PostIdLength; i++)
		{
			int num = headConfig.PostId(i);
			int key = (LevelIdToHeadIdMap.TryGetValue(num, out var value) ? value : num);
			if (NodeIdMap.TryGetValue(key, out RoverlikeTalentNodeData value2))
			{
				list.Add(value2);
			}
		}
		return list;
	}

	private List<(int Row, int Index)> GetPath(RoverlikeTalentNodeData from, RoverlikeTalentNodeData to)
	{
		List<(int, int)> list = new List<(int, int)>();
		for (int i = from.Row + 1; i < to.Row; i++)
		{
			list.Add((i, to.Index + 6));
		}
		list.Add((from.Row, from.Index + 12));
		list.Add((to.Row, to.Index));
		int num = Math.Max(from.Index, to.Index);
		for (int j = Math.Min(from.Index, to.Index); j < num; j++)
		{
			list.Add((from.Row, j + 18));
		}
		return list;
	}

	private bool GetPathActive(RoverlikeTalentNodeData a, RoverlikeTalentNodeData b)
	{
		if (a.IsMaxLevel)
		{
			return b.IsMaxLevel;
		}
		return false;
	}

	public void RefreshLineActiveMap()
	{
		foreach (Dictionary<int, bool> item in LineActiveMap)
		{
			item?.Clear();
		}
		foreach (RoverlikeTalentNodeData node in NodeList)
		{
			foreach (RoverlikeTalentNodeData preNode in GetPreNodes(node))
			{
				RoverlikeTalentNodeData roverlikeTalentNodeData = ((preNode.Row <= node.Row) ? preNode : node);
				RoverlikeTalentNodeData roverlikeTalentNodeData2 = ((preNode.Row <= node.Row) ? node : preNode);
				List<(int Row, int Index)> path = GetPath(roverlikeTalentNodeData, roverlikeTalentNodeData2);
				bool pathActive = GetPathActive(roverlikeTalentNodeData, roverlikeTalentNodeData2);
				foreach (var (num, key) in path)
				{
					EnsureLineActiveMapSize(num);
					List<Dictionary<int, bool>> lineActiveMap = LineActiveMap;
					int index = num;
					if (lineActiveMap[index] == null)
					{
						Dictionary<int, bool> dictionary = (lineActiveMap[index] = new Dictionary<int, bool>());
					}
					if (!(LineActiveMap[num].TryGetValue(key, out var value) & value))
					{
						LineActiveMap[num][key] = pathActive;
					}
				}
			}
		}
	}

	private void EnsureLineActiveMapSize(int row)
	{
		while (LineActiveMap.Count <= row)
		{
			LineActiveMap.Add(null);
		}
	}

	public bool IsDotVisible(int row, int index)
	{
		if (NodeRowMap.TryGetValue(row, out List<RoverlikeTalentNodeData> value))
		{
			foreach (RoverlikeTalentNodeData item in value)
			{
				if (item.Index == index)
				{
					return true;
				}
			}
		}
		if (NodeRowMap.TryGetValue(row + 1, out List<RoverlikeTalentNodeData> value2))
		{
			foreach (RoverlikeTalentNodeData item2 in value2)
			{
				if (item2.Index == index)
				{
					return true;
				}
			}
		}
		return false;
	}
}
