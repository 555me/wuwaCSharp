using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.Plot.FlowActions;

namespace CSharpScript.Game.Module.Plot.Flow;

public class FlowAction
{
	public EAction Type;

	public Func<FlowActionBase>? ActionFactory;

	public bool IsAutoFinish;

	public Stack<FlowActionBase>? ActionInstanceList;

	public void Init(EAction type, Func<FlowActionBase> actionFactory, bool isAutoFinished = false)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Type = type;
		ActionFactory = actionFactory;
		IsAutoFinish = isAutoFinished;
		ActionInstanceList = new Stack<FlowActionBase>();
		FlowActionBase flowActionBase = CreateAction();
		ActionInstanceList.Push(flowActionBase);
	}

	private FlowActionBase CreateAction()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		FlowActionBase flowActionBase = ActionFactory();
		flowActionBase.Type = Type;
		return flowActionBase;
	}

	public FlowActionBase GetAction()
	{
		FlowActionBase actionInner = GetActionInner();
		actionInner.Owner = this;
		return actionInner;
	}

	private FlowActionBase GetActionInner()
	{
		if (IsAutoFinish)
		{
			return ActionInstanceList.Peek();
		}
		if (ActionInstanceList.Size <= 0)
		{
			return CreateAction();
		}
		return ActionInstanceList.Pop();
	}

	public void RecycleAction(FlowActionBase action)
	{
		action.Owner = null;
		if (!IsAutoFinish)
		{
			ActionInstanceList.Push(action);
		}
	}
}
