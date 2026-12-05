using System.Collections.Generic;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowParallelAction : LevelFlowActionBase
{
	private List<LevelFlowActionBase> Actions = new List<LevelFlowActionBase>();

	private readonly HashSet<LevelFlowActionBase> FinishActionSet = new HashSet<LevelFlowActionBase>();

	public LevelFlowParallelAction Init(List<LevelFlowActionBase> actions)
	{
		Actions = actions;
		return this;
	}

	protected override void OnExecute()
	{
		if (Actions.Count <= 0)
		{
			FinishExecute(isSuccess: true);
			return;
		}
		FinishActionSet.Clear();
		foreach (LevelFlowActionBase action in Actions)
		{
			action.BindCompleteCallBack(OnActionComplete);
			action.Execute();
		}
	}

	protected override void OnTick(float deltaTime)
	{
		foreach (LevelFlowActionBase action in Actions)
		{
			action.Tick(deltaTime);
		}
	}

	private void OnActionComplete(LevelFlowActionBase action, bool isSuccess)
	{
		if (!isSuccess)
		{
			FinishExecute(isSuccess: false);
			return;
		}
		FinishActionSet.Add(action);
		if (FinishActionSet.Count >= Actions.Count)
		{
			FinishExecute(isSuccess: true);
		}
	}

	protected override void OnReset()
	{
		foreach (LevelFlowActionBase action in Actions)
		{
			action.Reset();
		}
		FinishActionSet.Clear();
	}
}
