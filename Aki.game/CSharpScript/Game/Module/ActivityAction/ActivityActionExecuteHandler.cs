using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ActivityAction;

public class ActivityActionExecuteHandler
{
	private readonly Queue<ActivityActionBase> Pending = new Queue<ActivityActionBase>(4);

	private ActivityActionBase? Current;

	private bool Disposed;

	private Action? WorkFinishedCallback;

	public bool IsDisposed => Disposed;

	public bool HasWork
	{
		get
		{
			if (Current == null)
			{
				return !Pending.Empty;
			}
			return true;
		}
	}

	internal ActivityActionExecuteHandler()
	{
	}

	public void SetWorkFinishedCallback(Action? onWorkFinished)
	{
		WorkFinishedCallback = onWorkFinished;
	}

	public ActivityActionExecuteHandler Push(ActivityActionBase action)
	{
		if (Disposed || action == null)
		{
			return this;
		}
		Pending.Push(action);
		return this;
	}

	public ActivityActionExecuteHandler PushSequence(List<ActivityActionBase> actions)
	{
		if (Disposed || actions == null || actions.Count == 0)
		{
			return this;
		}
		Pending.Push((ActivityActionBase)new SequenceAction(actions));
		return this;
	}

	public ActivityActionExecuteHandler PushParallel(List<ActivityActionBase> actions)
	{
		if (Disposed || actions == null || actions.Count == 0)
		{
			return this;
		}
		Pending.Push((ActivityActionBase)new ParallelAction(actions));
		return this;
	}

	public ActivityActionExecuteHandler Push(EActivityActionType type, IReadOnlyDictionary<string, string>? parameters = null)
	{
		if (Disposed)
		{
			return this;
		}
		ActivityActionBase activityActionBase = ActivityActionFactory.Instance.Create(type, parameters);
		if (activityActionBase != null)
		{
			Pending.Push(activityActionBase);
		}
		return this;
	}

	internal void Tick(float delta)
	{
		if (Disposed || (Current == null && !TryStartNext()))
		{
			return;
		}
		ActivityActionBase current = Current;
		current.Tick(delta);
		if (current.IsDone())
		{
			bool flag = current.IsFailed();
			current.Finish();
			Current = null;
			if (flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("Uid", current.Uid);
				buffer[1] = ("ActionId", current.ActionId);
				buffer[2] = ("Type", current.GetType().Name);
				buffer[3] = ("DroppedPending", Pending.Size);
				instance.Error((ELogModule)202, (ELogAuthor)79, "ActivityActionExecuteHandler action 执行失败，中断队列后续条目", (ReadOnlySpan<(string, object)>)buffer);
				ClearPending();
				NotifyWorkFinished();
			}
			else if (!TryStartNext())
			{
				NotifyWorkFinished();
			}
		}
	}

	private void NotifyWorkFinished()
	{
		if (!Disposed && !HasWork)
		{
			WorkFinishedCallback?.Invoke();
		}
	}

	private bool TryStartNext()
	{
		if (Pending.Empty)
		{
			return false;
		}
		Current = Pending.Pop();
		Current?.Start();
		if (!Disposed)
		{
			return Current != null;
		}
		return false;
	}

	private void ClearPending()
	{
		while (!Pending.Empty)
		{
			ActivityActionBase activityActionBase = Pending.Pop();
			if (activityActionBase != null && !activityActionBase.IsDone())
			{
				activityActionBase.Delete();
			}
		}
	}

	public void Dispose()
	{
		if (Disposed)
		{
			return;
		}
		Disposed = true;
		WorkFinishedCallback = null;
		if (Current != null)
		{
			if (!Current.IsDone())
			{
				Current.Delete();
			}
			Current = null;
		}
		ClearPending();
		ActivityActionModel.Instance.Release(this);
	}
}
