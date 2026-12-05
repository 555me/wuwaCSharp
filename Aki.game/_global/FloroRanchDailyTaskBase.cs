using System;

public class FloroRanchDailyTaskBase : IStaticVariableResetter
{
	public readonly int TaskId;

	private static int SelfIncrementId;

	private bool IsExecute;

	private bool IsPauseInternal;

	private bool IsDataCompleteInternal;

	private Action<int, Action?> CompleteCallBack;

	public bool IsExecuting => IsExecute;

	public bool IsPause => IsPauseInternal;

	static FloroRanchDailyTaskBase()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}

	public FloroRanchDailyTaskBase()
	{
		TaskId = SelfIncrementId++;
	}

	public void BindCompleteCallBack(Action<int, Action?> completeCallBack)
	{
		CompleteCallBack = completeCallBack;
	}

	public void Execute()
	{
		IsExecute = true;
		OnAddEventListener();
		OnExecute();
	}

	public void Tick(float deltaTime)
	{
		if (IsExecute)
		{
			OnTick(deltaTime);
		}
	}

	public void Complete(Action? preExcuteNextCallback = null)
	{
		if (IsExecute)
		{
			IsExecute = false;
			OnRemoveEventListener();
			OnComplete();
			CompleteCallBack(TaskId, preExcuteNextCallback);
		}
	}

	public void AsyncComplete(Action? preExcuteNextCallback = null)
	{
		IsDataCompleteInternal = true;
		if (IsExecute && !IsPauseInternal)
		{
			Complete(preExcuteNextCallback);
		}
	}

	public void ForceFinish()
	{
		if (IsExecute)
		{
			IsExecute = false;
			OnRemoveEventListener();
		}
	}

	private bool CanComplete()
	{
		if (IsExecute && !IsPauseInternal)
		{
			return IsDataCompleteInternal;
		}
		return false;
	}

	public void Pause()
	{
		if (!IsExecute)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "Pause 任务未执行 只能暂停正在执行的任务！", new ReadOnlySpan<(string, object)>(("taskId", (object)TaskId)));
			return;
		}
		IsExecute = false;
		IsPauseInternal = true;
	}

	public void Resume()
	{
		if (!IsPauseInternal)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "Resume 任务未暂停 不能恢复！", new ReadOnlySpan<(string, object)>(("taskId", (object)TaskId)));
			return;
		}
		IsExecute = true;
		IsPauseInternal = false;
		if (CanComplete())
		{
			Complete();
		}
	}

	protected virtual void OnExecute()
	{
	}

	protected virtual void OnAddEventListener()
	{
	}

	protected virtual void OnTick(float deltaTime)
	{
	}

	protected virtual void OnRemoveEventListener()
	{
	}

	protected virtual void OnComplete()
	{
	}
}
