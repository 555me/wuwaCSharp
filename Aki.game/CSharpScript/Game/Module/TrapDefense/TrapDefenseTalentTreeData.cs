using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseTalentTreeData
{
	private int ActivityId;

	public int MaxRow;

	public int RemainPoints;

	public int MaxPoints;

	public Dictionary<int, List<TrapDefenseTalentTreeNodeData>> NodeRowMap = new Dictionary<int, List<TrapDefenseTalentTreeNodeData>>();

	public Dictionary<int, TrapDefenseTalentTreeNodeData> NodeIdMap = new Dictionary<int, TrapDefenseTalentTreeNodeData>();

	public List<TrapDefenseTalentTreeRowData> RowDataList = new List<TrapDefenseTalentTreeRowData>();

	public List<Dictionary<int, ETrapDefenseTalentTreePathType>> LineTypeMap = new List<Dictionary<int, ETrapDefenseTalentTreePathType>>();

	public static TrapDefenseTalentTreeData Create(int activityId)
	{
		TrapDefenseTalentTreeData trapDefenseTalentTreeData = new TrapDefenseTalentTreeData();
		trapDefenseTalentTreeData.ActivityId = activityId;
		trapDefenseTalentTreeData.Init();
		return trapDefenseTalentTreeData;
	}

	public void SetRemainPoints(int points)
	{
		RemainPoints = points;
	}

	public void SetMaxPoints(int points)
	{
		MaxPoints = points;
	}

	private void Init()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		RowDataList = new List<TrapDefenseTalentTreeRowData>();
		IReadOnlyList<TrapDefenseTech> trapDefenseTalentTreeConfigByActivityId = TrapDefenseConfig.Instance.GetTrapDefenseTalentTreeConfigByActivityId(ActivityId);
		if (trapDefenseTalentTreeConfigByActivityId == null)
		{
			return;
		}
		foreach (TrapDefenseTech item in trapDefenseTalentTreeConfigByActivityId)
		{
			TrapDefenseTalentTreeNodeData trapDefenseTalentTreeNodeData = TrapDefenseTalentTreeNodeData.Create(item);
			if (!NodeRowMap.ContainsKey(trapDefenseTalentTreeNodeData.Row))
			{
				NodeRowMap[trapDefenseTalentTreeNodeData.Row] = new List<TrapDefenseTalentTreeNodeData>();
			}
			NodeRowMap[trapDefenseTalentTreeNodeData.Row].Add(trapDefenseTalentTreeNodeData);
			NodeIdMap[trapDefenseTalentTreeNodeData.Id] = trapDefenseTalentTreeNodeData;
			MaxRow = Math.Max(MaxRow, trapDefenseTalentTreeNodeData.Row);
		}
		RefreshLineTypeMap();
		foreach (KeyValuePair<int, List<TrapDefenseTalentTreeNodeData>> item2 in NodeRowMap)
		{
			int key = item2.Key;
			List<TrapDefenseTalentTreeNodeData> value = item2.Value;
			value.Sort((TrapDefenseTalentTreeNodeData a, TrapDefenseTalentTreeNodeData b) => a.Index.CompareTo(b.Index));
			RowDataList.Add(TrapDefenseTalentTreeRowData.Create(key, value));
		}
		RowDataList.Sort((TrapDefenseTalentTreeRowData a, TrapDefenseTalentTreeRowData b) => a.Row.CompareTo(b.Row));
	}

	public List<TrapDefenseTalentTreeNodeData> GetNodeDataListByRow(int row)
	{
		if (NodeRowMap.ContainsKey(row))
		{
			return NodeRowMap[row];
		}
		return new List<TrapDefenseTalentTreeNodeData>();
	}

	public bool CanNodeUnlock(TrapDefenseTalentTreeNodeData node)
	{
		if (node.IsUnlock)
		{
			return false;
		}
		List<TrapDefenseTalentTreeNodeData> preNodesByNodeData = GetPreNodesByNodeData(node);
		if (preNodesByNodeData.Count == 0)
		{
			return true;
		}
		foreach (TrapDefenseTalentTreeNodeData item in preNodesByNodeData)
		{
			if (!item.IsUnlock)
			{
				return false;
			}
		}
		return true;
	}

	public bool CanNodeAfford(TrapDefenseTalentTreeNodeData node)
	{
		List<ICostData> costData = node.GetCostData();
		if (costData.Count == 0)
		{
			return true;
		}
		return costData[0].Count >= costData[0].Cost;
	}

	public bool HasAnyNodeCanUnlockAndAfford()
	{
		foreach (List<TrapDefenseTalentTreeNodeData> value in NodeRowMap.Values)
		{
			foreach (TrapDefenseTalentTreeNodeData item in value)
			{
				if (CanNodeUnlock(item) && CanNodeAfford(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public List<TrapDefenseTalentTreeNodeData> GetPreNodesByNodeData(TrapDefenseTalentTreeNodeData node)
	{
		List<TrapDefenseTalentTreeNodeData> list = new List<TrapDefenseTalentTreeNodeData>();
		foreach (int item in node.Config.PreNodeIter())
		{
			if (NodeIdMap.ContainsKey(item))
			{
				list.Add(NodeIdMap[item]);
			}
		}
		return list;
	}

	public TrapDefenseTalentTreeNodeData GetDefaultSelectNode()
	{
		TrapDefenseTalentTreeNodeData trapDefenseTalentTreeNodeData = null;
		TrapDefenseTalentTreeNodeData trapDefenseTalentTreeNodeData2 = null;
		List<TrapDefenseTalentTreeNodeData> list = NodeRowMap[MaxRow];
		TrapDefenseTalentTreeNodeData trapDefenseTalentTreeNodeData3 = list[list.Count - 1];
		for (int i = 1; i <= MaxRow; i++)
		{
			foreach (TrapDefenseTalentTreeNodeData item in GetNodeDataListByRow(i))
			{
				if (CanNodeUnlock(item) && CanNodeAfford(item) && trapDefenseTalentTreeNodeData == null)
				{
					trapDefenseTalentTreeNodeData = item;
				}
				if ((!CanNodeUnlock(item) || !CanNodeAfford(item)) && trapDefenseTalentTreeNodeData2 == null && !item.IsUnlock)
				{
					trapDefenseTalentTreeNodeData2 = item;
				}
			}
		}
		return trapDefenseTalentTreeNodeData ?? trapDefenseTalentTreeNodeData2 ?? trapDefenseTalentTreeNodeData3;
	}

	public TrapDefenseTalentTreeNodeData? GetDefaultSelectNodeByFuncType(ETrapDefenseTalentFuncType funcType)
	{
		TrapDefenseTalentTreeNodeData trapDefenseTalentTreeNodeData = null;
		TrapDefenseTalentTreeNodeData trapDefenseTalentTreeNodeData2 = null;
		TrapDefenseTalentTreeNodeData trapDefenseTalentTreeNodeData3 = null;
		for (int i = 1; i <= MaxRow; i++)
		{
			foreach (TrapDefenseTalentTreeNodeData item in GetNodeDataListByRow(i))
			{
				if (item.Config.FuncType == (int)funcType)
				{
					if (trapDefenseTalentTreeNodeData == null)
					{
						trapDefenseTalentTreeNodeData = item;
					}
					if (CanNodeUnlock(item) && CanNodeAfford(item) && trapDefenseTalentTreeNodeData2 == null)
					{
						trapDefenseTalentTreeNodeData2 = item;
					}
					if ((!CanNodeUnlock(item) || !CanNodeAfford(item)) && !item.IsUnlock && trapDefenseTalentTreeNodeData3 == null)
					{
						trapDefenseTalentTreeNodeData3 = item;
					}
				}
			}
		}
		return trapDefenseTalentTreeNodeData2 ?? trapDefenseTalentTreeNodeData3 ?? trapDefenseTalentTreeNodeData;
	}

	public bool IsDotVisible(int row, int index)
	{
		foreach (TrapDefenseTalentTreeNodeData item in GetNodeDataListByRow(row))
		{
			if (item.Index == index)
			{
				return true;
			}
		}
		foreach (TrapDefenseTalentTreeNodeData item2 in GetNodeDataListByRow(row + 1))
		{
			if (item2.Index == index)
			{
				return true;
			}
		}
		return false;
	}

	private List<Tuple<int, int>> GetPath(TrapDefenseTalentTreeNodeData from, TrapDefenseTalentTreeNodeData to)
	{
		List<Tuple<int, int>> list = new List<Tuple<int, int>>();
		for (int i = from.Row + 1; i < to.Row; i++)
		{
			list.Add(new Tuple<int, int>(i, to.Index + 6));
		}
		list.Add(new Tuple<int, int>(from.Row, from.Index + 12));
		list.Add(new Tuple<int, int>(to.Row, to.Index));
		int num = Math.Max(from.Index, to.Index);
		for (int j = Math.Min(from.Index, to.Index); j < num; j++)
		{
			list.Add(new Tuple<int, int>(from.Row, j + 18));
		}
		return list;
	}

	private ETrapDefenseTalentTreePathType GetPathType(TrapDefenseTalentTreeNodeData from, TrapDefenseTalentTreeNodeData to)
	{
		if (from.IsUnlock && to.IsUnlock)
		{
			return ETrapDefenseTalentTreePathType.Solid;
		}
		return ETrapDefenseTalentTreePathType.Dashed;
	}

	public void RefreshLineTypeMap()
	{
		foreach (Dictionary<int, ETrapDefenseTalentTreePathType> item in LineTypeMap)
		{
			item.Clear();
		}
		foreach (int key in NodeRowMap.Keys)
		{
			foreach (TrapDefenseTalentTreeNodeData item2 in GetNodeDataListByRow(key))
			{
				foreach (TrapDefenseTalentTreeNodeData preNodesByNodeDatum in GetPreNodesByNodeData(item2))
				{
					List<Tuple<int, int>> path = GetPath(preNodesByNodeDatum, item2);
					ETrapDefenseTalentTreePathType pathType = GetPathType(preNodesByNodeDatum, item2);
					foreach (Tuple<int, int> item3 in path)
					{
						while (LineTypeMap.Count <= item3.Item1)
						{
							LineTypeMap.Add(new Dictionary<int, ETrapDefenseTalentTreePathType>());
						}
						if (!LineTypeMap[item3.Item1].ContainsKey(item3.Item2) || LineTypeMap[item3.Item1][item3.Item2] != ETrapDefenseTalentTreePathType.Solid)
						{
							LineTypeMap[item3.Item1][item3.Item2] = pathType;
						}
					}
				}
			}
		}
	}
}
