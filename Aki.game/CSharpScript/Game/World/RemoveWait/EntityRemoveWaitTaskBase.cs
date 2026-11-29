namespace CSharpScript.Game.World.RemoveWait;

public abstract class EntityRemoveWaitTaskBase
{
	public readonly int TimeoutMs;

	public readonly string Name;

	private readonly EntityRemoveWaitTaskActivationCallback? ActivationCallback;

	private EEntityRemoveWaitTaskState StateInternal;

	private bool CompletionNotifiedInternal;

	public EEntityRemoveWaitTaskState State => StateInternal;

	public bool IsWaiting => StateInternal == EEntityRemoveWaitTaskState.Waiting;

	public bool IsPending
	{
		get
		{
			if (StateInternal != EEntityRemoveWaitTaskState.Dormant)
			{
				return StateInternal == EEntityRemoveWaitTaskState.Waiting;
			}
			return true;
		}
	}

	protected EntityRemoveWaitTaskBase(string name, int? timeoutMs = null, EntityRemoveWaitTaskActivationCallback? activationCallback = null)
	{
		Name = name;
		TimeoutMs = timeoutMs ?? 5000;
		ActivationCallback = activationCallback;
	}

	public void TryActivate(IEntityRemoveWaitContext context)
	{
		if (StateInternal != EEntityRemoveWaitTaskState.Dormant)
		{
			return;
		}
		EntityRemoveWaitTaskActivationCallback? activationCallback = ActivationCallback;
		if (activationCallback == null || activationCallback(context) != EEntityRemoveWaitTaskActivationResult.Wait)
		{
			OnActivate(context);
			if (StateInternal == EEntityRemoveWaitTaskState.Dormant)
			{
				StateInternal = EEntityRemoveWaitTaskState.Waiting;
			}
		}
	}

	public void Tick(IEntityRemoveWaitContext context)
	{
		if (StateInternal == EEntityRemoveWaitTaskState.Waiting)
		{
			bool flag = IsWaitingCompleted(context);
			if (StateInternal == EEntityRemoveWaitTaskState.Waiting && flag)
			{
				StateInternal = EEntityRemoveWaitTaskState.Completed;
			}
		}
	}

	public void NotifyCompleted(IEntityRemoveWaitContext context)
	{
		if (StateInternal == EEntityRemoveWaitTaskState.Completed && !CompletionNotifiedInternal)
		{
			CompletionNotifiedInternal = true;
			OnCompleted(context);
		}
	}

	public void Cancel(EEntityRemoveWaitCancelReason reason, IEntityRemoveWaitContext? context = null)
	{
		if (StateInternal != EEntityRemoveWaitTaskState.Completed && StateInternal != EEntityRemoveWaitTaskState.Cancelled)
		{
			StateInternal = EEntityRemoveWaitTaskState.Cancelled;
			OnCancel(reason, context);
		}
	}

	protected abstract bool IsWaitingCompleted(IEntityRemoveWaitContext context);

	protected abstract void OnActivate(IEntityRemoveWaitContext context);

	protected virtual void OnCompleted(IEntityRemoveWaitContext context)
	{
	}

	protected virtual void OnCancel(EEntityRemoveWaitCancelReason reason, IEntityRemoveWaitContext? context)
	{
	}
}
