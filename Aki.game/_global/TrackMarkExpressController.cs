using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class TrackMarkExpressController(Blackboard Blackboard)
{
	private readonly Dictionary<int, NodeTrackMark> TrackMarks = new Dictionary<int, NodeTrackMark>();

	internal static bool IsLogicBtNodeType(EBtNode type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if ((int)type != 10 && (int)type != 8 && (int)type != 6)
		{
			return (int)type == 7;
		}
		return true;
	}

	internal static bool SanitizeOverrideChild(bool requested, Blackboard blackBoard, int nodeId, int treeConfigId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (!requested)
		{
			return false;
		}
		IBtNode nodeConfig = blackBoard.GetNodeConfig(nodeId);
		if (nodeConfig != null && IsLogicBtNodeType(nodeConfig.Type))
		{
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("行为树Id", treeConfigId);
		buffer[1] = ("节点Id", nodeId);
		buffer[2] = ("节点类型", (nodeConfig != null) ? new Nullable(nodeConfig.Type) : ((Nullable)null));
		instance.Warn((ELogModule)157, (ELogAuthor)75, "OverrideChildNodeTrackTarget 仅可配置在逻辑节点上，将被忽略", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	internal static IOutOfRangeRuntime BuildOutOfRangeRuntimeFromLocations(IOutOfRangeTrackTarget cfg, Blackboard blackBoard, int nodeId, int treeConfigId)
	{
		Vector val = Vector.Create((double)cfg.TrackPos.X.GetValueOrDefault(), (double)cfg.TrackPos.Y.GetValueOrDefault(), (double)cfg.TrackPos.Z.GetValueOrDefault());
		Vector center = Vector.Create((double)cfg.Center.X.GetValueOrDefault(), (double)cfg.Center.Y.GetValueOrDefault(), (double)cfg.Center.Z.GetValueOrDefault());
		bool overrideChildNodeTrackTarget = SanitizeOverrideChild(cfg.OverrideChildNodeTrackTarget == true, blackBoard, nodeId, treeConfigId);
		return new IOutOfRangeRuntime
		{
			Targets = new List<TEntityIdOrPos> { val },
			Center = center,
			RadiusSq = (double)cfg.Radius * (double)cfg.Radius,
			OverrideChildNodeTrackTarget = overrideChildNodeTrackTarget
		};
	}

	internal static IOutOfRangeRuntime BuildOutOfRangeRuntimeFromEntities(IOutOfRangeTrackEntity cfg, Blackboard blackBoard, int nodeId, int treeConfigId)
	{
		Vector center = Vector.Create((double)cfg.Center.X.GetValueOrDefault(), (double)cfg.Center.Y.GetValueOrDefault(), (double)cfg.Center.Z.GetValueOrDefault());
		bool overrideChildNodeTrackTarget = SanitizeOverrideChild(cfg.OverrideChildNodeTrackTarget == true, blackBoard, nodeId, treeConfigId);
		return new IOutOfRangeRuntime
		{
			Targets = new List<TEntityIdOrPos> { cfg.TrackEntityId },
			Center = center,
			RadiusSq = (double)cfg.Radius * (double)cfg.Radius,
			OverrideChildNodeTrackTarget = overrideChildNodeTrackTarget
		};
	}

	public void Clear()
	{
		foreach (NodeTrackMark value in TrackMarks.Values)
		{
			value.Destroy();
		}
		TrackMarks.Clear();
	}

	public NodeTrackMark? GetNodeTrackMarkCreator(int nodeId)
	{
		return TrackMarks.GetValueOrDefault(nodeId);
	}

	public Dictionary<int, NodeTrackMark> GetAllTrackMarkCreator()
	{
		return TrackMarks;
	}

	public bool IsSuppressedByAncestor(int nodeId)
	{
		int? num = Blackboard.GetNodeConfig(nodeId)?.ParentNodeId;
		while (num.HasValue && num != 0)
		{
			NodeTrackMark valueOrDefault = TrackMarks.GetValueOrDefault(num.Value);
			if (valueOrDefault != null && valueOrDefault.HasOverrideChildNode() && valueOrDefault.IsCurrentlyOutOfRange())
			{
				return true;
			}
			num = Blackboard.GetNodeConfig(num.Value)?.ParentNodeId;
		}
		return false;
	}

	public void NotifyDescendantsRefreshSuppression(int ancestorNodeId)
	{
		foreach (var (num2, nodeTrackMark2) in TrackMarks)
		{
			if (num2 != ancestorNodeId && IsDescendantOf(num2, ancestorNodeId))
			{
				bool suppressedByAncestor = IsSuppressedByAncestor(num2);
				nodeTrackMark2.ApplyRangeState(suppressedByAncestor);
			}
		}
	}

	private bool IsDescendantOf(int nodeId, int ancestorNodeId)
	{
		int? num = Blackboard.GetNodeConfig(nodeId)?.ParentNodeId;
		while (num.HasValue && num != 0)
		{
			if (num == ancestorNodeId)
			{
				return true;
			}
			num = Blackboard.GetNodeConfig(num.Value)?.ParentNodeId;
		}
		return false;
	}

	public void EnableTrack(bool value)
	{
		foreach (NodeTrackMark value2 in TrackMarks.Values)
		{
			value2.EnableTrack(value);
		}
	}

	public void CreateMapMarks()
	{
		foreach (NodeTrackMark value in TrackMarks.Values)
		{
			value.CreateMapMarks();
		}
	}

	public void UpdateLevelPlayConditionalMarks()
	{
		foreach (NodeTrackMark value in TrackMarks.Values)
		{
			value.UpdateLevelPlayConditionalMark();
		}
	}

	public void UpdateOnNodeStatusChange(Blackboard blackBoard, BehaviorNodeBase node, NodeStatus newStatus)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		ITrackTarget trackTarget = node.TrackTarget;
		if (trackTarget == null)
		{
			return;
		}
		switch (newStatus - 2)
		{
		case 0:
			if ((int)node.NodeType != 11 && node.ContainTag(EBehaviorTreeTag.CanShow))
			{
				NodeTrackMarkStart(node.NodeId, blackBoard, trackTarget, blackBoard.IsOccupied);
			}
			break;
		case 2:
		case 3:
			NodeTrackMarkEnd(node.NodeId);
			break;
		case 5:
			RemoveNodeTrackMarkCreator(node.NodeId);
			break;
		case 1:
		case 4:
			break;
		}
	}

	public void UpdateOnChildQuestNodeStatusChange(ChildQuestNodeBase node, bool bStart, bool bEnd)
	{
		ITrackTarget trackTarget = node.TrackTarget;
		if (trackTarget != null)
		{
			if (bStart)
			{
				bool isOccupied = Blackboard.IsOccupied;
				NodeTrackMarkStart(node.NodeId, Blackboard, trackTarget, isOccupied);
			}
			if (bEnd)
			{
				NodeTrackMarkEnd(node.NodeId);
			}
		}
	}

	public void OnBtApplyExpressionOccupation(bool bSelf)
	{
		if (bSelf)
		{
			return;
		}
		foreach (NodeTrackMark value in TrackMarks.Values)
		{
			value.OnExpressOccupied();
		}
	}

	public void OnBtReleaseExpressionOccupation(bool bSelf)
	{
		if (bSelf)
		{
			return;
		}
		foreach (NodeTrackMark value in TrackMarks.Values)
		{
			value.OnExpressOccupationRelease();
		}
	}

	public void OnSuspend(EBehaviorTreeSuspendType suspendType)
	{
		OnBtApplyExpressionOccupation(bSelf: false);
	}

	public void OnCancelSuspend()
	{
		if (!Blackboard.IsOccupied)
		{
			OnBtReleaseExpressionOccupation(bSelf: false);
		}
	}

	private void NodeTrackMarkStart(int nodeId, Blackboard blackBoard, ITrackTarget trackTarget, bool bOccupied)
	{
		TryAddNodeTrackMarkCreator(nodeId, blackBoard, trackTarget).OnNodeStart(bOccupied);
	}

	private void NodeTrackMarkEnd(int nodeId)
	{
		GetNodeTrackMarkCreator(nodeId)?.OnNodeEnd();
		RemoveNodeTrackMarkCreator(nodeId);
	}

	private NodeTrackMark TryAddNodeTrackMarkCreator(int nodeId, Blackboard blackBoard, ITrackTarget trackTarget)
	{
		NodeTrackMark nodeTrackMarkCreator = GetNodeTrackMarkCreator(nodeId);
		if (nodeTrackMarkCreator != null)
		{
			return nodeTrackMarkCreator;
		}
		int customIconId = 0;
		int customTrackUiPrefabId = 0;
		if (blackBoard.GetNode(nodeId) is ChildQuestNodeBase childQuestNodeBase)
		{
			if (childQuestNodeBase.CustomTrackIconId != 0)
			{
				customIconId = childQuestNodeBase.CustomTrackIconId;
			}
			if (childQuestNodeBase.CustomTrackUiPrefabId != 0)
			{
				customTrackUiPrefabId = childQuestNodeBase.CustomTrackUiPrefabId;
			}
		}
		NodeTrackMark nodeTrackMark = new NodeTrackMark(this, blackBoard, blackBoard.TreeIncId, blackBoard.TreeConfigId, nodeId, customIconId, customTrackUiPrefabId, trackTarget);
		TrackMarks[nodeId] = nodeTrackMark;
		return nodeTrackMark;
	}

	private void RemoveNodeTrackMarkCreator(int nodeId)
	{
		GetNodeTrackMarkCreator(nodeId)?.Destroy();
		TrackMarks.Remove(nodeId);
	}
}
