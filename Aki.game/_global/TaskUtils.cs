using System;
using System.Collections.Generic;

public static class TaskUtils
{
	public static List<string> GetNodesWithNoDependencies(Dictionary<string, IGraphNodeWithDependencies> graphDependencyMap)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, IGraphNodeWithDependencies> item in graphDependencyMap)
		{
			if (item.Value.DependsOn.Count == 0)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	private static Dictionary<string, HashSet<string>> GetNewDependsOnMap(Dictionary<string, IGraphNodeWithDependencies> graphDependencyMap)
	{
		Dictionary<string, HashSet<string>> dictionary = new Dictionary<string, HashSet<string>>();
		foreach (KeyValuePair<string, IGraphNodeWithDependencies> item in graphDependencyMap)
		{
			dictionary[item.Key] = new HashSet<string>(item.Value.DependsOn);
		}
		return dictionary;
	}

	private static List<string> TopologicalSort(Dictionary<string, IGraphNodeWithDependencies> graphDependencyMap, List<string> nodesWithNoDependencies)
	{
		List<string> list = new List<string>();
		Dictionary<string, HashSet<string>> newDependsOnMap = GetNewDependsOnMap(graphDependencyMap);
		List<string> list2 = new List<string>(nodesWithNoDependencies);
		while (list2.Count > 0)
		{
			string text = list2[list2.Count - 1];
			list2.RemoveAt(list2.Count - 1);
			list.Add(text);
			foreach (string item in graphDependencyMap[text].DependedOnBy)
			{
				HashSet<string> hashSet = newDependsOnMap[item];
				hashSet.Remove(text);
				if (hashSet.Count == 0)
				{
					list2.Add(item);
				}
			}
		}
		return list;
	}

	public static Dictionary<string, int> GetNodeCumulativePriorities(Dictionary<string, IGraphNodeWithDependencies> graphDependencyMap, List<string> nodesWithNoDependencies)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		List<string> list = TopologicalSort(graphDependencyMap, nodesWithNoDependencies);
		while (list.Count > 0)
		{
			string key = list[list.Count - 1];
			list.RemoveAt(list.Count - 1);
			IGraphNodeWithDependencies graphNodeWithDependencies = graphDependencyMap[key];
			int valueOrDefault = graphNodeWithDependencies.Priority.GetValueOrDefault();
			int num = 0;
			foreach (string item in graphNodeWithDependencies.DependedOnBy)
			{
				if (!dictionary.ContainsKey(item))
				{
					throw new Exception("Expected to have already computed the cumulative priority for node " + item);
				}
				int num2 = dictionary[item];
				if (num2 > num)
				{
					num = num2;
				}
			}
			int value = valueOrDefault + num;
			dictionary[key] = value;
		}
		return dictionary;
	}

	private static List<string> SearchForCycleDFS(Dictionary<string, IGraphNodeWithDependencies> graph, Dictionary<string, bool> visitMap, string nodeId)
	{
		List<StackElement> list = new List<StackElement>
		{
			new StackElement
			{
				Node = nodeId,
				Traversing = false
			}
		};
		while (list.Count > 0)
		{
			StackElement stackElement = list[list.Count - 1];
			if (!stackElement.Traversing)
			{
				if (visitMap.ContainsKey(stackElement.Node))
				{
					if (visitMap[stackElement.Node])
					{
						List<string> list2 = new List<string>();
						foreach (StackElement item in list)
						{
							if (item.Traversing)
							{
								list2.Add(item.Node);
							}
						}
						int num = -1;
						for (int i = 0; i < list2.Count; i++)
						{
							if (list2[i] == stackElement.Node)
							{
								num = i;
								break;
							}
						}
						if (num >= 0)
						{
							List<string> list3 = new List<string>();
							for (int j = num; j < list2.Count; j++)
							{
								list3.Add(list2[j]);
							}
							return list3;
						}
						return list2;
					}
					list.RemoveAt(list.Count - 1);
					continue;
				}
				visitMap[stackElement.Node] = true;
				list[list.Count - 1] = new StackElement
				{
					Node = stackElement.Node,
					Traversing = true
				};
				if (!graph.ContainsKey(stackElement.Node))
				{
					throw new Exception("Could not find node \"" + stackElement.Node + "\" in the graph");
				}
				foreach (string item2 in graph[stackElement.Node].DependedOnBy)
				{
					list.Add(new StackElement
					{
						Node = item2,
						Traversing = false
					});
				}
			}
			else
			{
				visitMap[stackElement.Node] = false;
				list.RemoveAt(list.Count - 1);
			}
		}
		return new List<string>();
	}

	public static OneOf<IGraphNodeWithCyclicDependency, IGraphNodeWithNoCyclicDependency> GraphHasCycles(Dictionary<string, IGraphNodeWithDependencies> graphDependencyMap)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		foreach (KeyValuePair<string, IGraphNodeWithDependencies> item in graphDependencyMap)
		{
			if (!dictionary.ContainsKey(item.Key))
			{
				List<string> list = SearchForCycleDFS(graphDependencyMap, dictionary, item.Key);
				if (list.Count > 0)
				{
					return OneOf<IGraphNodeWithCyclicDependency, IGraphNodeWithNoCyclicDependency>.op_Implicit((IGraphNodeWithCyclicDependency)new GraphNodeWithCyclicDependency
					{
						HasCycle = true,
						Cycle = list.ToArray()
					});
				}
			}
		}
		return OneOf<IGraphNodeWithCyclicDependency, IGraphNodeWithNoCyclicDependency>.op_Implicit((IGraphNodeWithNoCyclicDependency)new GraphNodeWithNoCyclicDependency
		{
			HasCycle = false
		});
	}
}
