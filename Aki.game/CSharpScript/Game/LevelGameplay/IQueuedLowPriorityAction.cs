using System;

namespace CSharpScript.Game.LevelGamePlay;

public interface IQueuedLowPriorityAction
{
	int FrameEnqueued { get; }

	Action Action { get; }
}
