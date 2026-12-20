using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;

namespace Aki.Game.NewWorld.MechaScore;

public static class MechaScoreAwakeEntityCollector
{
	private const int MAX_DEPTH = 256;

	public static HashSet<int> Collect(IBtNode? root)
	{
		HashSet<int> result = new HashSet<int>();
		if (root == null)
		{
			return result;
		}
		CollectNode(root, result, new HashSet<IBtNode>(ReferenceEqualityComparer.Instance), 0);
		return result;
	}

	private static void CollectNode(IBtNode? node, HashSet<int> result, HashSet<IBtNode> visitedNodes, int depth)
	{
		if (node == null || depth > 256 || !visitedNodes.Add(node))
		{
			return;
		}
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((node is IChildQuestBtNode) ? node : null);
		if (val != null)
		{
			CollectAwakeAndLoadCondition(val.Condition, result);
			return;
		}
		IStartBtNode val2 = (IStartBtNode)(object)((node is IStartBtNode) ? node : null);
		if (val2 == null)
		{
			IAlwaysTrueBtNode val3 = (IAlwaysTrueBtNode)(object)((node is IAlwaysTrueBtNode) ? node : null);
			if (val3 == null)
			{
				IAlwaysFalseBtNode val4 = (IAlwaysFalseBtNode)(object)((node is IAlwaysFalseBtNode) ? node : null);
				if (val4 == null)
				{
					IRepeaterBtNode val5 = (IRepeaterBtNode)(object)((node is IRepeaterBtNode) ? node : null);
					if (val5 == null)
					{
						ISequenceBtNode val6 = (ISequenceBtNode)(object)((node is ISequenceBtNode) ? node : null);
						if (val6 == null)
						{
							ISelectBtNode val7 = (ISelectBtNode)(object)((node is ISelectBtNode) ? node : null);
							if (val7 == null)
							{
								IParallelSelectBtNode val8 = (IParallelSelectBtNode)(object)((node is IParallelSelectBtNode) ? node : null);
								if (val8 == null)
								{
									IConditionSelectorBtNode val9 = (IConditionSelectorBtNode)(object)((node is IConditionSelectorBtNode) ? node : null);
									if (val9 == null || val9.Slots == null)
									{
										return;
									}
									{
										foreach (IConditionSelectorBtNodeSlot slot in val9.Slots)
										{
											CollectNode((slot != null) ? slot.Node : null, result, visitedNodes, depth + 1);
										}
										return;
									}
								}
								CollectChildren(val8.Children, result, visitedNodes, depth);
							}
							else
							{
								CollectChildren(val7.Children, result, visitedNodes, depth);
							}
						}
						else
						{
							CollectChildren(val6.Children, result, visitedNodes, depth);
						}
					}
					else
					{
						CollectNode(val5.Child, result, visitedNodes, depth + 1);
					}
				}
				else
				{
					CollectNode(val4.Child, result, visitedNodes, depth + 1);
				}
			}
			else
			{
				CollectNode(val3.Child, result, visitedNodes, depth + 1);
			}
		}
		else
		{
			CollectNode(val2.Child, result, visitedNodes, depth + 1);
		}
	}

	private static void CollectChildren(List<IBtNode>? children, HashSet<int> result, HashSet<IBtNode> visitedNodes, int depth)
	{
		if (children == null)
		{
			return;
		}
		foreach (IBtNode child in children)
		{
			CollectNode(child, result, visitedNodes, depth + 1);
		}
	}

	private static void CollectAwakeAndLoadCondition(IQuestCondition? condition, HashSet<int> result)
	{
		IAwakeAndLoadEntityCondition val = (IAwakeAndLoadEntityCondition)(object)((condition is IAwakeAndLoadEntityCondition) ? condition : null);
		if (val == null)
		{
			return;
		}
		List<int> entityIds = val.EntityIds;
		if (entityIds == null)
		{
			return;
		}
		foreach (int item in NoLinq.Where<int>((IEnumerable<int>)entityIds, (Func<int, bool>)((int entityId) => entityId > 0)))
		{
			result.Add(item);
		}
	}
}
