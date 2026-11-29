using Aki.Protocol;

public class DiceGameRankSnapshot
{
	public int RankLevel { get; }

	public bool IsMax { get; }

	public DiceGameRankSnapshot(DiceGameRankInfo rankInfo)
	{
		RankLevel = rankInfo.RankLevel;
		IsMax = rankInfo.IsMax;
	}
}
