using System;

namespace Aki.Game.LevelGamePlay.BubbleBarrier;

public class BubbleSettleHandler : IBubbleSettleHandler
{
	public required Action<int> OnBubbleAttached { get; set; }

	public required Action<int[], int[]?, int, BubbleBarrierDefine.EBubbleEliminateReason> RemoveBatch { get; set; }
}
