using System.Collections.Generic;

namespace CSharpScript.Core.Container;

public class Graph<TVec>
{
	private readonly Dictionary<int, IGraphRuntimeNode<TVec>> NodeMap = new Dictionary<int, IGraphRuntimeNode<TVec>>();

	private readonly List<IGraphRuntimeEdge> EdgeList = new List<IGraphRuntimeEdge>();

	private readonly IGraphSpace<TVec> Space;

	private readonly bool Directed;

	public bool IsDirected => Directed;

	public int NodeCount => NodeMap.Count;

	public int EdgeCount => EdgeList.Count;

	public Graph(IGraphSpace<TVec> Space, bool Directed = false)
	{
		this.Space = Space;
		this.Directed = Directed;
	}

	public void AddNode(int id, TVec location)
	{
		if (!NodeMap.ContainsKey(id))
		{
			NodeMap[id] = new GraphRuntimeNode<TVec>
			{
				Id = id,
				Location = location,
				OutNeighbors = new HashSet<int>(),
				Neighbors = new HashSet<int>()
			};
		}
	}

	public void AddEdge(int id, int from, int to)
	{
		bool flag = NodeMap.TryGetValue(from, out IGraphRuntimeNode<TVec> value);
		bool flag2 = NodeMap.TryGetValue(to, out IGraphRuntimeNode<TVec> value2);
		if (flag && flag2 && from != to)
		{
			EdgeList.Add(new GraphRuntimeEdge
			{
				Id = id,
				From = from,
				To = to
			});
			value.OutNeighbors.Add(to);
			value.Neighbors.Add(to);
			value2.Neighbors.Add(from);
			if (!Directed)
			{
				value2.OutNeighbors.Add(from);
			}
		}
	}

	public IGraphRuntimeNode<TVec>? GetNode(int id)
	{
		return NodeMap.GetValueOrDefault(id);
	}

	public TVec? GetNodeLocation(int id)
	{
		if (!NodeMap.TryGetValue(id, out IGraphRuntimeNode<TVec> value))
		{
			return default;
		}
		return value.Location;
	}

	public List<int> GetNeighborNodeIds(int id)
	{
		if (!NodeMap.TryGetValue(id, out IGraphRuntimeNode<TVec> value))
		{
			return new List<int>();
		}
		return new List<int>(Directed ? value.OutNeighbors : value.Neighbors);
	}

	public bool HasEdge(int from, int to)
	{
		if (!NodeMap.TryGetValue(from, out IGraphRuntimeNode<TVec> value))
		{
			return false;
		}
		if (!Directed)
		{
			return value.Neighbors.Contains(to);
		}
		return value.OutNeighbors.Contains(to);
	}

	public int? GetNodeIdAtLocation(TVec location, double radius)
	{
		double num = radius * radius;
		int? result = null;
		double num2 = num;
		foreach (IGraphRuntimeNode<TVec> value in NodeMap.Values)
		{
			double num3 = Space.DistSquared(location, value.Location);
			if (num3 <= num2)
			{
				num2 = num3;
				result = value.Id;
			}
		}
		return result;
	}

	public int? GetNearestNodeId(TVec location)
	{
		int? result = null;
		double num = double.MaxValue;
		foreach (IGraphRuntimeNode<TVec> value in NodeMap.Values)
		{
			double num2 = Space.DistSquared(location, value.Location);
			if (num2 < num)
			{
				num = num2;
				result = value.Id;
			}
		}
		return result;
	}

	public double? GetNearestNodeDistSquared(TVec location)
	{
		int? nearestNodeId = GetNearestNodeId(location);
		if (!nearestNodeId.HasValue)
		{
			return null;
		}
		return Space.DistSquared(location, NodeMap[nearestNodeId.Value].Location);
	}

	public (int, int)? GetCurrentEdge(TVec location)
	{
		(int, int)? result = null;
		double num = double.MaxValue;
		foreach (IGraphRuntimeEdge edge in EdgeList)
		{
			TVec val = (NodeMap.TryGetValue(edge.From, out IGraphRuntimeNode<TVec> value) ? value.Location : default(TVec));
			TVec val2 = (NodeMap.TryGetValue(edge.To, out IGraphRuntimeNode<TVec> value2) ? value2.Location : default(TVec));
			if (val != null && val2 != null)
			{
				double num2 = Space.DistSquaredPointToSegment(location, val, val2);
				if (num2 < num)
				{
					num = num2;
					result = (edge.From, edge.To);
				}
			}
		}
		return result;
	}

	public HashSet<int> CollectConnectedNodeIds(int startId)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (!NodeMap.ContainsKey(startId))
		{
			return hashSet;
		}
		List<int> list = new List<int> { startId };
		hashSet.Add(startId);
		while (list.Count > 0)
		{
			int key = list[0];
			list.RemoveAt(0);
			if (!NodeMap.TryGetValue(key, out IGraphRuntimeNode<TVec> value))
			{
				continue;
			}
			foreach (int item in Directed ? value.OutNeighbors : value.Neighbors)
			{
				if (!hashSet.Contains(item))
				{
					hashSet.Add(item);
					list.Add(item);
				}
			}
		}
		return hashSet;
	}

	public bool IsFullyConnected()
	{
		if (NodeMap.Count == 0)
		{
			return true;
		}
		int startId = 0;
		using (Dictionary<int, IGraphRuntimeNode<TVec>>.KeyCollection.Enumerator enumerator = NodeMap.Keys.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				startId = enumerator.Current;
			}
		}
		return CollectConnectedNodeIds(startId).Count == NodeMap.Count;
	}

	public IEnumerable<IGraphRuntimeNode<TVec>> GetAllNodes()
	{
		foreach (IGraphRuntimeNode<TVec> value in NodeMap.Values)
		{
			yield return value;
		}
	}

	public IReadOnlyList<IGraphRuntimeEdge> GetAllEdges()
	{
		return EdgeList;
	}
}
