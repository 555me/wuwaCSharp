using System.Collections.Generic;

namespace CSharpScript.Core.Container;

public class GraphEulerStroke
{
	public static IEulerStrokeJudge Judge<TVec>(Graph<TVec> graph)
	{
		IAdjacency adjacency = BuildAdjacency(graph);
		int? suggestedStartId = null;
		foreach (int nodeId in adjacency.NodeIds)
		{
			if (((adjacency.Degree.TryGetValue(nodeId, out var value) && value != 0) ? 1 : 0) > (false ? 1 : 0))
			{
				suggestedStartId = nodeId;
				break;
			}
		}
		if (!suggestedStartId.HasValue)
		{
			return new EulerStrokeJudge
			{
				Kind = EEulerStrokeKind.Circuit,
				CanDrawInOneStroke = true,
				Connected = true,
				OddNodeIds = new List<int>(),
				SuggestedStartId = null
			};
		}
		bool flag = IsEdgeConnected(suggestedStartId.Value, adjacency.Adj, adjacency.Degree);
		List<int> list = new List<int>();
		foreach (int nodeId2 in adjacency.NodeIds)
		{
			if ((adjacency.Degree.TryGetValue(nodeId2, out var value2) ? value2 : 0) % 2 == 1)
			{
				list.Add(nodeId2);
			}
		}
		if (!flag)
		{
			return new EulerStrokeJudge
			{
				Kind = EEulerStrokeKind.None,
				CanDrawInOneStroke = false,
				Connected = false,
				OddNodeIds = list,
				SuggestedStartId = suggestedStartId
			};
		}
		if (list.Count == 0)
		{
			return new EulerStrokeJudge
			{
				Kind = EEulerStrokeKind.Circuit,
				CanDrawInOneStroke = true,
				Connected = true,
				OddNodeIds = list,
				SuggestedStartId = suggestedStartId
			};
		}
		if (list.Count == 2)
		{
			return new EulerStrokeJudge
			{
				Kind = EEulerStrokeKind.Path,
				CanDrawInOneStroke = true,
				Connected = true,
				OddNodeIds = list,
				SuggestedStartId = list[0]
			};
		}
		return new EulerStrokeJudge
		{
			Kind = EEulerStrokeKind.None,
			CanDrawInOneStroke = false,
			Connected = true,
			OddNodeIds = list,
			SuggestedStartId = suggestedStartId
		};
	}

	public static List<int>? TryGetSingleStroke<TVec>(Graph<TVec> graph)
	{
		IEulerStrokeJudge eulerStrokeJudge = Judge(graph);
		if (!eulerStrokeJudge.CanDrawInOneStroke)
		{
			return null;
		}
		if (!eulerStrokeJudge.SuggestedStartId.HasValue)
		{
			return new List<int>();
		}
		IAdjacency adjacency = BuildAdjacency(graph);
		int edgeCount = graph.EdgeCount;
		List<ISequence> list = Hierholzer(eulerStrokeJudge.SuggestedStartId.Value, adjacency.Adj, edgeCount);
		List<int> list2 = new List<int>();
		foreach (ISequence item in list)
		{
			list2.Add(item.Node);
		}
		return list2;
	}

	public static List<List<int>> DecomposeToStrokes<TVec>(Graph<TVec> graph)
	{
		List<IComponent> list = SplitEdgeConnectedComponents(graph);
		List<List<int>> list2 = new List<List<int>>();
		foreach (IComponent item in list)
		{
			foreach (List<int> item2 in DecomposeComponent(item.Degree, item.Adj, item.EdgeCount))
			{
				if (item2.Count >= 2)
				{
					list2.Add(item2);
				}
			}
		}
		return list2;
	}

	public static List<List<int>> SplitToEdges<TVec>(Graph<TVec> graph)
	{
		List<List<int>> list = new List<List<int>>();
		foreach (IGraphRuntimeEdge allEdge in graph.GetAllEdges())
		{
			if (allEdge.From != allEdge.To)
			{
				list.Add(new List<int> { allEdge.From, allEdge.To });
			}
		}
		return list;
	}

	public static List<TVec> StrokeToLocations<TVec>(Graph<TVec> graph, List<int> stroke)
	{
		List<TVec> list = new List<TVec>();
		foreach (int item in stroke)
		{
			TVec nodeLocation = graph.GetNodeLocation(item);
			if (nodeLocation == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Graph", graph);
				buffer[1] = ("NodeId", item);
				instance.Error((ELogModule)16, (ELogAuthor)73, "StrokeToLocations: NodeId has no location.", buffer);
			}
			else
			{
				list.Add(nodeLocation);
			}
		}
		return list;
	}

	private static IAdjacency BuildAdjacency<TVec>(Graph<TVec> graph)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, List<IAdjItem>> dictionary2 = new Dictionary<int, List<IAdjItem>>();
		List<int> list = new List<int>();
		foreach (IGraphRuntimeNode<TVec> allNode in graph.GetAllNodes())
		{
			dictionary2[allNode.Id] = new List<IAdjItem>();
			dictionary[allNode.Id] = 0;
			list.Add(allNode.Id);
		}
		foreach (IGraphRuntimeEdge allEdge in graph.GetAllEdges())
		{
			AddUndirectedEdge(dictionary, dictionary2, allEdge);
		}
		return new Adjacency
		{
			Degree = dictionary,
			Adj = dictionary2,
			NodeIds = list
		};
	}

	private static void AddUndirectedEdge(Dictionary<int, int> degree, Dictionary<int, List<IAdjItem>> adj, IGraphRuntimeEdge edge)
	{
		if (edge.From != edge.To && adj.ContainsKey(edge.From) && adj.ContainsKey(edge.To))
		{
			adj[edge.From].Add(new AdjItem
			{
				To = edge.To,
				EdgeId = edge.Id
			});
			adj[edge.To].Add(new AdjItem
			{
				To = edge.From,
				EdgeId = edge.Id
			});
			degree[edge.From] = (degree.TryGetValue(edge.From, out var value) ? value : 0) + 1;
			degree[edge.To] = (degree.TryGetValue(edge.To, out var value2) ? value2 : 0) + 1;
		}
	}

	private static bool IsEdgeConnected(int startId, Dictionary<int, List<IAdjItem>> adj, Dictionary<int, int> degree)
	{
		HashSet<int> hashSet = new HashSet<int>();
		List<int> list = new List<int> { startId };
		hashSet.Add(startId);
		while (list.Count > 0)
		{
			int key = list[list.Count - 1];
			list.RemoveAt(list.Count - 1);
			List<IAdjItem> value;
			foreach (IAdjItem item2 in adj.TryGetValue(key, out value) ? value : new List<IAdjItem>())
			{
				if (!hashSet.Contains(item2.To))
				{
					hashSet.Add(item2.To);
					list.Add(item2.To);
				}
			}
		}
		foreach (var (item, num3) in degree)
		{
			if (num3 > 0 && !hashSet.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	private static List<IComponent> SplitEdgeConnectedComponents<TVec>(Graph<TVec> graph)
	{
		IAdjacency adjacency = BuildAdjacency(graph);
		HashSet<int> hashSet = new HashSet<int>();
		List<IComponent> list = new List<IComponent>();
		foreach (int nodeId in adjacency.NodeIds)
		{
			if (hashSet.Contains(nodeId) || !adjacency.Degree.TryGetValue(nodeId, out var value) || value == 0)
			{
				continue;
			}
			HashSet<int> hashSet2 = new HashSet<int>();
			List<int> list2 = new List<int> { nodeId };
			hashSet.Add(nodeId);
			hashSet2.Add(nodeId);
			while (list2.Count > 0)
			{
				int key = list2[list2.Count - 1];
				list2.RemoveAt(list2.Count - 1);
				List<IAdjItem> value2;
				foreach (IAdjItem item in adjacency.Adj.TryGetValue(key, out value2) ? value2 : new List<IAdjItem>())
				{
					if (!hashSet.Contains(item.To))
					{
						hashSet.Add(item.To);
						hashSet2.Add(item.To);
						list2.Add(item.To);
					}
				}
			}
			Dictionary<int, List<IAdjItem>> dictionary = new Dictionary<int, List<IAdjItem>>();
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			HashSet<int> hashSet3 = new HashSet<int>();
			int num = 0;
			foreach (int item2 in hashSet2)
			{
				List<IAdjItem> list3 = (adjacency.Adj.TryGetValue(item2, out List<IAdjItem> value3) ? value3 : new List<IAdjItem>());
				dictionary[item2] = new List<IAdjItem>(list3);
				dictionary2[item2] = (adjacency.Degree.TryGetValue(item2, out var value4) ? value4 : 0);
				foreach (IAdjItem item3 in list3)
				{
					if (!hashSet3.Contains(item3.EdgeId))
					{
						hashSet3.Add(item3.EdgeId);
						num++;
					}
				}
			}
			list.Add(new Component
			{
				Degree = dictionary2,
				Adj = dictionary,
				EdgeCount = num
			});
		}
		return list;
	}

	private static List<List<int>> DecomposeComponent(Dictionary<int, int> degree, Dictionary<int, List<IAdjItem>> adj, int realEdgeCount)
	{
		Dictionary<int, List<IAdjItem>> dictionary = new Dictionary<int, List<IAdjItem>>();
		int key;
		List<IAdjItem> value;
		foreach (KeyValuePair<int, List<IAdjItem>> item2 in adj)
		{
			item2.Deconstruct(out key, out value);
			int key2 = key;
			List<IAdjItem> collection = value;
			dictionary[key2] = new List<IAdjItem>(collection);
		}
		List<int> list = new List<int>();
		int key3;
		foreach (KeyValuePair<int, int> item3 in degree)
		{
			item3.Deconstruct(out key, out key3);
			int item = key;
			if (key3 % 2 == 1)
			{
				list.Add(item);
			}
		}
		HashSet<int> hashSet = new HashSet<int>();
		int num = -1;
		for (int i = 0; i + 1 < list.Count; i += 2)
		{
			int num2 = list[i];
			int num3 = list[i + 1];
			int num4 = num;
			num--;
			hashSet.Add(num4);
			dictionary[num2].Add(new AdjItem
			{
				To = num3,
				EdgeId = num4
			});
			dictionary[num3].Add(new AdjItem
			{
				To = num2,
				EdgeId = num4
			});
		}
		int? num5 = null;
		foreach (KeyValuePair<int, List<IAdjItem>> item4 in dictionary)
		{
			item4.Deconstruct(out key3, out value);
			int value2 = key3;
			if (value.Count > 0)
			{
				num5 = value2;
				break;
			}
		}
		if (!num5.HasValue)
		{
			return new List<List<int>>();
		}
		int edgeCount = realEdgeCount + hashSet.Count;
		List<ISequence> list2 = Hierholzer(num5.Value, dictionary, edgeCount);
		List<List<int>> list3 = new List<List<int>>();
		List<int> list4 = ((list2.Count > 0) ? new List<int> { list2[0].Node } : new List<int>());
		for (int j = 1; j < list2.Count; j++)
		{
			ISequence sequence = list2[j];
			if (sequence.ArrivedByEdgeId.HasValue && hashSet.Contains(sequence.ArrivedByEdgeId.Value))
			{
				if (list4.Count >= 2)
				{
					list3.Add(list4);
				}
				list4 = new List<int> { sequence.Node };
			}
			else
			{
				list4.Add(sequence.Node);
			}
		}
		if (list4.Count >= 2)
		{
			list3.Add(list4);
		}
		return list3;
	}

	private static List<ISequence> Hierholzer(int startId, Dictionary<int, List<IAdjItem>> adj, int edgeCount)
	{
		HashSet<int> hashSet = new HashSet<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int key in adj.Keys)
		{
			dictionary[key] = 0;
		}
		List<ISequence> list = new List<ISequence>
		{
			new Sequence
			{
				Node = startId,
				ArrivedByEdgeId = null
			}
		};
		List<ISequence> list2 = new List<ISequence>();
		while (list.Count > 0)
		{
			ISequence sequence = list[list.Count - 1];
			List<IAdjItem> list3 = (adj.TryGetValue(sequence.Node, out List<IAdjItem> value) ? value : new List<IAdjItem>());
			bool flag = false;
			int num = (dictionary.TryGetValue(sequence.Node, out var value2) ? value2 : 0);
			while (num < list3.Count)
			{
				IAdjItem adjItem = list3[num];
				num++;
				if (!hashSet.Contains(adjItem.EdgeId))
				{
					hashSet.Add(adjItem.EdgeId);
					list.Add(new Sequence
					{
						Node = adjItem.To,
						ArrivedByEdgeId = adjItem.EdgeId
					});
					flag = true;
					break;
				}
			}
			dictionary[sequence.Node] = num;
			if (!flag)
			{
				ISequence item = list[list.Count - 1];
				list.RemoveAt(list.Count - 1);
				list2.Add(item);
			}
		}
		list2.Reverse();
		return list2;
	}
}
