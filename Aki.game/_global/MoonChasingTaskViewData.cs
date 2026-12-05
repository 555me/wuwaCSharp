public class MoonChasingTaskViewData
{
	public EMoonChasingTaskType TaskType = EMoonChasingTaskType.MainLine;

	public int TargetTaskId;

	public bool IsLastTask;

	public MoonChasingTaskViewData(EMoonChasingTaskType taskType, int taskId, bool isLastTask)
	{
		TaskType = taskType;
		TargetTaskId = taskId;
		IsLastTask = isLastTask;
	}
}
