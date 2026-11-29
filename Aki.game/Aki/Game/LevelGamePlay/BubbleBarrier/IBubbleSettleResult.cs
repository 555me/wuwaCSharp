namespace Aki.Game.LevelGamePlay.BubbleBarrier;

public interface IBubbleSettleResult
{
	int MatchCount { get; set; }

	int DisconnectCount { get; set; }

	int BoundaryCount { get; set; }

	int RemainCount { get; set; }
}
