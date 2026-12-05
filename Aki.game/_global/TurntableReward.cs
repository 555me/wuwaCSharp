public class TurntableReward : ITurntableReward
{
	public int Id { get; set; }

	public int RoundId { get; set; }

	public bool IsClaimed { get; set; }

	public TItem RewardItem { get; set; }

	public bool IsSpecial { get; set; }
}
