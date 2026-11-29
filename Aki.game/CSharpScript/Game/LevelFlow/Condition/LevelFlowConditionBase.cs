using System;

namespace CSharpScript.Game.LevelFlow.Condition;

public class LevelFlowConditionBase
{
	private bool IsFinished;

	private Action<bool>? CompleteCallBack;

	public void Enter()
	{
		IsFinished = false;
		OnEnter();
	}

	public void Exit()
	{
		OnExit();
		IsFinished = true;
	}

	public void Tick(float delta)
	{
		if (!IsFinished)
		{
			OnTick(delta);
		}
	}

	public void Reset()
	{
		IsFinished = false;
		OnReset();
	}

	protected void FinishExecute(bool isSuccess)
	{
		Exit();
		CompleteCallBack(isSuccess);
	}

	public void BindCompleteCallBack(Action<bool> completeCallBack)
	{
		CompleteCallBack = completeCallBack;
	}

	protected virtual void OnEnter()
	{
	}

	protected virtual void OnTick(float delta)
	{
	}

	protected virtual void OnExit()
	{
	}

	protected virtual void OnReset()
	{
	}
}
