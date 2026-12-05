using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

namespace CSharpScript.Game.Module.GeneralLogicTree.BaseBehaviorTree.Express;

public class BehaviorTreeExpressionComponent
{
	private readonly TrackTextExpressController TrackTextController;

	private readonly TrackEffectExpressController TrackEffectController;

	private readonly TrackMarkExpressController TrackMarkController;

	private readonly CheckPointEffectController CheckPointEffectController;

	private bool IsValidInternal;

	private readonly Blackboard Blackboard;

	public long? BoundParentTreeId
	{
		get
		{
			return Blackboard.BoundParentTreeId;
		}
		set
		{
			Blackboard.BoundParentTreeId = value;
		}
	}

	public int? BoundParentNodeId
	{
		get
		{
			return Blackboard.BoundParentNodeId;
		}
		set
		{
			Blackboard.BoundParentNodeId = value;
		}
	}

	public bool IsValid => IsValidInternal;

	public BehaviorTreeExpressionComponent(Blackboard blackboard)
	{
		Blackboard = blackboard;
		TrackTextController = new TrackTextExpressController(blackboard);
		TrackMarkController = new TrackMarkExpressController(blackboard);
		TrackEffectController = new TrackEffectExpressController(this, blackboard);
		CheckPointEffectController = new CheckPointEffectController(blackboard);
	}

	public void Init()
	{
		OnAddEvent();
		IsValidInternal = true;
	}

	public void Dispose()
	{
		EnableTrack(bTrack: false, ESetTrackReason.TreeExpressionComponentDispose);
		TrackTextController.Clear();
		TrackMarkController.Clear();
		TrackEffectController.Clear();
		CheckPointEffectController.EnableAllEffects(value: false);
		OnRemoveEvent();
		IsValidInternal = false;
	}

	public void EnableTrack(bool bTrack, ESetTrackReason reason = ESetTrackReason.None, bool calledFromBoundTree = false)
	{
		if (Blackboard.IsTrackBoundToParent && !calledFromBoundTree)
		{
			Log.Instance.Info((ELogModule)154, (ELogAuthor)75, "当前玩法追踪绑定于父任务，不能独立设置追踪状态", new ReadOnlySpan<(string, object)>(("当前玩法", (object)Blackboard.TreeConfigId)));
			return;
		}
		TrackTextController.EnableTrack(bTrack, reason);
		TrackMarkController.EnableTrack(bTrack);
		TrackEffectController.EnableTrack(bTrack);
		CheckPointEffectController.EnableAllEffects(bTrack);
	}

	public void RefreshMapMark(bool bTrack)
	{
		TrackMarkController.EnableTrack(bTrack);
	}

	public void ForceSetAllMapMarksVisible(bool visible)
	{
		foreach (NodeTrackMark value in TrackMarkController.GetAllTrackMarkCreator().Values)
		{
			value.ForceSetAllMarksVisible(visible);
		}
	}

	public void StartTextExpress(ETreeTextExpressReason reason = ETreeTextExpressReason.None)
	{
		TrackTextController.StartTextExpress(reason);
	}

	public void EndTextExpress(ETreeTextExpressReason reason = ETreeTextExpressReason.None)
	{
		TrackTextController.EndTextExpress(reason);
	}

	public Vector? GetNodeTrackPosition(int nodeId)
	{
		return TrackMarkController.GetNodeTrackMarkCreator(nodeId)?.GetDefaultTrackPosition();
	}

	public int GetClosestMapMarkId()
	{
		Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
		if (playerLocation == null)
		{
			return 0;
		}
		Dictionary<int, NodeTrackMark> allTrackMarkCreator = TrackMarkController.GetAllTrackMarkCreator();
		double num = 3.402823466E+38;
		int result = 0;
		foreach (NodeTrackMark value in allTrackMarkCreator.Values)
		{
			Dictionary<int, Vector> worldMapTrackPositions = value.GetWorldMapTrackPositions();
			if (worldMapTrackPositions == null)
			{
				continue;
			}
			foreach (var (num3, trackPosition) in worldMapTrackPositions)
			{
				double num4 = CalculateTrackDistance(playerLocation, trackPosition);
				if (num4 < num)
				{
					num = num4;
					result = num3;
				}
			}
		}
		return result;
	}

	public int? GetTrackAreaInfo(int nodeId)
	{
		return TrackMarkController.GetNodeTrackMarkCreator(nodeId)?.GetTrackAreaInfo();
	}

	public int? GetDefaultMark(int nodeId)
	{
		return TrackMarkController.GetNodeTrackMarkCreator(nodeId)?.DefaultMapMarkId;
	}

	public double GetTrackDistance(int nodeId)
	{
		Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
		if (playerLocation == null)
		{
			return 0.0;
		}
		Vector nodeTrackPosition = GetNodeTrackPosition(nodeId);
		if (nodeTrackPosition == null)
		{
			return 0.0;
		}
		return CalculateTrackDistance(playerLocation, nodeTrackPosition);
	}

	public double GetRangeMarkSize(int nodeId)
	{
		NodeTrackMark nodeTrackMarkCreator = TrackMarkController.GetNodeTrackMarkCreator(nodeId);
		if (nodeTrackMarkCreator == null)
		{
			return 0.0;
		}
		return nodeTrackMarkCreator.MarkRange;
	}

	public double? GetRangeMarkShowDis(int nodeId)
	{
		return TrackMarkController.GetNodeTrackMarkCreator(nodeId)?.RangeMarkShowDis;
	}

	public bool CheckCanShow(Func<BehaviorNodeBase, bool>? nodeExtraCondition = null)
	{
		if (Blackboard.ContainTag(EBehaviorTreeTag.SuspendingCanShow))
		{
			return true;
		}
		IReadOnlyDictionary<int, BehaviorNodeBase> allNodes = Blackboard.GetAllNodes();
		if (allNodes.Count == 0)
		{
			return false;
		}
		foreach (BehaviorNodeBase value in allNodes.Values)
		{
			if (!value.ContainTag(EBehaviorTreeTag.HideInAllView) && value.ContainTag(EBehaviorTreeTag.CanShow) && (nodeExtraCondition == null || nodeExtraCondition(value)))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckCanShowTrackExpression()
	{
		return CheckCanShow((BehaviorNodeBase node) => !node.ContainTag(EBehaviorTreeTag.HideTrackExpression));
	}

	public void CreateMapMarks()
	{
		TrackMarkController.CreateMapMarks();
	}

	public Blackboard GetBlackBoard()
	{
		return Blackboard;
	}

	public BehaviorTreeViewShowData CreateShowData()
	{
		return Blackboard.CreateShowData();
	}

	public void UpdateLevelPlayConditionalMarks()
	{
		TrackMarkController.UpdateLevelPlayConditionalMarks();
	}

	private void OnAddEvent()
	{
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnBattleViewActive);
		EventSystem.Instance.Add(EEventName.DisActiveBattleView, (Action)OnBattleViewHide);
		EventSystem.Instance.Add(EEventName.GeneralLogicTreeApplyExpressionOccupation, (Delegate)new Action<long>(OnBtApplyExpressionOccupation));
		EventSystem.Instance.Add(EEventName.GeneralLogicTreeReleaseExpressionOccupation, (Delegate)new Action<long>(OnBtReleaseExpressionOccupation));
		EventSystem.Instance.AddWithTarget<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus, ENodeStatusUpdateReason>(Blackboard, EEventName.OnLogicTreeChildQuestNodeStatusChange, OnChildQuestNodeStatusChange);
		EventSystem.Instance.AddWithTarget<GeneralContext, ChildQuestNodeProgress>(Blackboard, EEventName.OnLogicTreeNodeProgressChange, OnNodeProgressChanged);
		EventSystem.Instance.AddWithTarget<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(Blackboard, EEventName.OnLogicTreeNodeStatusChange, OnNodeStatusUpdate);
		EventSystem.Instance.AddWithTarget<long, int, EBehaviorTreeSuspendType>(Blackboard, EEventName.GeneralLogicTreeSuspend, OnNodeSuspend);
		EventSystem.Instance.AddWithTarget((object)Blackboard, EEventName.GeneralLogicTreeCancelSuspend, (Delegate)new Action<long>(OnNodeCancelSuspend));
	}

	private void OnRemoveEvent()
	{
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnBattleViewActive);
		EventSystem.Instance.Remove(EEventName.DisActiveBattleView, (Action)OnBattleViewHide);
		EventSystem.Instance.Remove(EEventName.GeneralLogicTreeApplyExpressionOccupation, (Delegate)new Action<long>(OnBtApplyExpressionOccupation));
		EventSystem.Instance.Remove(EEventName.GeneralLogicTreeReleaseExpressionOccupation, (Delegate)new Action<long>(OnBtReleaseExpressionOccupation));
		EventSystem.Instance.RemoveWithTarget((object)Blackboard, EEventName.OnLogicTreeChildQuestNodeStatusChange, (Delegate)new Action<GeneralContext, ChildQuestNodeStatus, ChildQuestNodeStatus, ENodeStatusUpdateReason>(OnChildQuestNodeStatusChange));
		EventSystem.Instance.RemoveWithTarget((object)Blackboard, EEventName.OnLogicTreeNodeProgressChange, (Delegate)new Action<GeneralContext, ChildQuestNodeProgress>(OnNodeProgressChanged));
		EventSystem.Instance.RemoveWithTarget((object)Blackboard, EEventName.OnLogicTreeNodeStatusChange, (Delegate)new Action<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(OnNodeStatusUpdate));
		EventSystem.Instance.RemoveWithTarget((object)Blackboard, EEventName.GeneralLogicTreeSuspend, (Delegate)new Action<long, int, EBehaviorTreeSuspendType>(OnNodeSuspend));
		EventSystem.Instance.RemoveWithTarget((object)Blackboard, EEventName.GeneralLogicTreeCancelSuspend, (Delegate)new Action<long>(OnNodeCancelSuspend));
	}

	private void OnNodeStatusUpdate(GeneralContext context, NodeStatus oldStatus, NodeStatus newStatus, ENodeStatusUpdateReason reason)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Invalid comparison between Unknown and I4
		if (context.Type != EGeneralContextType.GeneralLogicTree)
		{
			return;
		}
		BehaviorNodeBase node = Blackboard.GetNode(((GeneralLogicTreeContext)context).NodeId);
		if (node == null)
		{
			return;
		}
		TrackTextController.UpdateOnNodeStatusChange(node, newStatus, reason);
		if (node.ContainTag(EBehaviorTreeTag.HideTrackExpression))
		{
			return;
		}
		TrackMarkController.UpdateOnNodeStatusChange(Blackboard, node, newStatus);
		if (Blackboard.IsTrackBoundToParent && ((int)newStatus == 2 || (int)newStatus == 4 || (int)newStatus == 5))
		{
			global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(Blackboard.BoundParentTreeId.Value);
			if (behaviorTree != null && behaviorTree.BindingExpressionHolder?.GetCurFocusLevelPlayId() == Blackboard.TreeConfigId)
			{
				behaviorTree.BindingExpressionHolder?.OnBindingNodeTextUpdate();
				behaviorTree.BindingExpressionHolder?.OnBindingNodeTrackMarkUpdate();
			}
		}
	}

	private void OnChildQuestNodeStatusChange(GeneralContext context, ChildQuestNodeStatus oldStatus, ChildQuestNodeStatus newStatus, ENodeStatusUpdateReason reason)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Invalid comparison between Unknown and I4
		if (!(context is GeneralLogicTreeContext))
		{
			return;
		}
		EGeneralContextType? type = context.Type;
		if (!type.HasValue || type != EGeneralContextType.GeneralLogicTree)
		{
			return;
		}
		BehaviorNodeBase node = Blackboard.GetNode(((GeneralLogicTreeContext)context).NodeId);
		if (!(node is ChildQuestNodeBase node2) || !node.ContainTag(EBehaviorTreeTag.CanShow) || node.ContainTag(EBehaviorTreeTag.HideTrackExpression))
		{
			return;
		}
		bool flag2;
		if (reason == ENodeStatusUpdateReason.Recover)
		{
			bool flag = newStatus - 2 <= 1;
			flag2 = flag;
		}
		else
		{
			flag2 = (node.ShowTipBeforeEnterActions && (int)newStatus == 2) || (!node.ShowTipBeforeEnterActions && (int)newStatus == 3);
		}
		bool flag3 = (int)newStatus == 4;
		TrackMarkController.UpdateOnChildQuestNodeStatusChange(node2, flag2, flag3);
		CheckPointEffectController.UpdateOnChildQuestNodeStatusChange(node2, flag2, flag3);
		TrackEffectController.UpdateOnChildQuestNodeStatusChange(node2, flag2, flag3);
		if (Blackboard.IsBindingLevelPlayTrack)
		{
			EnableTrack(bTrack: false);
		}
		if (Blackboard.IsTrackBoundToParent && (flag2 | flag3))
		{
			global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(Blackboard.BoundParentTreeId.Value);
			if (behaviorTree != null && behaviorTree.BindingExpressionHolder?.GetCurFocusLevelPlayId() == Blackboard.TreeConfigId)
			{
				behaviorTree.BindingExpressionHolder?.OnBindingNodeTrackMarkUpdate();
			}
		}
	}

	private void OnNodeSuspend(long treeId, int nodeId, EBehaviorTreeSuspendType suspendType)
	{
		if (Blackboard.TreeIncId == treeId)
		{
			TrackTextController.OnSuspend(nodeId, suspendType);
			TrackMarkController.OnSuspend(suspendType);
		}
	}

	private void OnNodeCancelSuspend(long treeId)
	{
		if (Blackboard.TreeIncId == treeId)
		{
			TrackTextController.OnCancelSuspend();
			TrackMarkController.OnCancelSuspend();
		}
	}

	private void OnBattleViewActive()
	{
		TrackEffectController.OnBattleViewActive();
	}

	private void OnBattleViewHide()
	{
		TrackEffectController.OnBattleViewHide();
	}

	private void OnNodeProgressChanged(GeneralContext context, ChildQuestNodeProgress progress)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		if (!(context is GeneralLogicTreeContext generalLogicTreeContext))
		{
			return;
		}
		EGeneralContextType? type = context.Type;
		if (!type.HasValue || type != EGeneralContextType.GeneralLogicTree || progress == null || generalLogicTreeContext.TreeIncId != Blackboard.TreeIncId)
		{
			return;
		}
		IReadOnlyList<int> readOnlyList = null;
		ProgressOneofCase progressCase = progress.ProgressCase;
		if ((int)progressCase <= 3)
		{
			if ((int)progressCase != 1)
			{
				if ((int)progressCase == 3)
				{
					List<int> list = new List<int>();
					readOnlyList = list;
					foreach (MonsterCreatorProgressSlot slot in progress.MonsterCreator.Slots)
					{
						list.AddRange((IEnumerable<int>)slot.KillMonIds);
					}
				}
			}
			else
			{
				readOnlyList = (IReadOnlyList<int>)progress.Kill.MonId;
			}
		}
		else if ((int)progressCase != 6)
		{
			if ((int)progressCase == 8)
			{
				readOnlyList = (IReadOnlyList<int>)progress.EntityStateList.EntityId;
			}
		}
		else
		{
			readOnlyList = (IReadOnlyList<int>)progress.Interact.NpcId;
		}
		NodeTrackMark nodeTrackMarkCreator = TrackMarkController.GetNodeTrackMarkCreator(generalLogicTreeContext.NodeId);
		if (readOnlyList != null)
		{
			nodeTrackMarkCreator?.OnNodeProgressChanged(readOnlyList);
		}
	}

	private void OnBtApplyExpressionOccupation(long treeIncId)
	{
		bool bSelf = Blackboard.TreeIncId == treeIncId;
		TrackTextController.OnBtApplyExpressionOccupation(bSelf);
		TrackMarkController.OnBtApplyExpressionOccupation(bSelf);
		TrackEffectController.OnBtApplyExpressionOccupation(bSelf);
		CheckPointEffectController.OnBtApplyExpressionOccupation(bSelf);
	}

	private void OnBtReleaseExpressionOccupation(long treeIncId)
	{
		bool bSelf = Blackboard.TreeIncId == treeIncId;
		TrackTextController.OnBtReleaseExpressionOccupation(bSelf);
		TrackMarkController.OnBtReleaseExpressionOccupation(bSelf);
		TrackEffectController.OnBtReleaseExpressionOccupation(bSelf);
		CheckPointEffectController.OnBtReleaseExpressionOccupation(bSelf);
	}

	private double CalculateTrackDistance(Vector playerLocation, Vector trackPosition)
	{
		return Math.Round(Vector.Distance(trackPosition, playerLocation) * 0.009999999776482582);
	}
}
