using System;
using System.Collections.Generic;

namespace CSharpScript.Game.World.RemoveWait;

public sealed class EntityRemoveWaitHandler
{
	public readonly int EntityId;

	private readonly Dictionary<int, EntityRemoveWaitTaskBase> Tasks = new Dictionary<int, EntityRemoveWaitTaskBase>();

	private readonly Dictionary<EntityRemoveWaitTaskBase, int> TaskTokens = new Dictionary<EntityRemoveWaitTaskBase, int>();

	private readonly Dictionary<EntityRemoveWaitTaskBase, float> TaskElapsedMs = new Dictionary<EntityRemoveWaitTaskBase, float>();

	private IEntityRemoveWaitContext? Context;

	private bool Beginning;

	private EntityRemoveWaitFinishedCallback? FinishedCallback;

	private EEntityRemoveWaitHandlerState StateInternal;

	private EntityRemoveWaitTaskErrorCallback? TaskErrorCallback;

	private int TokenIncrement;

	private EntityRemoveWaitTimeoutCallback? TimeoutCallback;

	public EEntityRemoveWaitHandlerState State => StateInternal;

	public EntityRemoveWaitHandler(int entityId)
	{
		EntityId = entityId;
	}

	public int? RegisterTask(EntityRemoveWaitTaskBase task)
	{
		if (StateInternal == EEntityRemoveWaitHandlerState.Finishing || StateInternal == EEntityRemoveWaitHandlerState.Finished || TaskTokens.ContainsKey(task))
		{
			return null;
		}
		int num = ++TokenIncrement;
		Tasks[num] = task;
		TaskTokens[task] = num;
		TaskElapsedMs.Remove(task);
		if (StateInternal == EEntityRemoveWaitHandlerState.Waiting)
		{
			TryActivateTask(task);
		}
		return num;
	}

	public bool UnregisterTask(int token)
	{
		if (!Tasks.TryGetValue(token, out EntityRemoveWaitTaskBase value))
		{
			return false;
		}
		SafeCancel(value, EEntityRemoveWaitCancelReason.Unregistered);
		Tasks.Remove(token);
		TaskTokens.Remove(value);
		TaskElapsedMs.Remove(value);
		TryFinish();
		return true;
	}

	public bool Begin(IEntityRemoveWaitContext context, EntityRemoveWaitFinishedCallback finishedCallback, EntityRemoveWaitTimeoutCallback? timeoutCallback = null, EntityRemoveWaitTaskErrorCallback? taskErrorCallback = null)
	{
		if (StateInternal != EEntityRemoveWaitHandlerState.Dormant)
		{
			return StateInternal == EEntityRemoveWaitHandlerState.Waiting;
		}
		Context = context;
		FinishedCallback = finishedCallback;
		TimeoutCallback = timeoutCallback;
		TaskErrorCallback = taskErrorCallback;
		StateInternal = EEntityRemoveWaitHandlerState.Waiting;
		Beginning = true;
		try
		{
			foreach (EntityRemoveWaitTaskBase item in NoLinq.ToList<EntityRemoveWaitTaskBase>((IEnumerable<EntityRemoveWaitTaskBase>)Tasks.Values))
			{
				TryActivateTask(item);
			}
		}
		finally
		{
			Beginning = false;
		}
		if (HasPendingTask())
		{
			return true;
		}
		StateInternal = EEntityRemoveWaitHandlerState.Finished;
		TaskElapsedMs.Clear();
		ClearRuntimeReferences();
		return false;
	}

	public void Tick(float deltaMs)
	{
		IEntityRemoveWaitContext context = Context;
		if (context == null || !IsWaitingContext(context))
		{
			return;
		}
		List<EntityRemoveWaitTaskBase> tasks = NoLinq.ToList<EntityRemoveWaitTaskBase>((IEnumerable<EntityRemoveWaitTaskBase>)Tasks.Values);
		float elapsedDeltaMs = MathF.Max(deltaMs, 0f);
		List<EntityRemoveWaitTaskBase> timeoutTasks = UpdateElapsedAndCollectTimedOutTasks(tasks, elapsedDeltaMs);
		CancelTimedOutTasks(timeoutTasks, context);
		if (IsWaitingContext(context))
		{
			UpdatePendingTasks(tasks, context);
			if (IsWaitingContext(context))
			{
				TryFinish();
			}
		}
	}

	public void Dispose(EEntityRemoveWaitCancelReason reason)
	{
		if (StateInternal == EEntityRemoveWaitHandlerState.Finished)
		{
			return;
		}
		StateInternal = EEntityRemoveWaitHandlerState.Finishing;
		List<EntityRemoveWaitTaskBase> list = NoLinq.ToList<EntityRemoveWaitTaskBase>((IEnumerable<EntityRemoveWaitTaskBase>)Tasks.Values);
		try
		{
			foreach (EntityRemoveWaitTaskBase item in list)
			{
				SafeCancel(item, reason);
			}
		}
		finally
		{
			Tasks.Clear();
			TaskTokens.Clear();
			TaskElapsedMs.Clear();
			ClearRuntimeReferences();
			StateInternal = EEntityRemoveWaitHandlerState.Finished;
		}
	}

	private List<EntityRemoveWaitTaskBase> UpdateElapsedAndCollectTimedOutTasks(IReadOnlyList<EntityRemoveWaitTaskBase> tasks, float elapsedDeltaMs)
	{
		List<EntityRemoveWaitTaskBase> list = new List<EntityRemoveWaitTaskBase>();
		foreach (EntityRemoveWaitTaskBase task in tasks)
		{
			if (!task.IsPending)
			{
				TaskElapsedMs.Remove(task);
				continue;
			}
			float num = (TaskElapsedMs.TryGetValue(task, out var value) ? value : 0f) + elapsedDeltaMs;
			TaskElapsedMs[task] = num;
			if (num >= (float)task.TimeoutMs)
			{
				list.Add(task);
			}
		}
		return list;
	}

	private void CancelTimedOutTasks(IReadOnlyList<EntityRemoveWaitTaskBase> timeoutTasks, IEntityRemoveWaitContext context)
	{
		if (timeoutTasks.Count == 0)
		{
			return;
		}
		TimeoutCallback?.Invoke(NoLinq.SelectToList<EntityRemoveWaitTaskBase, string>((IEnumerable<EntityRemoveWaitTaskBase>)timeoutTasks, (Func<EntityRemoveWaitTaskBase, string>)((EntityRemoveWaitTaskBase task) => task.Name)));
		if (!IsWaitingContext(context))
		{
			return;
		}
		foreach (EntityRemoveWaitTaskBase timeoutTask in timeoutTasks)
		{
			if (!IsWaitingContext(context))
			{
				break;
			}
			if (!TaskTokens.ContainsKey(timeoutTask) || !timeoutTask.IsPending)
			{
				TaskElapsedMs.Remove(timeoutTask);
			}
			else
			{
				SafeCancel(timeoutTask, EEntityRemoveWaitCancelReason.Timeout);
			}
		}
	}

	private void UpdatePendingTasks(IReadOnlyList<EntityRemoveWaitTaskBase> tasks, IEntityRemoveWaitContext context)
	{
		foreach (EntityRemoveWaitTaskBase task in tasks)
		{
			if (!IsWaitingContext(context))
			{
				break;
			}
			if (task.State == EEntityRemoveWaitTaskState.Dormant)
			{
				TryActivateTask(task);
			}
			if (!task.IsWaiting)
			{
				continue;
			}
			try
			{
				task.Tick(context);
				SafeNotifyCompleted(task, context);
			}
			catch (Exception error)
			{
				TaskErrorCallback?.Invoke(task.Name, EEntityRemoveWaitTaskErrorPhase.Tick, error);
				if (!IsWaitingContext(context))
				{
					break;
				}
				SafeCancel(task, EEntityRemoveWaitCancelReason.TickError);
			}
			if (!IsWaitingContext(context))
			{
				break;
			}
		}
	}

	private bool IsWaitingContext(IEntityRemoveWaitContext context)
	{
		if (StateInternal == EEntityRemoveWaitHandlerState.Waiting)
		{
			return Context == context;
		}
		return false;
	}

	private void TryActivateTask(EntityRemoveWaitTaskBase task)
	{
		if (Context == null || task.State != EEntityRemoveWaitTaskState.Dormant)
		{
			return;
		}
		IEntityRemoveWaitContext context = Context;
		try
		{
			task.TryActivate(context);
			if (task.IsPending && !TaskElapsedMs.ContainsKey(task))
			{
				TaskElapsedMs[task] = 0f;
			}
			SafeNotifyCompleted(task, context);
		}
		catch (Exception error)
		{
			TaskErrorCallback?.Invoke(task.Name, EEntityRemoveWaitTaskErrorPhase.Activate, error);
			SafeCancel(task, EEntityRemoveWaitCancelReason.ActivationError);
		}
		finally
		{
			if (!task.IsPending)
			{
				TaskElapsedMs.Remove(task);
			}
		}
	}

	private void SafeCancel(EntityRemoveWaitTaskBase task, EEntityRemoveWaitCancelReason reason)
	{
		try
		{
			task.Cancel(reason, Context);
		}
		catch (Exception error)
		{
			TaskErrorCallback?.Invoke(task.Name, EEntityRemoveWaitTaskErrorPhase.Cancel, error);
		}
		finally
		{
			TaskElapsedMs.Remove(task);
		}
	}

	private void SafeNotifyCompleted(EntityRemoveWaitTaskBase task, IEntityRemoveWaitContext context)
	{
		if (task.State != EEntityRemoveWaitTaskState.Completed)
		{
			return;
		}
		EntityRemoveWaitTaskErrorCallback taskErrorCallback = TaskErrorCallback;
		try
		{
			task.NotifyCompleted(context);
		}
		catch (Exception error)
		{
			taskErrorCallback?.Invoke(task.Name, EEntityRemoveWaitTaskErrorPhase.Complete, error);
		}
		finally
		{
			TaskElapsedMs.Remove(task);
		}
	}

	private bool HasPendingTask()
	{
		return NoLinq.Any<EntityRemoveWaitTaskBase>((IEnumerable<EntityRemoveWaitTaskBase>)Tasks.Values, (Func<EntityRemoveWaitTaskBase, bool>)((EntityRemoveWaitTaskBase task) => task.IsPending));
	}

	private void TryFinish()
	{
		if (!Beginning && StateInternal == EEntityRemoveWaitHandlerState.Waiting && !HasPendingTask())
		{
			Finish();
		}
	}

	private void Finish()
	{
		if (StateInternal != EEntityRemoveWaitHandlerState.Waiting)
		{
			return;
		}
		StateInternal = EEntityRemoveWaitHandlerState.Finishing;
		EntityRemoveWaitFinishedCallback finishedCallback = FinishedCallback;
		TaskElapsedMs.Clear();
		ClearRuntimeReferences();
		try
		{
			finishedCallback?.Invoke();
		}
		finally
		{
			StateInternal = EEntityRemoveWaitHandlerState.Finished;
		}
	}

	private void ClearRuntimeReferences()
	{
		Context = null;
		FinishedCallback = null;
		TimeoutCallback = null;
		TaskErrorCallback = null;
	}
}
