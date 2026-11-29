using System;

namespace CSharpScript.Game.LevelGamePlay.Common.GameplayAction;

public abstract class GameplayAction
{
	protected bool IsLoopInner;

	private bool IsFinishInner;

	private Action? OnActionFinish;

	protected virtual bool NeedTickInner => false;

	public void ExecuteAction(Action onFinish)
	{
		OnActionFinish = onFinish;
		OnExecuteAction();
	}

	public bool IsFinish()
	{
		return IsFinishInner;
	}

	public bool IsLoop()
	{
		return IsLoopInner;
	}

	public bool NeedTick()
	{
		return NeedTickInner;
	}

	public virtual void TickAction(float delta)
	{
	}

	public void InterruptAction()
	{
		OnInterruptAction();
		IsFinishInner = true;
	}

	protected abstract void OnExecuteAction();

	protected abstract void OnInterruptAction();

	protected void FinishExecute()
	{
		IsFinishInner = true;
		OnActionFinish?.Invoke();
	}
}
