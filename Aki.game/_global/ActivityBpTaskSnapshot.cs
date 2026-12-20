using System.Runtime.CompilerServices;
using Aki.Protocol;

public class ActivityBpTaskSnapshot
{
	public int Id { get; }

	public int Current { get; }

	public int Target { get; }

	public ConditionTaskState Status
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public int FinishTimes { get; }

	public int TotalFinishTimes { get; }

	public ActivityBpTaskSnapshot(ConditionTask task)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Id = task.Id;
		Current = task.Current;
		Target = task.Target;
		Status = task.Status;
		FinishTimes = task.FinishTimes;
		TotalFinishTimes = task.TotalFinishTimes;
	}

	private ActivityBpTaskSnapshot(ConditionTask update, ActivityBpTaskSnapshot previous)
		: this(update)
	{
		if (update.TotalFinishTimes == 0)
		{
			FinishTimes = previous.FinishTimes;
			TotalFinishTimes = previous.TotalFinishTimes;
		}
	}

	private ActivityBpTaskSnapshot(ActivityBpTaskSnapshot source, ConditionTaskState status)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Id = source.Id;
		Current = source.Current;
		Target = source.Target;
		Status = status;
		FinishTimes = source.FinishTimes;
		TotalFinishTimes = source.TotalFinishTimes;
	}

	internal ActivityBpTaskSnapshot WithProgressUpdate(ConditionTask update)
	{
		return new ActivityBpTaskSnapshot(update, this);
	}

	internal ActivityBpTaskSnapshot WithStatus(ConditionTaskState status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (Status != status)
		{
			return new ActivityBpTaskSnapshot(this, status);
		}
		return this;
	}
}
