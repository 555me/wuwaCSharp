using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolEndingFlowGraph
{
	private readonly Dictionary<int, SolarSchoolEndingFlow> Nodes;

	public int ActivityId { get; }

	public int StartNodeId { get; }

	private SolarSchoolEndingFlowGraph(int activityId, int startNodeId, Dictionary<int, SolarSchoolEndingFlow> nodes)
	{
		ActivityId = activityId;
		StartNodeId = startNodeId;
		Nodes = nodes;
	}

	public SolarSchoolEndingFlow GetNode(int nodeId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return Nodes[nodeId];
	}

	public int GetNextNodeId(SolarSchoolEndingFlow node, bool conditionResult)
	{
		return (ESolarSchoolEndingFlowNodeType)node.NodeType switch
		{
			ESolarSchoolEndingFlowNodeType.Action => node.NextId, 
			ESolarSchoolEndingFlowNodeType.Condition => conditionResult ? node.TrueNextId : node.FalseNextId, 
			ESolarSchoolEndingFlowNodeType.End => 0, 
			ESolarSchoolEndingFlowNodeType.NextCycle => 0, 
			_ => 0, 
		};
	}

	public static SolarSchoolEndingFlowGraph Create(int activityId, IReadOnlyList<SolarSchoolEndingFlow> source)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, SolarSchoolEndingFlow> dictionary = new Dictionary<int, SolarSchoolEndingFlow>(source.Count);
		int startNodeId = 0;
		foreach (SolarSchoolEndingFlow item in source)
		{
			SolarSchoolEndingFlow current = item;
			dictionary[current.Id] = current;
			if (current.IsStart)
			{
				startNodeId = current.Id;
			}
		}
		return new SolarSchoolEndingFlowGraph(activityId, startNodeId, dictionary);
	}
}
