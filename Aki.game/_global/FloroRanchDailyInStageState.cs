using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class FloroRanchDailyInStageState(FloroRanchStageFsm stageFsm) : FloroRanchStateBase(stageFsm)
{
	private readonly List<FloroRanchDailyTaskBase> TaskList = new List<FloroRanchDailyTaskBase>();

	private FloroRanchDailyTaskBase? CurrentTask;

	protected override void OnEnter()
	{
		List<FloroRanchPlayTask> dailyTaskList = FloroRanchGamePlayModel.Instance.GetDailyTaskList();
		UpdateTaskList(dailyTaskList);
		TryExecuteTask();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<FloroRanchPlayTask>>(EEventName.OnFloroRanchNextDayTaskRefresh, OnFloroRanchNextDayTaskRefresh);
		EventSystem.Instance.Add<IReadOnlyList<FloroRanchPlayTask>>(EEventName.OnFloroRanchInsertTask, OnFloroRanchInsertTask);
	}

	private void UpdateTaskList(IReadOnlyList<FloroRanchPlayTask> taskList)
	{
		foreach (FloroRanchPlayTask task in taskList)
		{
			FloroRanchDailyTaskBase item = CreateTask(task);
			TaskList.Add(item);
		}
	}

	private void InsertTaskList(IReadOnlyList<FloroRanchPlayTask> taskList)
	{
		List<FloroRanchDailyTaskBase> list = new List<FloroRanchDailyTaskBase>();
		foreach (FloroRanchPlayTask task in taskList)
		{
			FloroRanchDailyTaskBase item = CreateTask(task);
			list.Add(item);
		}
		list.Reverse();
		foreach (FloroRanchDailyTaskBase item2 in list)
		{
			TaskList.Insert(0, item2);
		}
		if (list.Count > 0)
		{
			if (CurrentTask != null && !CurrentTask.IsPause)
			{
				CurrentTask.Pause();
			}
			CurrentTask = null;
		}
	}

	private void TryExecuteTask()
	{
		if (IsActive && CurrentTask == null)
		{
			int count = TaskList.Count;
			CurrentTask = ((count > 0) ? TaskList[0] : null);
			if (CurrentTask == null)
			{
				OnDayAllTaskFinish();
			}
			else if (CurrentTask.IsPause)
			{
				CurrentTask.Resume();
			}
			else if (!CurrentTask.IsExecuting)
			{
				CurrentTask.Execute();
			}
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnFloroRanchNextDayTaskRefresh, (Delegate)new Action<IReadOnlyList<FloroRanchPlayTask>>(OnFloroRanchNextDayTaskRefresh));
		EventSystem.Instance.Remove(EEventName.OnFloroRanchInsertTask, (Delegate)new Action<IReadOnlyList<FloroRanchPlayTask>>(OnFloroRanchInsertTask));
	}

	protected override void OnExit()
	{
		if (CurrentTask != null)
		{
			CurrentTask.ForceFinish();
			CurrentTask = null;
		}
	}

	private void OnTaskFinish(int taskId, Action preExcuteNextCallback)
	{
		if (CurrentTask == null)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "OnTaskFinish 当前任务不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (CurrentTask.TaskId != taskId)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "OnTaskFinish 任务id不匹配", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TaskList.RemoveAt(0);
		CurrentTask = null;
		preExcuteNextCallback?.Invoke();
		TryExecuteTask();
	}

	private void OnFloroRanchNextDayTaskRefresh(IReadOnlyList<FloroRanchPlayTask> taskList)
	{
		UpdateTaskList(taskList);
		TryExecuteTask();
	}

	private void OnFloroRanchInsertTask(IReadOnlyList<FloroRanchPlayTask> taskList)
	{
		InsertTaskList(taskList);
		TryExecuteTask();
	}

	private void OnDayAllTaskFinish()
	{
		FloroRanchEntityActionSystem.DayEnd();
	}

	private FloroRanchDailyTaskBase CreateTask(FloroRanchPlayTask taskData)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected I4, but got Unknown
		FloroRanchDailyTaskBase floroRanchDailyTaskBase = null;
		FloroRanchPlayTaskType taskType = taskData.TaskType;
		floroRanchDailyTaskBase = (int)taskType switch
		{
			0 => new FloroRanchDayStartTask(taskData.DayStart), 
			1 => new FloroRanchDayActionSettleTask(taskData.UnitActions), 
			2 => new FloroRanchRandomEventTask(taskData.FloroRanchPlayEvent), 
			4 => new FloroRanchGachaTask(taskData.Gacha), 
			3 => new FloroRanchShopTask(taskData.Shop), 
			5 => new FloroRanchStageStartTask(taskData.StageStart), 
			6 => new FloroRanchStageEndTask(taskData.StageEnd), 
			7 => new FloroRanchDaySalarySettleTask(taskData.WageSettleTask), 
			_ => new FloroRanchDailyTaskBase(), 
		};
		floroRanchDailyTaskBase.BindCompleteCallBack(OnTaskFinish);
		return floroRanchDailyTaskBase;
	}

	public bool IsExecutingTask()
	{
		return CurrentTask != null;
	}
}
