using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Guarantee;

namespace CSharpScript.Game.Module.GeneralLogicTree.ControllerAssistant;

public class GuaranteeAssistant : ControllerAssistantBase
{
	protected override void OnDestroy()
	{
	}

	public override void OnAddEvents()
	{
		EventSystem.Instance.Add<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.AddGuaranteeAction, AddGuaranteeAction);
		EventSystem.Instance.Add<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.RemGuaranteeAction, RemGuaranteeAction);
		EventSystem.Instance.Add<long, ETreeRemoveReason>(EEventName.OnGeneralLogicTreeRemove, OnGeneralLogicTreeRemove);
		EventSystem.Instance.Add<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeNodeStatusChange, OnNodeStatusUpdate);
		EventSystem.Instance.Add<long, int, EBehaviorTreeSuspendType>(EEventName.GeneralLogicTreeSuspend, OnGeneralLogicTreeSuspend);
	}

	public override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.AddGuaranteeAction, AddGuaranteeAction);
		EventSystem.Instance.Remove<string, GeneralContext, GuaranteeActionInfo, bool?>(EEventName.RemGuaranteeAction, RemGuaranteeAction);
		EventSystem.Instance.Remove<long, ETreeRemoveReason>(EEventName.OnGeneralLogicTreeRemove, OnGeneralLogicTreeRemove);
		EventSystem.Instance.Remove<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeNodeStatusChange, OnNodeStatusUpdate);
		EventSystem.Instance.Remove<long, int, EBehaviorTreeSuspendType>(EEventName.GeneralLogicTreeSuspend, OnGeneralLogicTreeSuspend);
	}

	private void AddGuaranteeAction(string instigatorName, GeneralContext? instigatorContext, GuaranteeActionInfo guaranteeActionInfo, bool? bNeedGuaranteeInQuest = false)
	{
		GeneralContext generalContext = instigatorContext;
		if (instigatorContext is DynamicInteractContext dynamicInteractContext)
		{
			generalContext = dynamicInteractContext.FinalContext;
		}
		if (generalContext is GeneralLogicTreeContext { TreeIncId: not 0L } generalLogicTreeContext)
		{
			global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(generalLogicTreeContext.TreeIncId);
			if (behaviorTree != null)
			{
				EActionFilterMode actionFilterMode = GuaranteeActionCenter.Instance.GetActionFilterMode(guaranteeActionInfo.Name);
				behaviorTree.AddGuaranteeActionInfo(instigatorName, generalLogicTreeContext.NodeId, guaranteeActionInfo, actionFilterMode);
			}
		}
	}

	private void RemGuaranteeAction(string instigatorName, GeneralContext? instigatorContext, GuaranteeActionInfo guaranteeActionInfo, bool? bNeedGuaranteeInQuest = false)
	{
		GeneralContext generalContext = instigatorContext;
		if (instigatorContext is DynamicInteractContext dynamicInteractContext)
		{
			generalContext = dynamicInteractContext.FinalContext;
		}
		if (generalContext is GeneralLogicTreeContext { TreeIncId: not 0L } generalLogicTreeContext)
		{
			global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(generalLogicTreeContext.TreeIncId);
			if (behaviorTree != null)
			{
				EActionFilterMode actionFilterMode = GuaranteeActionCenter.Instance.GetActionFilterMode(guaranteeActionInfo.Name);
				behaviorTree.PopGuaranteeActionInfo(instigatorName, guaranteeActionInfo, actionFilterMode);
				GeneralLogicTreeModel.Instance.PopGuaranteeActionsWhenLogicTreeRemove(generalLogicTreeContext.TreeIncId, guaranteeActionInfo);
			}
		}
	}

	private void OnNodeStatusUpdate(GeneralContext context, NodeStatus oldStatus, NodeStatus newStatus, ENodeStatusUpdateReason reason)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		if (!(context is GeneralLogicTreeContext { TreeIncId: not 0L } generalLogicTreeContext))
		{
			return;
		}
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(generalLogicTreeContext.TreeIncId);
		if (behaviorTree == null)
		{
			return;
		}
		int rollbackPoint = behaviorTree.GetRollbackPoint();
		if ((int)newStatus != 2)
		{
			if (newStatus - 4 <= 1 && rollbackPoint == 0)
			{
				behaviorTree.ClearGuaranteeActions(generalLogicTreeContext.NodeId);
			}
		}
		else if (rollbackPoint != 0 && generalLogicTreeContext.NodeId == rollbackPoint)
		{
			behaviorTree.ClearGuaranteeActions();
		}
	}

	private void OnGeneralLogicTreeRemove(long treeIncId, ETreeRemoveReason removeReason)
	{
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeIncId);
		if (behaviorTree != null)
		{
			behaviorTree.ExecuteTreeGuaranteeActions(removeReason);
			Dictionary<long, List<GuaranteeActionInfo>> guaranteeActionsWhenLogicTreeRemove = GeneralLogicTreeModel.Instance.GuaranteeActionsWhenLogicTreeRemove;
			if (guaranteeActionsWhenLogicTreeRemove != null && guaranteeActionsWhenLogicTreeRemove.Remove(treeIncId, out List<GuaranteeActionInfo> value) && value.Count != 0)
			{
				GuaranteeContext context = ((removeReason == ETreeRemoveReason.TreeRollback) ? GuaranteeContext.Create(null, EGuaranteeReason.TreeRollback) : GuaranteeContext.Create(null, EGuaranteeReason.TreeDestroy));
				GuaranteeController.Instance.ExecuteActions(value, context);
			}
		}
	}

	private void OnGeneralLogicTreeSuspend(long treeId, int nodeId, EBehaviorTreeSuspendType suspendType)
	{
		global::BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeId);
		if (behaviorTree == null)
		{
			return;
		}
		foreach (int currentExecuteAction in behaviorTree.GetBlackBoard().GetCurrentExecuteActions())
		{
			LevelGeneralController.Instance.StopActionsExecute(currentExecuteAction);
		}
		behaviorTree.ExecuteTreeGuaranteeActions();
	}
}
