public interface ITurntableReward
{
	int Id { get; set; }

	int RoundId { get; set; }

	bool IsClaimed { get; set; }

	TItem RewardItem { get; set; }

	bool IsSpecial { get; set; }
}
