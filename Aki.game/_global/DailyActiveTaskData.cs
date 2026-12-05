using System.Collections.Generic;

public class DailyActiveTaskData
{
	public List<TItem> RewardItemList = new List<TItem>();

	public int? TaskId = 0;

	public EDailyActiveState TaskState = EDailyActiveState.Unfinished;

	public int? CurrentProgress = 0;

	public int? TargetProgress = 0;

	public int Sort;

	public bool IsFunctionUnlock;
}
