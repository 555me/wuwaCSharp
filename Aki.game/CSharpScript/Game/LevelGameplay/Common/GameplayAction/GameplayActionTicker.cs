using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.Common.GameplayAction;

public class GameplayActionTicker
{
	protected readonly List<GameplayAction> ActionList = new List<GameplayAction>();

	public virtual void PushAction(GameplayAction action)
	{
		ActionList.Add(action);
	}

	public virtual void TickAction(float delta)
	{
		int num = 0;
		while (num < ActionList.Count)
		{
			GameplayAction gameplayAction = ActionList[num];
			if (gameplayAction.IsFinish())
			{
				ActionList.RemoveAt(num);
				continue;
			}
			gameplayAction.TickAction(delta);
			num++;
		}
	}

	public virtual void Clear()
	{
		ActionList.Clear();
	}
}
