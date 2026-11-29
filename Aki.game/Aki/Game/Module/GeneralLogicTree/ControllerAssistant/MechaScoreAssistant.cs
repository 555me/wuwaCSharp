using System.Collections.Generic;
using Aki.Game.NewWorld.MechaScore;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;

namespace Aki.Game.Module.GeneralLogicTree.ControllerAssistant;

public class MechaScoreAssistant : ControllerAssistantBase
{
	protected override void OnDestroy()
	{
		MechaScoreController.Instance.ForceStop();
	}

	public override void OnAddEvents()
	{
		EventSystem.Instance.Add<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeNodeStatusChange, OnNodeStatusUpdate);
		EventSystem.Instance.Add<long, ETreeRemoveReason>(EEventName.OnGeneralLogicTreeRemove, OnGeneralLogicTreeRemove);
	}

	public override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeNodeStatusChange, OnNodeStatusUpdate);
		EventSystem.Instance.Remove<long, ETreeRemoveReason>(EEventName.OnGeneralLogicTreeRemove, OnGeneralLogicTreeRemove);
	}

	private static void OnNodeStatusUpdate(GeneralContext context, NodeStatus oldStatus, NodeStatus newStatus, ENodeStatusUpdateReason reason)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		if (!(context is GeneralLogicTreeContext { TreeIncId: not 0L } generalLogicTreeContext))
		{
			return;
		}
		BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(generalLogicTreeContext.TreeIncId);
		if (behaviorTree == null || ((int)behaviorTree.BtType != 2 && (int)behaviorTree.BtType != 3))
		{
			return;
		}
		if (!IsNodeActiveStatus(newStatus))
		{
			MechaScoreController.Instance.OnStop(generalLogicTreeContext.TreeIncId, generalLogicTreeContext.NodeId, (int)newStatus == 4);
			return;
		}
		List<IQuestMechaTrackScore> list = CollectMechaTrackScoreStats(behaviorTree, generalLogicTreeContext.NodeId);
		if (list != null)
		{
			MechaScoreController.Instance.OnStart(behaviorTree, generalLogicTreeContext.NodeId, list);
		}
	}

	private static List<IQuestMechaTrackScore>? CollectMechaTrackScoreStats(BaseBehaviorTree tree, int nodeId)
	{
		IBtNode? nodeConfig = tree.GetNodeConfig(nodeId);
		ILogicBtNode val = (ILogicBtNode)(object)((nodeConfig is ILogicBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return null;
		}
		IQuestStatistics statistics = val.Statistics;
		List<IQuestStatisticsType> list = ((statistics != null) ? statistics.StatisticsConfig : null);
		if (list == null || list.Count <= 0)
		{
			return null;
		}
		List<IQuestMechaTrackScore> list2 = null;
		foreach (IQuestStatisticsType item in list)
		{
			IQuestMechaTrackScore val2 = (IQuestMechaTrackScore)(object)((item is IQuestMechaTrackScore) ? item : null);
			if (val2 != null)
			{
				if (list2 == null)
				{
					list2 = new List<IQuestMechaTrackScore>();
				}
				list2.Add(val2);
			}
		}
		return list2;
	}

	private static bool IsNodeActiveStatus(NodeStatus status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (status - 2 <= 1)
		{
			return true;
		}
		return false;
	}

	private static void OnGeneralLogicTreeRemove(long treeIncId, ETreeRemoveReason removeReason)
	{
		MechaScoreController.Instance.OnOwningTreeRemoved(treeIncId);
	}
}
