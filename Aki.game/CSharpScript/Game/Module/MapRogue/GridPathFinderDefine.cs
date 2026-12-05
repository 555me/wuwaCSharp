using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.MapRogue;

public class GridPathFinderDefine
{
	public static int CalculateHeuristic(EHeuristicFunction heuristicFunction, IPos p0, IPos p1)
	{
		int num = Math.Abs(p1.X - p0.X);
		int num2 = Math.Abs(p1.Y - p0.Y);
		return heuristicFunction switch
		{
			EHeuristicFunction.Manhattan => num + num2, 
			EHeuristicFunction.Euclidean => (int)Math.Sqrt(num * num + num2 * num2), 
			EHeuristicFunction.Chebyshev => Math.Max(num, num2), 
			EHeuristicFunction.Octile => (int)((double)(num + num2) - 0.58 * (double)Math.Min(num, num2)), 
			_ => 0, 
		};
	}

	public static List<int> BackTrace(Node node, bool includeStartNode, bool includeEndNode)
	{
		List<int> list = new List<int>();
		Node node2 = (includeEndNode ? node : node.ParentNode);
		while (node2.ParentNode != null)
		{
			list.Add(node2.Id);
			node2 = node2.ParentNode;
		}
		if (includeStartNode)
		{
			list.Add(node2.Id);
		}
		list.Reverse();
		return list;
	}
}
