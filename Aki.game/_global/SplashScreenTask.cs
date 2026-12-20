using System;
using Aki.Config;

public class SplashScreenTask
{
	private ESplashScreenTaskStatus StatusInternal;

	public ESplashScreenTimeType SplashScreenTimeType;

	public bool NeedInLongQueue;

	private readonly Action RunHandle;

	public readonly ESplashScreenSourceModuleType SourceModule;

	public readonly ESplashScreenType Type;

	public ESplashScreenTaskStatus Status => StatusInternal;

	public SplashScreenTask(ESplashScreenSourceModuleType sourceModule, ESplashScreenType type, Action runHandle)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		SourceModule = sourceModule;
		Type = type;
		RunHandle = runHandle;
		if (Type == ESplashScreenType.Config)
		{
			SplashScreen value = ConfigSplashScreenById.GetConfig((int)SourceModule, true).Value;
			SplashScreenTimeType = (ESplashScreenTimeType)value.Type;
			NeedInLongQueue = SplashScreenTimeType == ESplashScreenTimeType.Long && value.InLongTaskQueue;
		}
	}

	public void Run()
	{
		if (StatusInternal != ESplashScreenTaskStatus.Pending)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("TaskSourceModule", SourceModule);
			buffer[1] = ("Status", Status);
			instance.Info((ELogModule)271, (ELogAuthor)72, "[SplashScreenTask] 任务被重复执行", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		try
		{
			StatusInternal = ESplashScreenTaskStatus.Running;
			Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "[SplashScreenTask] 任务开始执行", new ReadOnlySpan<(string, object)>(("TaskSourceModule", (object)SourceModule)));
			SplashScreenLogEvent splashScreenLogEvent = new SplashScreenLogEvent();
			splashScreenLogEvent.i_id = (int)SourceModule;
			LogReportController.Instance.LogReport(splashScreenLogEvent);
			RunHandle();
		}
		catch (Exception ex)
		{
			StatusInternal = ESplashScreenTaskStatus.Failed;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("TaskSourceModule", SourceModule);
			buffer2[1] = ("error", ex.Message);
			instance2.Info((ELogModule)271, (ELogAuthor)72, "[SplashScreenTask] 任务执行异常", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public void FinishTask()
	{
		StatusInternal = ESplashScreenTaskStatus.Completed;
		Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "[SplashScreenTask] 任务完成", new ReadOnlySpan<(string, object)>(("TaskSourceModule", (object)SourceModule)));
	}

	public void CancelTask()
	{
		StatusInternal = ESplashScreenTaskStatus.Canceled;
		Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "[SplashScreenTask] 任务取消", new ReadOnlySpan<(string, object)>(("TaskSourceModule", (object)SourceModule)));
	}

	public void FailTask()
	{
		StatusInternal = ESplashScreenTaskStatus.Failed;
		Log.Instance.Info((ELogModule)271, (ELogAuthor)72, "[SplashScreenTask] 任务失败", new ReadOnlySpan<(string, object)>(("TaskSourceModule", (object)SourceModule)));
	}
}
