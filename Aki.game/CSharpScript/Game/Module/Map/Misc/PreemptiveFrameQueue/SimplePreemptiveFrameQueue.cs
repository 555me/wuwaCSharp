using System.Collections.Generic;

namespace CSharpScript.Game.Module.Map.Misc.PreemptiveFrameQueue;

public class SimplePreemptiveFrameQueue
{
	protected readonly List<IPreemptiveFrameTask> Tasks = new List<IPreemptiveFrameTask>();

	private IPreemptiveFrameTask? CurrentTask;

	private int FrameExecuteTaskCounter;

	protected bool EnableFlush;

	private int FrameCounter;

	public int PerFrameTaskLimit { get; }

	public int ExecuteFrameInterval { get; }

	protected bool OnExecutionInterval => FrameCounter < ExecuteFrameInterval;

	public SimplePreemptiveFrameQueue(int perFrameTaskLimit, int executeFrameInterval = 0)
	{
		PerFrameTaskLimit = perFrameTaskLimit;
		ExecuteFrameInterval = executeFrameInterval;
		FrameCounter = ExecuteFrameInterval;
	}

	public virtual void AddTask(IPreemptiveFrameTask task)
	{
		int i;
		for (i = 0; i < Tasks.Count && Tasks[i].Priority < task.Priority; i++)
		{
		}
		Tasks.Insert(i, task);
		if (IsTaskComplete() && !OnExecutionInterval)
		{
			FrameCounter = ExecuteFrameInterval;
		}
	}

	public void CancelTask(IPreemptiveFrameTask task)
	{
		int num = Tasks.IndexOf(task);
		if (num > -1)
		{
			task.Cancel?.Invoke();
			Tasks.RemoveAt(num);
		}
	}

	public void Process()
	{
		if (OnExecutionInterval)
		{
			FrameCounter++;
			return;
		}
		if (FrameCounter >= ExecuteFrameInterval)
		{
			FrameCounter = 0;
		}
		if (!IsTaskComplete())
		{
			CurrentTask.FrameExecute?.Invoke();
			return;
		}
		FrameExecuteTaskCounter = 0;
		while (Tasks.Count > 0 && FrameExecuteTaskCounter < PerFrameTaskLimit)
		{
			CurrentTask = ShiftNextTask();
			if (CurrentTask != null)
			{
				CurrentTask.Execute();
				if (!EnableFlush)
				{
					FrameExecuteTaskCounter++;
				}
				if (!IsTaskComplete())
				{
					break;
				}
				OnTaskComplete(CurrentTask);
			}
		}
		if (Tasks.Count == 0)
		{
			CurrentTask = null;
		}
		if (FrameExecuteTaskCounter != 0)
		{
			OnLateExecuteTasksFrame();
		}
	}

	protected virtual IPreemptiveFrameTask? ShiftNextTask()
	{
		if (Tasks.Count > 0)
		{
			IPreemptiveFrameTask result = Tasks[0];
			Tasks.RemoveAt(0);
			return result;
		}
		return null;
	}

	protected virtual void OnTaskComplete(IPreemptiveFrameTask task)
	{
	}

	protected virtual void OnLateExecuteTasksFrame()
	{
	}

	protected bool IsTaskComplete()
	{
		if (CurrentTask != null)
		{
			return CurrentTask.IsComplete?.Invoke() ?? true;
		}
		return true;
	}

	public virtual void Dispose()
	{
		CurrentTask?.Cancel?.Invoke();
		CurrentTask = null;
		Tasks.Clear();
	}
}
