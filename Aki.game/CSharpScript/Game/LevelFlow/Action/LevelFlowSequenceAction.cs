using System.Collections.Generic;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowSequenceAction : LevelFlowActionBase
{
	private List<LevelFlowActionBase> Actions = new List<LevelFlowActionBase>();

	private int CurrentActionIndex;

	public LevelFlowSequenceAction Init(List<LevelFlowActionBase> actions)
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
		CurrentActionIndex = 0;
		LevelFlowActionBase levelFlowActionBase = Actions[CurrentActionIndex];
		levelFlowActionBase.BindCompleteCallBack(OnActionComplete);
		levelFlowActionBase.Execute();
	}

	protected override void OnTick(float deltaTime)
	{
		Actions[CurrentActionIndex].Tick(deltaTime);
	}

	private void OnActionComplete(LevelFlowActionBase action, bool isSuccess)
	{
		if (!isSuccess)
		{
			FinishExecute(isSuccess: false);
			return;
		}
		CurrentActionIndex++;
		if (CurrentActionIndex >= Actions.Count)
		{
			FinishExecute(isSuccess: true);
			return;
		}
		LevelFlowActionBase levelFlowActionBase = Actions[CurrentActionIndex];
		levelFlowActionBase.BindCompleteCallBack(OnActionComplete);
		levelFlowActionBase.Execute();
	}

	protected override void OnReset()
	{
		CurrentActionIndex = 0;
		foreach (LevelFlowActionBase action in Actions)
		{
			action.Reset();
		}
	}
}
