using System;

namespace CSharpScript.Game.LevelGamePlay;

public class QueuedLowPriorityAction : IQueuedLowPriorityAction
{
	public int FrameEnqueued { get; }

	public Action Action { get; }

	public QueuedLowPriorityAction(int frameEnqueued, Action action)
	{
		FrameEnqueued = frameEnqueued;
		Action = action;
	}
}
