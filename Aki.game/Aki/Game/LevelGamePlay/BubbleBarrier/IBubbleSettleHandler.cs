using System;

namespace Aki.Game.LevelGamePlay.BubbleBarrier;

public interface IBubbleSettleHandler
{
	Action<int> OnBubbleAttached { get; set; }

	Action<int[], int[]?, int, BubbleBarrierDefine.EBubbleEliminateReason> RemoveBatch { get; set; }
}
