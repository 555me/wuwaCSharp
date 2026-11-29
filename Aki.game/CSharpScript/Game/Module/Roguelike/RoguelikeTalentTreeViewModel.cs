using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeTalentTreeViewModel
{
	public int SeasonId;

	public int MaxRow;

	public Dictionary<int, List<RoguelikeTalentTreeNodeData>> NodeRowMap = new Dictionary<int, List<RoguelikeTalentTreeNodeData>>();

	public Dictionary<int, RoguelikeTalentTreeNodeData> NodeIdMap = new Dictionary<int, RoguelikeTalentTreeNodeData>();

	public List<RoguelikeTalentTreeNodeRowData> RowDataList = new List<RoguelikeTalentTreeNodeRowData>();

	public Dictionary<int, RoguelikeTalentTreeNodeRowData> RowDataMap = new Dictionary<int, RoguelikeTalentTreeNodeRowData>();

	public List<Dictionary<int, bool>> LineActiveMap = new List<Dictionary<int, bool>>();

	public RoguelikeTalentTreeNodeData? CurSelectNode;

	public Action<bool, RoguelikeTalentTreeNodeData> OnClickNode;

	public void Init(int seasonId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		SeasonId = seasonId;
		List<RogueTalentTree> list = ConfigCommon.ToList<RogueTalentTree>(RoguelikeConfig.Instance.GetRogueTalentTreeConfig());
		if (list == null)
		{
			return;
		}
		List<RogueTalentTree> list2 = new List<RogueTalentTree>();
		foreach (RogueTalentTree item in list)
		{
			RogueTalentTree current = item;
			if (current.SeasonId == seasonId)
			{
				list2.Add(current);
			}
		}
		list = list2;
		foreach (RogueTalentTree item2 in list)
		{
			RogueTalentTree current2 = item2;
			RoguelikeTalentTreeNodeData roguelikeTalentTreeNodeData = new RoguelikeTalentTreeNodeData(current2.Id);
			if (!NodeRowMap.TryGetValue(roguelikeTalentTreeNodeData.Row, out List<RoguelikeTalentTreeNodeData> value))
			{
				value = new List<RoguelikeTalentTreeNodeData>();
			}
			value.Add(roguelikeTalentTreeNodeData);
			NodeRowMap[roguelikeTalentTreeNodeData.Row] = value;
			NodeIdMap[roguelikeTalentTreeNodeData.Id] = roguelikeTalentTreeNodeData;
			MaxRow = Math.Max(MaxRow, roguelikeTalentTreeNodeData.Row);
		}
		RefreshLineTypeMap();
		foreach (var (row, list4) in NodeRowMap)
		{
			list4.Sort((RoguelikeTalentTreeNodeData a, RoguelikeTalentTreeNodeData b) => a.Index - b.Index);
			RowDataList.Add(new RoguelikeTalentTreeNodeRowData(row, list4));
		}
		RowDataList.Sort((RoguelikeTalentTreeNodeRowData a, RoguelikeTalentTreeNodeRowData b) => a.Row - b.Row);
	}

	private List<RoguelikeTalentTreeNodeData> GetPostNodesByNodeData(RoguelikeTalentTreeNodeData node)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		List<RoguelikeTalentTreeNodeData> list = new List<RoguelikeTalentTreeNodeData>();
		RogueTalentTree config = node.Config;
		foreach (int item in config.PostIdIter())
		{
			if (NodeIdMap.TryGetValue(item, out RoguelikeTalentTreeNodeData value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public RoguelikeTalentTreeNodeData GetDefaultSelectNode()
	{
		RoguelikeTalentTreeNodeData roguelikeTalentTreeNodeData = null;
		RoguelikeTalentTreeNodeData roguelikeTalentTreeNodeData2 = null;
		List<RoguelikeTalentTreeNodeData> list = NodeRowMap[MaxRow];
		RoguelikeTalentTreeNodeData roguelikeTalentTreeNodeData3 = list[list.Count - 1];
		for (int i = 1; i <= MaxRow; i++)
		{
			if (!NodeRowMap.TryGetValue(i, out List<RoguelikeTalentTreeNodeData> value))
			{
				value = new List<RoguelikeTalentTreeNodeData>();
			}
			foreach (RoguelikeTalentTreeNodeData item in value)
			{
				if (item.State != ETalentTreeNodeState.Active)
				{
					if (item.CanAfford() && item.State == ETalentTreeNodeState.Unlock)
					{
						roguelikeTalentTreeNodeData = item;
					}
					if ((item.State == ETalentTreeNodeState.Lock || !item.CanAfford()) && roguelikeTalentTreeNodeData2 == null)
					{
						roguelikeTalentTreeNodeData2 = item;
					}
				}
			}
		}
		return roguelikeTalentTreeNodeData ?? roguelikeTalentTreeNodeData2 ?? roguelikeTalentTreeNodeData3;
	}

	public bool IsDotVisible(int row, int index)
	{
		if (NodeRowMap.TryGetValue(row, out List<RoguelikeTalentTreeNodeData> value))
		{
			foreach (RoguelikeTalentTreeNodeData item in value)
			{
				if (item.Index == index)
				{
					return true;
				}
			}
		}
		if (NodeRowMap.TryGetValue(row + 1, out List<RoguelikeTalentTreeNodeData> value2))
		{
			foreach (RoguelikeTalentTreeNodeData item2 in value2)
			{
				if (item2.Index == index)
				{
					return true;
				}
			}
		}
		return false;
	}

	private List<Tuple<int, int>> GetPath(RoguelikeTalentTreeNodeData from, RoguelikeTalentTreeNodeData to)
	{
		List<Tuple<int, int>> list = new List<Tuple<int, int>>();
		for (int i = from.Row + 1; i < to.Row; i++)
		{
			list.Add(Tuple.Create(i, to.Index + 6));
		}
		list.Add(Tuple.Create(from.Row, from.Index + 12));
		list.Add(Tuple.Create(to.Row, to.Index));
		int num = Math.Max(from.Index, to.Index);
		for (int j = Math.Min(from.Index, to.Index); j < num; j++)
		{
			list.Add(Tuple.Create(from.Row, j + 18));
		}
		return list;
	}

	private bool GetPathActive(RoguelikeTalentTreeNodeData from, RoguelikeTalentTreeNodeData to)
	{
		if (from.State == ETalentTreeNodeState.Active && to.State == ETalentTreeNodeState.Active)
		{
			return true;
		}
		return false;
	}

	public void RefreshLineTypeMap()
	{
		foreach (Dictionary<int, bool> item in LineActiveMap)
		{
			item.Clear();
		}
		foreach (int key in NodeRowMap.Keys)
		{
			if (!NodeRowMap.TryGetValue(key, out List<RoguelikeTalentTreeNodeData> value))
			{
				continue;
			}
			foreach (RoguelikeTalentTreeNodeData item2 in value)
			{
				foreach (RoguelikeTalentTreeNodeData postNodesByNodeDatum in GetPostNodesByNodeData(item2))
				{
					List<Tuple<int, int>> path = GetPath(item2, postNodesByNodeDatum);
					bool pathActive = GetPathActive(item2, postNodesByNodeDatum);
					foreach (Tuple<int, int> item3 in path)
					{
						while (LineActiveMap.Count <= item3.Item1)
						{
							LineActiveMap.Add(new Dictionary<int, bool>());
						}
						Dictionary<int, bool> dictionary = LineActiveMap[item3.Item1];
						if (!dictionary.ContainsKey(item3.Item2) || !dictionary[item3.Item2])
						{
							dictionary[item3.Item2] = pathActive;
						}
					}
				}
			}
		}
	}

	public void SelectNode(RoguelikeTalentTreeNodeData node)
	{
		if (node != null && (CurSelectNode == null || CurSelectNode.Id != node.Id))
		{
			CurSelectNode = node;
		}
	}
}
