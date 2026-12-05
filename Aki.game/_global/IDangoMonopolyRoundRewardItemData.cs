public interface IDangoMonopolyRoundRewardItemData
{
	bool IsReceived { get; }

	bool IsCanReceived { get; }

	int ItemId { get; }

	int Count { get; }

	int BoardId { get; }

	bool IsCurrent { get; }

	int Position { get; }
}
