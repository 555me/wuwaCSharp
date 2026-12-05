using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelFlow.Action;
using CSharpScript.Game.LevelFlow.Condition;

namespace CSharpScript.Game.LevelFlow.Node;

public class LevelFlowNode : IStaticVariableResetter
{
	public readonly int NodeId;

	private static int SelfIncrementId;

	private ELevelFlowNodeState NodeStateInternal;

	private Action<LevelFlowNode, bool>? CompleteCallBack;

	private readonly LevelFlowConditionBase? Condition;

	private readonly List<LevelFlowActionBase> ActionList = new List<LevelFlowActionBase>();

	private readonly HashSet<LevelFlowActionBase> ActionSet = new HashSet<LevelFlowActionBase>();

	public ELevelFlowNodeState NodeState => NodeStateInternal;

	static LevelFlowNode()
	{
		StaticVariableRegister.RegisterAndExecute((System.Action)CreateStaticDefaultValue, (System.Action)ResetStaticDefaultValue);
	}

	public LevelFlowNode(LevelFlowConditionBase? condition, List<LevelFlowActionBase> actionList)
	{
		NodeId = SelfIncrementId++;
		Condition = condition;
		ActionList = actionList;
	}

	public void BindCompleteCallBack(Action<LevelFlowNode, bool> completeCallBack)
	{
		CompleteCallBack = completeCallBack;
	}

	public void Enter()
	{
		if (Condition != null)
		{
			NodeStateInternal = ELevelFlowNodeState.WaitingCondition;
			Condition.BindCompleteCallBack(OnConditionComplete);
			Condition.Enter();
		}
		else
		{
			NodeStateInternal = ELevelFlowNodeState.RunningAction;
			ExecuteActionList();
		}
	}

	public void Exit()
	{
		CompleteCallBack = null;
	}

	public void Tick(float deltaTime)
	{
		if (NodeState == ELevelFlowNodeState.WaitingCondition)
		{
			Condition.Tick(deltaTime);
		}
		else
		{
			if (NodeState != ELevelFlowNodeState.RunningAction)
			{
				return;
			}
			foreach (LevelFlowActionBase item in ActionSet)
			{
				item.Tick(deltaTime);
			}
		}
	}

	public void Reset()
	{
		if (NodeState == ELevelFlowNodeState.Idle)
		{
			return;
		}
		if (NodeState == ELevelFlowNodeState.WaitingCondition)
		{
			Condition?.Reset();
			return;
		}
		Condition?.Reset();
		foreach (LevelFlowActionBase action in ActionList)
		{
			action.Reset();
		}
	}

	private void ExecuteActionList()
	{
		ActionSet.Clear();
		foreach (LevelFlowActionBase action in ActionList)
		{
			ActionSet.Add(action);
			action.BindCompleteCallBack(OnActionComplete);
		}
		foreach (LevelFlowActionBase action2 in ActionList)
		{
			action2.Execute();
		}
	}

	private void OnConditionComplete(bool isSuccess)
	{
		if (isSuccess)
		{
			NodeStateInternal = ELevelFlowNodeState.RunningAction;
			ExecuteActionList();
		}
		else
		{
			NodeStateInternal = ELevelFlowNodeState.Failure;
			CompleteCallBack?.Invoke(this, arg2: false);
		}
	}

	private void OnActionComplete(LevelFlowActionBase action, bool isSuccess)
	{
		if (isSuccess)
		{
			ActionSet.Remove(action);
			if (ActionSet.Count == 0)
			{
				NodeStateInternal = ELevelFlowNodeState.Success;
				CompleteCallBack?.Invoke(this, arg2: true);
			}
		}
		else
		{
			NodeStateInternal = ELevelFlowNodeState.Failure;
			CompleteCallBack?.Invoke(this, arg2: false);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}
}
