using System;
using System.Collections.Generic;

public class TaskGraphVisualizer
{
	private readonly Dictionary<string, GraphNodeInfo> Graph = new Dictionary<string, GraphNodeInfo>();

	private List<List<string>> Levels = new List<List<string>>();

	private readonly Dictionary<string, NodePosition> NodePositions = new Dictionary<string, NodePosition>();

	private readonly List<(string, string)> Dependencies;

	public TaskGraphVisualizer(List<(string, string)> dependencies)
	{
		Dependencies = dependencies;
		if (Dependencies.Count == 0)
		{
			throw new Exception("依赖列表不能为空");
		}
	}

	private void BuildGraph()
	{
		foreach (var (text, text2) in Dependencies)
		{
			if (!Graph.ContainsKey(text))
			{
				Graph[text] = new GraphNodeInfo();
			}
			if (!Graph.ContainsKey(text2))
			{
				Graph[text2] = new GraphNodeInfo();
			}
			GraphNodeInfo graphNodeInfo = Graph[text];
			if (!graphNodeInfo.Children.Contains(text2))
			{
				graphNodeInfo.Children.Add(text2);
			}
			GraphNodeInfo graphNodeInfo2 = Graph[text2];
			if (!graphNodeInfo2.Parents.Contains(text))
			{
				graphNodeInfo2.Parents.Add(text);
			}
		}
	}

	private void CalculateLevels()
	{
		Dictionary<string, int> nodeLevels = new Dictionary<string, int>();
		foreach (KeyValuePair<string, GraphNodeInfo> item in Graph)
		{
			if (!nodeLevels.ContainsKey(item.Key))
			{
				Dfs(item.Key);
			}
		}
		int num = -1;
		foreach (int value in nodeLevels.Values)
		{
			if (value > num)
			{
				num = value;
			}
		}
		Levels = new List<List<string>>();
		for (int i = 0; i <= num; i++)
		{
			Levels.Add(new List<string>());
		}
		foreach (KeyValuePair<string, int> item2 in nodeLevels)
		{
			Levels[item2.Value].Add(item2.Key);
		}
		List<List<string>> list = new List<List<string>>();
		for (int num2 = Levels.Count - 1; num2 >= 0; num2--)
		{
			if (Levels[num2].Count > 0)
			{
				list.Add(Levels[num2]);
			}
		}
		Levels = list;
		int Dfs(string node)
		{
			if (nodeLevels.ContainsKey(node))
			{
				return nodeLevels[node];
			}
			int num3 = -1;
			foreach (string parent in Graph[node].Parents)
			{
				num3 = Math.Max(num3, Dfs(parent));
			}
			int num4 = num3 + 1;
			nodeLevels[node] = num4;
			return num4;
		}
	}

	private void CalculateLayout()
	{
		List<int> list = new List<int>();
		foreach (List<string> level in Levels)
		{
			int num = 0;
			foreach (string item in level)
			{
				num += item.Length + 4;
			}
			list.Add(num);
		}
		int num2 = 10;
		foreach (int item2 in list)
		{
			if (item2 > num2)
			{
				num2 = item2;
			}
		}
		for (int i = 0; i < Levels.Count; i++)
		{
			List<string> list2 = Levels[i];
			int num3 = 0;
			foreach (string item3 in list2)
			{
				num3 += item3.Length + 4;
			}
			int val = (num2 - num3) / 2;
			val = Math.Max(val, 0);
			foreach (string item4 in list2)
			{
				int length = item4.Length;
				NodePositions[item4] = new NodePosition
				{
					X = val + (int)Math.Ceiling((double)length / 2.0),
					Y = i * 3,
					Width = length
				};
				val += length + 4;
			}
		}
	}

	private string[][] GenerateGrid()
	{
		int num = Levels.Count * 3 + 2;
		int num2 = 10;
		foreach (List<string> level in Levels)
		{
			foreach (string item in level)
			{
				int num3 = NodePositions[item].X + (int)Math.Ceiling((double)item.Length / 2.0) + 2;
				if (num3 > num2)
				{
					num2 = num3;
				}
			}
		}
		string[][] array = new string[num][];
		for (int i = 0; i < num; i++)
		{
			array[i] = new string[num2];
			for (int j = 0; j < num2; j++)
			{
				array[i][j] = " ";
			}
		}
		return array;
	}

	private void DrawNodes(string[][] grid)
	{
		foreach (KeyValuePair<string, NodePosition> nodePosition in NodePositions)
		{
			string key = nodePosition.Key;
			NodePosition value = nodePosition.Value;
			int num = value.X - value.Width / 2;
			for (int i = 0; i < key.Length; i++)
			{
				int num2 = num + i;
				if (num2 >= 0 && num2 < grid[0].Length)
				{
					grid[value.Y][num2] = key[i].ToString();
				}
			}
		}
	}

	private void DrawEdges(string[][] grid)
	{
		foreach (var dependency in Dependencies)
		{
			string item = dependency.Item1;
			string item2 = dependency.Item2;
			NodePosition nodePosition = NodePositions[item];
			NodePosition nodePosition2 = NodePositions[item2];
			int num = Math.Min(nodePosition.Y + 1, grid.Length - 1);
			int num2 = Math.Min(nodePosition2.Y - 1, grid.Length - 1);
			for (int i = num; i <= num2; i++)
			{
				if (nodePosition.X >= 0 && nodePosition.X < grid[0].Length)
				{
					grid[i][nodePosition.X] = ((grid[i][nodePosition.X] == " ") ? "│" : "║");
				}
			}
			int num3 = nodePosition.Y + 1;
			if (num3 < grid.Length)
			{
				int num4 = Math.Min(nodePosition.X, nodePosition2.X);
				int num5 = Math.Max(nodePosition.X, nodePosition2.X);
				for (int j = num4; j <= num5; j++)
				{
					if (j >= 0 && j < grid[0].Length)
					{
						ref string reference = ref grid[num3][j];
						string text;
						if (j == nodePosition.X)
						{
							text = "┬";
						}
						else
						{
							text = ((j == nodePosition2.X) ? "┐" : "─");
						}
						reference = text;
					}
				}
			}
			if (nodePosition2.Y - 1 >= 0 && nodePosition2.X < grid[0].Length)
			{
				grid[nodePosition2.Y - 1][nodePosition2.X] = "┘";
			}
		}
	}

	public string Visualize()
	{
		BuildGraph();
		CalculateLevels();
		CalculateLayout();
		string[][] array = GenerateGrid();
		DrawEdges(array);
		DrawNodes(array);
		string text = "\n";
		string[][] array2 = array;
		foreach (string[] value in array2)
		{
			string text2 = string.Join("", value);
			text2 = text2.Replace("┬─┐", "┬─┬");
			text2 = text2.Replace("┘", " ");
			text2 = text2.TrimEnd();
			text = text + text2 + "\n";
		}
		return text;
	}
}
