namespace Aki.Game.LevelGamePlay.BubbleBarrier;

public class BubbleSettleResult : IBubbleSettleResult, IClear
{
	public required int MatchCount { get; set; }

	public required int DisconnectCount { get; set; }

	public required int BoundaryCount { get; set; }

	public required int RemainCount { get; set; }

	public bool ClearObject()
	{
		MatchCount = 0;
		DisconnectCount = 0;
		BoundaryCount = 0;
		RemainCount = 0;
		return true;
	}
}
