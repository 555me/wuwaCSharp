using Aki.Protocol;

public class ActivityTaskData
{
	public int Id;

	public int TypeId;

	public int Current;

	public int Target = 1;

	public EActivityTaskState Status = EActivityTaskState.Active;

	public void Refresh(ConditionTask task, TChangeCallback statusChangeCallback = null)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Id = task.Id;
		Current = task.Current;
		Target = task.Target;
		EActivityTaskState status = Status;
		Status = TaskStateResolver.ConditionState[task.Status];
		statusChangeCallback?.Invoke(status != Status, status, Status);
	}

	public void Refresh(ActivityTask task, TChangeCallback statusChangeCallback = null)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Id = task.Id;
		Current = task.Current;
		Target = task.Target;
		EActivityTaskState status = Status;
		Status = TaskStateResolver.TaskState[task.Status];
		statusChangeCallback?.Invoke(status != Status, status, Status);
	}
}
