using Aki.Protocol;

public interface IRacingBetsSelfRankData
{
	RacingBetsRankStatus RankStatus { get; set; }

	int RankNum { get; set; }

	int HeadIcon { get; set; }

	string Name { get; set; }

	int HitNum { get; set; }

	int CashNum { get; set; }
}
