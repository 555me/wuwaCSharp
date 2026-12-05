using System.Collections.Generic;

public class TaskData
{
	public int TaskId;

	public EActivityTaskState Status = EActivityTaskState.Active;

	public bool IsFinished;

	public bool IsTaken;

	public string DoingTextId = string.Empty;

	public int JumpId;

	public int Current;

	public int Target;

	public string TitleTextId = string.Empty;

	public List<TItem> RewardList = new List<TItem>();

	public TaskReceive? ReceiveDelegate;

	public TaskData DeepCopy(TaskData origin)
	{
		return new TaskData
		{
			TaskId = origin.TaskId,
			Status = origin.Status,
			IsFinished = origin.IsFinished,
			IsTaken = origin.IsTaken,
			DoingTextId = origin.DoingTextId,
			JumpId = origin.JumpId,
			Current = origin.Current,
			Target = origin.Target,
			TitleTextId = origin.TitleTextId,
			RewardList = origin.RewardList,
			ReceiveDelegate = origin.ReceiveDelegate
		};
	}
}
