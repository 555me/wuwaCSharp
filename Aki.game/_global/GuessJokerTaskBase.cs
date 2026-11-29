public class GuessJokerTaskBase
{
	public readonly int TaskId;

	[StaticVariableRuleIgnore]
	private static int SelfIncrementId;

	private bool IsExecute;

	private bool IsFinishedInternal;

	protected float FinishTime;

	private float CurTime;

	protected EGuessJokerTaskType TaskType;

	protected bool IsRequestFinished;

	public bool IsExecuting => IsExecute;

	public bool IsWaitingForPlayerInput
	{
		get
		{
			if (TaskType == EGuessJokerTaskType.Interactive)
			{
				return IsExecuting;
			}
			return false;
		}
	}

	static GuessJokerTaskBase()
	{
		SelfIncrementId = 0;
	}

	public GuessJokerTaskBase()
	{
		TaskId = SelfIncrementId++;
	}

	public void Execute()
	{
		IsExecute = true;
		OnAddEventListener();
		OnExecute();
	}

	public void Tick(float deltaTime)
	{
		if (!IsExecute || (IsWaitingForPlayerInput && FinishTime == 0f))
		{
			return;
		}
		if (FinishTime > 0f)
		{
			CurTime += deltaTime;
			if (CurTime >= FinishTime)
			{
				Complete();
				return;
			}
		}
		OnTick(deltaTime);
	}

	private void Complete()
	{
		if (IsExecute)
		{
			OnRemoveEventListener();
			OnComplete();
			IsFinishedInternal = true;
		}
	}

	public void FinishTask()
	{
		Complete();
	}

	public bool IsFinished()
	{
		return IsFinishedInternal;
	}

	public bool CanSendRequest()
	{
		if (TaskType == EGuessJokerTaskType.Interactive)
		{
			return !IsRequestFinished;
		}
		return false;
	}

	public void SetRequestFinished(bool isFinished)
	{
		if (TaskType == EGuessJokerTaskType.Interactive)
		{
			IsRequestFinished = isFinished;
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
