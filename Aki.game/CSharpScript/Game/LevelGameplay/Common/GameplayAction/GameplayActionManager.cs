using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.Common.GameplayAction;

public class GameplayActionManager
{
	private int QueueId;

	private readonly Dictionary<int, ActionGroupQueue> ActionGroupQueueMap = new Dictionary<int, ActionGroupQueue>();

	private GameplayActionTicker? ActionTicker;

	public void Init(GameplayActionTicker actionTicker)
	{
		ActionTicker = actionTicker;
	}

	public virtual void Clear()
	{
		Interrupt();
		ActionTicker = null;
	}

	public void Interrupt()
	{
		ActionTicker?.Clear();
		foreach (KeyValuePair<int, ActionGroupQueue> item in ActionGroupQueueMap)
		{
			Queue<GameplayActionGroup> queue = item.Value.Queue;
			while (queue.Size > 0)
			{
				queue.Pop().InterruptActionGroup();
			}
		}
		ActionGroupQueueMap.Clear();
	}

	protected void ExecuteActionGroups(List<GameplayActionGroup> actionGroups, Action? onAllFinish = null)
	{
		if (actionGroups.Count <= 0)
		{
			onAllFinish?.Invoke();
			return;
		}
		int num = ++QueueId;
		ActionGroupQueue actionGroupQueue = new ActionGroupQueue();
		actionGroupQueue.OnFinish = onAllFinish;
		ActionGroupQueueMap[num] = actionGroupQueue;
		foreach (GameplayActionGroup actionGroup in actionGroups)
		{
			actionGroup.OwnerId = num;
			actionGroupQueue.Queue.Push(actionGroup);
		}
		actionGroupQueue.Queue.Front.ExecuteActionGroup(ActionTicker, OnActionGroupFinish);
	}

	private void OnActionGroupFinish(int ownerId)
	{
		if (!ActionGroupQueueMap.TryGetValue(ownerId, out ActionGroupQueue value))
		{
			return;
		}
		Queue<GameplayActionGroup> queue = value.Queue;
		queue.Pop();
		if (queue.Size > 0)
		{
			queue.Front.ExecuteActionGroup(ActionTicker, OnActionGroupFinish);
			return;
		}
		if (ActionGroupQueueMap.TryGetValue(ownerId, out ActionGroupQueue value2))
		{
			value2.OnFinish?.Invoke();
		}
		ActionGroupQueueMap.Remove(ownerId);
	}
}
