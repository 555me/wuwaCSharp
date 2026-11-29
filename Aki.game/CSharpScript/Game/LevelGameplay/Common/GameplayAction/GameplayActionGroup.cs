using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.Common.GameplayAction;

public class GameplayActionGroup
{
	public int OwnerId;

	private readonly List<GameplayAction> ActionList = new List<GameplayAction>();

	private EActionGroupState State;

	private Action<int>? OnActionGroupFinish;

	public void PushAction(GameplayAction task)
	{
		ActionList.Add(task);
	}

	public void ExecuteActionGroup(GameplayActionTicker? ticker = null, Action<int>? onFinish = null)
	{
		State = EActionGroupState.Executing;
		foreach (GameplayAction action in ActionList)
		{
			action.ExecuteAction(CheckGroupFinish);
			if (action.NeedTick())
			{
				ticker?.PushAction(action);
			}
		}
		OnActionGroupFinish = onFinish;
		CheckGroupFinish();
	}

	public void InterruptActionGroup()
	{
		foreach (GameplayAction action in ActionList)
		{
			action.InterruptAction();
		}
		State = EActionGroupState.Finish;
	}

	public EActionGroupState GetState()
	{
		return State;
	}

	private void CheckGroupFinish()
	{
		foreach (GameplayAction action in ActionList)
		{
			if (!action.IsLoop() && !action.IsFinish())
			{
				return;
			}
		}
		foreach (GameplayAction action2 in ActionList)
		{
			if (!action2.IsFinish())
			{
				action2.InterruptAction();
			}
		}
		State = EActionGroupState.Finish;
		OnActionGroupFinish?.Invoke(OwnerId);
	}
}
