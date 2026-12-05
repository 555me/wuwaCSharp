using System;
using CSharpScript.Game.Module.ActivityGamePlay.CommonFSMManager;

namespace CSharpScript.Game.Module.SolarSchool;

public abstract class SolarSchoolTaskStateBase : ActivityGameplayTurnStateBase<ESolarSchoolStageStateType>
{
	private bool PendingClosePresentView;

	protected bool IsActive { get; private set; }

	protected SolarSchoolTaskBase? CurrentTask { get; private set; }

	public bool HasRunningTask => GetRunningTask() != null;

	public sealed override void Enter(ESolarSchoolStageStateType? prev)
	{
		IsActive = true;
		CurrentTask = null;
		PendingClosePresentView = false;
		OnEnterState(prev);
	}

	public sealed override void Exit(ESolarSchoolStageStateType? next)
	{
		AbortCurrentTask();
		IsActive = false;
		PendingClosePresentView = false;
		OnExitState(next);
	}

	public override void Tick(float delta)
	{
		CurrentTask?.Tick(delta);
		TryClosePresentView();
	}

	private void TryClosePresentView()
	{
		if (PendingClosePresentView)
		{
			PendingClosePresentView = false;
			if (CurrentTask == null || !CurrentTask.HandlerHasWork)
			{
				SolarSchoolGamePlayModel.Instance.CloseFinishedPresentView();
			}
		}
	}

	protected void RunTask(SolarSchoolTaskBase task)
	{
		CurrentTask = task;
		task.BindCompleteCallBack(OnCurrentTaskComplete);
		task.BindPresentViewCloseRequestCallback(OnPresentViewCloseRequest);
		task.Execute();
	}

	private void OnPresentViewCloseRequest()
	{
		PendingClosePresentView = true;
	}

	private void OnCurrentTaskComplete(int taskId, Action? preExecuteNextCallback)
	{
		if (CurrentTask == null || CurrentTask.TaskId != taskId)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] OnTaskFinish 任务不匹配", new ReadOnlySpan<(string, object)>(("taskId", (object)taskId)));
			return;
		}
		CurrentTask = null;
		preExecuteNextCallback?.Invoke();
		if (IsActive)
		{
			OnTaskFinish(taskId);
		}
	}

	public void AbortCurrentTask()
	{
		if (CurrentTask != null)
		{
			CurrentTask.ForceFinish();
			CurrentTask = null;
		}
	}

	protected abstract void OnEnterState(ESolarSchoolStageStateType? prev);

	protected abstract void OnTaskFinish(int taskId);

	protected virtual void OnExitState(ESolarSchoolStageStateType? next)
	{
	}

	public virtual bool CanPlayerFreeChoose()
	{
		return true;
	}

	public SolarSchoolTaskBase? GetRunningTask()
	{
		if (!IsActive || CurrentTask == null || !CurrentTask.IsExecuting)
		{
			return null;
		}
		return CurrentTask;
	}

	public bool TryPushActionToCurrentTask(SolarSchoolActionBase action)
	{
		if (!IsActive || CurrentTask == null)
		{
			return false;
		}
		if (!CurrentTask.TryPushAction(action))
		{
			return false;
		}
		SolarSchoolGamePlayModel.Instance.TimeData.SyncDisplaySlot();
		return true;
	}
}
