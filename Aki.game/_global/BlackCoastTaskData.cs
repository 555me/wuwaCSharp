using System;
using System.Collections.Generic;

public class BlackCoastTaskData
{
	public EActivityTaskState Status = EActivityTaskState.Active;

	public int Current;

	public int Target;

	public int JumpId;

	public int SortId;

	public string TitleTextId = "";

	public List<TItem> RewardList = new List<TItem>();

	public Action<int>? ReceiveDelegate;

	public int TaskId { get; private set; }

	public bool IsFinished => Status != EActivityTaskState.Active;

	public bool IsTaken => Status == EActivityTaskState.FinishedAndClaimed;

	public BlackCoastTaskData(int taskId)
	{
		TaskId = taskId;
	}
}
