using System;
using System.Collections.Generic;
using Aki.Config;

public class SplashScreenQueue
{
	public List<SplashScreenTask> TaskQueue = new List<SplashScreenTask>();

	private SplashScreenTask? CurrentRunningTask;

	private bool IsShowLongTask;

	private int? LongTaskMaxNum;

	private int FinishedInQueueLongTaskNum;

	public void EnQueue(SplashScreenTask task)
	{
		if (CurrentRunningTask != null && CurrentRunningTask.SourceModule == task.SourceModule)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("TaskSourceModule", task.SourceModule);
			buffer[1] = ("Status", task.Status);
			instance.Info((ELogModule)268, (ELogAuthor)72, "[SplashScreenTask] 任务重复添加", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (IsTaskInQueue(task))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("TaskSourceModule", task.SourceModule);
			buffer2[1] = ("Status", task.Status);
			instance2.Info((ELogModule)268, (ELogAuthor)72, "[SplashScreenTask] 任务重复添加", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			TaskQueue.Add(task);
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("TaskSourceModule", task.SourceModule);
			buffer3[1] = ("Status", task.Status);
			instance3.Info((ELogModule)268, (ELogAuthor)72, "[SplashScreenTask] 添加任务", (ReadOnlySpan<(string, object)>)buffer3);
		}
	}

	public void ProcessQueueSingle()
	{
		if (IsSplashScreenTaskRunning())
		{
			Log.Instance.Info((ELogModule)268, (ELogAuthor)72, "有其他开屏任务正在进行中", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (TaskQueue == null || TaskQueue.Count == 0)
		{
			Log.Instance.Info((ELogModule)268, (ELogAuthor)72, "开屏任务队列为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!LongTaskMaxNum.HasValue)
		{
			LongTaskMaxNum = ConfigCommonParamById.GetIntConfig("LongTaskMaxNum") ?? 1;
		}
		CurrentRunningTask = TaskQueue[0];
		TaskQueue.RemoveAt(0);
		SplashScreenTask? currentRunningTask = CurrentRunningTask;
		if (currentRunningTask != null && currentRunningTask.SplashScreenTimeType == ESplashScreenTimeType.Long)
		{
			bool needInLongQueue = CurrentRunningTask.NeedInLongQueue;
			if ((needInLongQueue && FinishedInQueueLongTaskNum >= LongTaskMaxNum) || (!needInLongQueue && IsShowLongTask))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("TaskSourceModule", CurrentRunningTask.SourceModule);
				buffer[1] = ("Status", CurrentRunningTask.Status);
				instance.Info((ELogModule)268, (ELogAuthor)72, "[SplashScreenTask] 长任务已达上限，跳过执行", (ReadOnlySpan<(string, object)>)buffer);
				CurrentRunningTask = null;
				ProcessQueueSingle();
				return;
			}
			if (needInLongQueue)
			{
				FinishedInQueueLongTaskNum++;
			}
			IsShowLongTask = true;
		}
		if (CurrentRunningTask != null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("TaskSourceModule", CurrentRunningTask.SourceModule);
			buffer2[1] = ("Status", CurrentRunningTask.Status);
			instance2.Info((ELogModule)268, (ELogAuthor)72, "[SplashScreenTask] 任务开始执行", (ReadOnlySpan<(string, object)>)buffer2);
			CurrentRunningTask.Run();
		}
	}

	public bool FinishTask(ESplashScreenSourceModuleType taskSourceModule = ESplashScreenSourceModuleType.None)
	{
		if (CurrentRunningTask == null)
		{
			Log.Instance.Info((ELogModule)268, (ELogAuthor)72, "[SplashScreenTask] 当前没有正在执行的任务", new ReadOnlySpan<(string, object)>(("finishTaskSourceModule", (object)taskSourceModule)));
			return false;
		}
		if (taskSourceModule != ESplashScreenSourceModuleType.None && taskSourceModule != CurrentRunningTask.SourceModule)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("finishTaskSourceModule", taskSourceModule);
			buffer[1] = ("curTaskSourceModule", CurrentRunningTask?.SourceModule);
			instance.Info((ELogModule)268, (ELogAuthor)72, "[SplashScreenTask] 当前执行任务名称与参数名称不一致，结束任务失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (CurrentRunningTask != null)
		{
			CurrentRunningTask.FinishTask();
			CurrentRunningTask = null;
		}
		return true;
	}

	public void ProcessQueue()
	{
		TaskQueue.Sort((SplashScreenTask taskA, SplashScreenTask taskB) =>
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			if (taskA.Type == ESplashScreenType.Other || taskB.Type == ESplashScreenType.Other)
			{
				if (taskA.Type != ESplashScreenType.Other)
				{
					return -1;
				}
				return 1;
			}
			SplashScreen value = ConfigSplashScreenById.GetConfig((int)taskA.SourceModule, true).Value;
			SplashScreen value2 = ConfigSplashScreenById.GetConfig((int)taskB.SourceModule, true).Value;
			if (value.Type != value2.Type)
			{
				if (value.Type != 1)
				{
					return -1;
				}
				return 1;
			}
			return (value.InLongTaskQueue != value2.InLongTaskQueue) ? (value2.InLongTaskQueue ? 1 : (-1)) : (value2.Priority - value.Priority);
		});
		ProcessQueueSingle();
	}

	public bool IsSplashScreenTaskRunning()
	{
		if (CurrentRunningTask != null)
		{
			return true;
		}
		return false;
	}

	public bool IsTaskInQueue(SplashScreenTask task)
	{
		foreach (SplashScreenTask item in TaskQueue)
		{
			if (item.SourceModule == task.SourceModule)
			{
				return true;
			}
		}
		return false;
	}

	public void ClearAllTask()
	{
		if (CurrentRunningTask != null)
		{
			CurrentRunningTask.FailTask();
			CurrentRunningTask = null;
		}
		foreach (SplashScreenTask item in TaskQueue)
		{
			item.CancelTask();
		}
		TaskQueue = new List<SplashScreenTask>();
	}
}
