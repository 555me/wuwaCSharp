public class DangoMonopolyRoundRewardItemData : IDangoMonopolyRoundRewardItemData
{
	public bool IsReceived { get; set; }

	public bool IsCanReceived { get; set; }

	public int ItemId { get; set; }

	public int Count { get; set; }

	public int BoardId { get; set; }

	public bool IsCurrent { get; set; }

	public int Position { get; set; }
}
