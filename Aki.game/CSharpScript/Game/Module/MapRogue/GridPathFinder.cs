using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.MapRogue;

public class GridPathFinder
{
	private readonly Grids GridsInternal;

	private List<Node> ClosedList = new List<Node>();

	private List<Node> OpenList = new List<Node>();

	private readonly bool IncludeStartNode;

	private readonly bool IncludeEndNode;

	private readonly EHeuristicFunction Heuristic;

	public GridPathFinder(IGridsConstructor gridConstructor, bool includeStartNode = true, bool includeEndNode = true, EHeuristicFunction heuristic = EHeuristicFunction.Manhattan)
	{
		IncludeStartNode = includeStartNode;
		IncludeEndNode = includeEndNode;
		Heuristic = heuristic;
		GridsInternal = new Grids(gridConstructor);
	}

	public List<int> FindPath(IPos startPosition, IPos endPosition)
	{
		ClosedList = new List<Node>();
		OpenList = new List<Node>();
		GridsInternal.ResetGrids();
		Node nodeAt = GridsInternal.GetNodeAt(startPosition);
		Node nodeAt2 = GridsInternal.GetNodeAt(endPosition);
		if (!GridsInternal.IsWalkableAt(endPosition) || !GridsInternal.IsWalkableAt(startPosition))
		{
			return new List<int>();
		}
		nodeAt.IsOnOpenList = true;
		OpenList.Add(nodeAt);
		for (int i = 0; i < GridsInternal.Height; i++)
		{
			for (int j = 0; j < GridsInternal.Width; j++)
			{
				Node nodeAt3 = GridsInternal.GetNodeAt(new Pos
				{
					X = j,
					Y = i
				});
				if (!nodeAt3.IsWalkable)
				{
					nodeAt3.SetValueToZero();
					nodeAt3.IsOnClosedList = true;
					ClosedList.Add(nodeAt3);
				}
				else
				{
					nodeAt3.SetH(GridPathFinderDefine.CalculateHeuristic(Heuristic, nodeAt3.Position, nodeAt2.Position));
				}
			}
		}
		long num = 0L;
		while (OpenList.Count != 0)
		{
			int index = 0;
			Node node = OpenList[0];
			for (int k = 0; k < OpenList.Count; k++)
			{
				Node node2 = OpenList[k];
				if (node2.F < node.F)
				{
					node = node2;
					index = k;
				}
			}
			node.IsOnOpenList = false;
			OpenList.RemoveAt(index);
			node.IsOnClosedList = true;
			ClosedList.Add(node);
			if (node == nodeAt2)
			{
				return GridPathFinderDefine.BackTrace(nodeAt2, IncludeStartNode, IncludeEndNode);
			}
			foreach (Node surroundingNode in GridsInternal.GetSurroundingNodes(node.Position))
			{
				if (surroundingNode.IsOnClosedList)
				{
					continue;
				}
				int num2 = node.G + surroundingNode.Cost;
				if (!surroundingNode.IsOnOpenList || num2 < surroundingNode.G)
				{
					surroundingNode.SetG(num2);
					surroundingNode.ParentNode = node;
					if (!surroundingNode.IsOnOpenList)
					{
						surroundingNode.IsOnOpenList = true;
						OpenList.Add(surroundingNode);
					}
					else
					{
						surroundingNode.ParentNode = node;
					}
				}
			}
			num++;
			if (num > int.MaxValue)
			{
				Log.Instance.Error((ELogModule)40, (ELogAuthor)38, "[GridPathFinder] 寻路搜索次数过多中止", default(ReadOnlySpan<(string, object)>));
				break;
			}
		}
		return new List<int>();
	}

	public void UpdateGrid(IPathNode grid)
	{
		Node nodeByIndex = GridsInternal.GetNodeByIndex(grid.GridIndex);
		nodeByIndex.IsWalkable = grid.Walkable;
		nodeByIndex.Cost = grid.Cost;
	}
}
