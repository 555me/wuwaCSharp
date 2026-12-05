using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.ActivityAction;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolTaskBase : IStaticVariableResetter
{
	public readonly int TaskId;

	private static int SelfIncrementId;

	private bool IsExecute;

	private bool IsPauseInternal;

	private bool IsDataCompleteInternal;

	private Action<int, Action?> CompleteCallBack;

	private Action? PresentViewCloseRequestCallback;

	private Action? PendingNext;

	private ActivityActionExecuteHandler? SequenceHandler;

	private readonly HashSet<ActivityActionExecuteHandler> ParallelHandlers = new HashSet<ActivityActionExecuteHandler>();

	public ESolarSchoolTimeSlot SlotTag { get; set; }

	public bool IsExecuting => IsExecute;

	public bool IsPause => IsPauseInternal;

	protected bool HasHandler => SequenceHandler != null;

	public bool HandlerHasWork
	{
		get
		{
			if (SequenceHandler != null)
			{
				return SequenceHandler.HasWork;
			}
			return false;
		}
	}

	protected ActivityActionExecuteHandler ActionSequenceHandler
	{
		get
		{
			if (SequenceHandler == null)
			{
				SequenceHandler = ActivityActionModel.Instance.GetHandler();
				SequenceHandler.SetWorkFinishedCallback(OnSequenceWorkFinished);
			}
			return SequenceHandler;
		}
	}

	public event Action<SolarSchoolTaskBase>? ActionSequenceFinished;

	static SolarSchoolTaskBase()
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

	public SolarSchoolTaskBase()
	{
		TaskId = SelfIncrementId++;
	}

	public void BindCompleteCallBack(Action<int, Action?> completeCallBack)
	{
		CompleteCallBack = completeCallBack;
	}

	public void BindPresentViewCloseRequestCallback(Action? callback)
	{
		PresentViewCloseRequestCallback = callback;
	}

	public void Execute()
	{
		IsExecute = true;
		OnAddEventListener();
		OnExecute();
		SolarSchoolQuestCenter.Instance.TryDeliverPending();
	}

	public void Tick(float deltaTime)
	{
		if (IsExecute)
		{
			OnTick(deltaTime);
			TryRunPendingNext();
		}
	}

	public void Complete(Action? preExecuteNextCallback = null)
	{
		if (IsExecute)
		{
			IsExecute = false;
			PendingNext = null;
			DisposeHandler();
			OnRemoveEventListener();
			OnComplete();
			CompleteCallBack(TaskId, preExecuteNextCallback);
		}
	}

	public void AsyncComplete(Action? preExecuteNextCallback = null)
	{
		IsDataCompleteInternal = true;
		if (IsExecute && !IsPauseInternal)
		{
			Complete(preExecuteNextCallback);
		}
	}

	public void ForceFinish()
	{
		if (IsExecute)
		{
			IsExecute = false;
			PendingNext = null;
			DisposeHandler();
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
		if (IsExecute)
		{
			IsExecute = false;
			IsPauseInternal = true;
		}
	}

	public void Resume()
	{
		if (IsPauseInternal)
		{
			IsExecute = true;
			IsPauseInternal = false;
			if (CanComplete())
			{
				Complete();
			}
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

	private void OnSequenceWorkFinished()
	{
		ActionSequenceFinished?.Invoke(this);
		PresentViewCloseRequestCallback?.Invoke();
		TryRunPendingNext();
	}

	public ActivityActionExecuteHandler AcquireParallelHandler()
	{
		ActivityActionExecuteHandler handler = ActivityActionModel.Instance.GetHandler();
		ParallelHandlers.Add(handler);
		return handler;
	}

	public void ReleaseParallelHandler(ActivityActionExecuteHandler handler)
	{
		if (handler != null && ParallelHandlers.Remove(handler) && !handler.IsDisposed)
		{
			handler.Dispose();
		}
	}

	private void DisposeParallelHandlers()
	{
		if (ParallelHandlers.Count == 0)
		{
			return;
		}
		foreach (ActivityActionExecuteHandler parallelHandler in ParallelHandlers)
		{
			if (!parallelHandler.IsDisposed)
			{
				parallelHandler.Dispose();
			}
		}
		ParallelHandlers.Clear();
	}

	protected void PushAction(int actionId)
	{
		SolarSchoolActionBase solarSchoolActionBase = SolarSchoolGamePlayModel.Instance.CreateAction(actionId);
		if (solarSchoolActionBase != null)
		{
			ActionSequenceHandler.Push(solarSchoolActionBase);
		}
	}

	protected void PushAction(SolarSchoolActionBase action)
	{
		ActionSequenceHandler.Push(action);
	}

	protected void RunThen(IEnumerable<SolarSchoolActionBase>? actions, Action next)
	{
		if (actions != null)
		{
			foreach (SolarSchoolActionBase action in actions)
			{
				if (action != null)
				{
					PushAction(action);
				}
			}
		}
		PendingNext = next;
	}

	protected void RunThen(int[]? actionIds, Action next)
	{
		if (actionIds != null)
		{
			foreach (int actionId in actionIds)
			{
				PushAction(actionId);
			}
		}
		PendingNext = next;
	}

	protected void ClearPendingNext()
	{
		PendingNext = null;
	}

	private void TryRunPendingNext()
	{
		if (PendingNext != null && !HandlerHasWork)
		{
			Action? pendingNext = PendingNext;
			PendingNext = null;
			pendingNext();
		}
	}

	public virtual bool TryPushAction(SolarSchoolActionBase action)
	{
		if (!IsExecute || action == null)
		{
			return false;
		}
		PushAction(action);
		return true;
	}

	private void DisposeHandler()
	{
		ActionSequenceFinished = null;
		DisposeParallelHandlers();
		if (SequenceHandler != null)
		{
			ActivityActionExecuteHandler sequenceHandler = SequenceHandler;
			SequenceHandler = null;
			if (!sequenceHandler.IsDisposed)
			{
				sequenceHandler.Dispose();
			}
		}
	}
}
