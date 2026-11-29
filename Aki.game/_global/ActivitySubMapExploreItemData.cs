public class ActivitySubMapExploreItemData : IActivitySubMapExploreItemData
{
	public int TaskId { get; set; }

	public string RewardDesc { get; set; }

	public int RewardItemId { get; set; }

	public int? RewardItemCount { get; set; }

	public bool IsComplete { get; set; }

	public bool IsCanGet { get; set; }

	public bool IsRunning { get; set; }
}
