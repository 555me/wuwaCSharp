using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.MapRogue;

public class Grids
{
	public int Width;

	public int Height;

	public List<List<Node>> GridNodes = new List<List<Node>>();

	public Grids(IGridsConstructor gridsData)
	{
		Width = gridsData.Width;
		Height = gridsData.Height;
		GridNodes = new List<List<Node>>();
		int num = 0;
		for (int i = 0; i < Height; i++)
		{
			List<Node> list = new List<Node>();
			for (int j = 0; j < Width; j++)
			{
				IPathNode pathNode = gridsData.Matrix[num];
				Node item = new Node(new NodeConstructor
				{
					GridId = num,
					Position = new Pos
					{
						X = j,
						Y = i
					},
					Cost = pathNode.Cost,
					Walkable = pathNode.Walkable
				});
				list.Add(item);
				num++;
			}
			GridNodes.Add(list);
		}
	}

	public Node GetNodeAt(IPos position)
	{
		return GridNodes[position.Y][position.X];
	}

	public Node GetNodeByIndex(int index)
	{
		int width = Width;
		int index2 = index % width;
		int index3 = (int)Math.Floor((double)index / (double)width);
		return GridNodes[index3][index2];
	}

	public bool IsWalkableAt(IPos position)
	{
		return GridNodes[position.Y][position.X].IsWalkable;
	}

	private bool IsOnTheGrid(IPos position)
	{
		if (position.X >= 0 && position.X < Width && position.Y >= 0)
		{
			return position.Y < Height;
		}
		return false;
	}

	public List<Node> GetSurroundingNodes(IPos currentPosition)
	{
		List<Node> list = new List<Node>();
		Pos pos = new Pos
		{
			X = currentPosition.X,
			Y = currentPosition.Y + 1
		};
		Pos pos2 = new Pos
		{
			X = currentPosition.X + 1,
			Y = currentPosition.Y
		};
		Pos pos3 = new Pos
		{
			X = currentPosition.X,
			Y = currentPosition.Y - 1
		};
		Pos pos4 = new Pos
		{
			X = currentPosition.X - 1,
			Y = currentPosition.Y
		};
		IPos[] array = new IPos[4] { pos, pos2, pos3, pos4 };
		foreach (IPos position in array)
		{
			if (IsOnTheGrid(position) && IsWalkableAt(position))
			{
				list.Add(GetNodeAt(position));
			}
		}
		return list;
	}

	public void ResetGrids()
	{
		foreach (List<Node> gridNode in GridNodes)
		{
			foreach (Node item in gridNode)
			{
				item.IsOnClosedList = false;
				item.IsOnOpenList = false;
				item.ParentNode = null;
				item.SetValueToZero();
			}
		}
	}
}
