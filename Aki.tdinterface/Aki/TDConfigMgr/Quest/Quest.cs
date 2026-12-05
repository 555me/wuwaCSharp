using System.Collections.Generic;

namespace Aki.TDConfigMgr.Quest;

public class Quest
{
	public static Dictionary<int, IBtNode> FlatBehaviorTree(IBehaviorTree bt)
	{
		Dictionary<int, IBtNode> dictionary = new Dictionary<int, IBtNode>();
		FlatNode(bt.Root, dictionary);
		return dictionary;
	}

	private static void FlatNode(IBtNode node, Dictionary<int, IBtNode> idMap, IBtNode? parent = null)
	{
		node.ParentNodeId = parent?.Id;
		idMap[node.Id] = node;
		if (node is IStartBtNode startBtNode)
		{
			if (startBtNode.Child != null && startBtNode.Child != null)
			{
				FlatNode(startBtNode.Child, idMap, node);
			}
		}
		else if (node is IAlwaysTrueBtNode alwaysTrueBtNode)
		{
			if (alwaysTrueBtNode.Child != null && alwaysTrueBtNode.Child != null)
			{
				FlatNode(alwaysTrueBtNode.Child, idMap, node);
			}
		}
		else if (node is IAlwaysFalseBtNode alwaysFalseBtNode)
		{
			if (alwaysFalseBtNode.Child != null && alwaysFalseBtNode.Child != null)
			{
				FlatNode(alwaysFalseBtNode.Child, idMap, node);
			}
		}
		else
		{
			if (!(node is IRepeaterBtNode repeaterBtNode))
			{
				if (node is IActionBtNode || node is IActionWithResultBtNode || node is IQuestSucceedBtNode || node is IQuestFailedBtNode || node is IConditionBtNode || node is IChildQuestBtNode)
				{
					return;
				}
				if (node is ISequenceBtNode sequenceBtNode)
				{
					{
						foreach (IBtNode child in sequenceBtNode.Children)
						{
							FlatNode(child, idMap, node);
						}
						return;
					}
				}
				if (node is ISelectBtNode selectBtNode)
				{
					{
						foreach (IBtNode child2 in selectBtNode.Children)
						{
							FlatNode(child2, idMap, node);
						}
						return;
					}
				}
				if (node is IParallelSelectBtNode parallelSelectBtNode)
				{
					{
						foreach (IBtNode child3 in parallelSelectBtNode.Children)
						{
							FlatNode(child3, idMap, node);
						}
						return;
					}
				}
				if (!(node is IConditionSelectorBtNode conditionSelectorBtNode))
				{
					return;
				}
				{
					foreach (IConditionSelectorBtNodeSlot slot in conditionSelectorBtNode.Slots)
					{
						FlatNode(slot.Node, idMap, node);
					}
					return;
				}
			}
			if (repeaterBtNode.Child != null)
			{
				FlatNode(repeaterBtNode.Child, idMap, node);
			}
		}
	}
}
