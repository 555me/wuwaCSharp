using System;
using System.Collections.Generic;

public class AvignonTaskData
{
	public Action<int>? ReceiveDelegate;

	public int TaskId { get; set; }

	public EActivityTaskState Status { get; set; } = EActivityTaskState.Active;

	public bool IsFinished => Status != EActivityTaskState.Active;

	public bool IsTaken => Status == EActivityTaskState.FinishedAndClaimed;

	public int Current { get; set; }

	public int Target { get; set; }

	public int JumpId { get; set; }

	public string TitleTextId { get; set; } = "";

	public List<TItem> RewardList { get; set; } = new List<TItem>();

	public AvignonTaskData(int taskId)
	{
		TaskId = taskId;
	}
}
