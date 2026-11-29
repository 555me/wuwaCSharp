using System;

public class WuWuTaskData
{
	public int TaskId;

	public int TaskPackId;

	public int Progress;

	public int TargetProgress;

	public EWuWuTaskState State;

	public float ProgressPercent
	{
		get
		{
			if (TargetProgress <= 0)
			{
				return 0f;
			}
			return Math.Min((float)Progress / (float)TargetProgress, 1f);
		}
	}

	public bool IsCompleted => Progress >= TargetProgress;

	public bool CanReceiveReward => State == EWuWuTaskState.Finish;

	public bool IsRewarded => State == EWuWuTaskState.Taken;
}
