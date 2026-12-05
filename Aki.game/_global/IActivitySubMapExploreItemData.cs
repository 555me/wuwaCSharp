public interface IActivitySubMapExploreItemData
{
	int TaskId { get; set; }

	string RewardDesc { get; set; }

	int RewardItemId { get; set; }

	int? RewardItemCount { get; set; }

	bool IsComplete { get; set; }

	bool IsCanGet { get; set; }

	bool IsRunning { get; set; }
}
