public class FloroRanchStateBase
{
	protected bool IsActive;

	protected bool AutoExitAfterEnter;

	protected bool IsForceExit;

	protected FloroRanchStageFsm StageFsm;

	public FloroRanchStateBase(FloroRanchStageFsm stageFsm)
	{
		StageFsm = stageFsm;
	}

	public void Create()
	{
		OnCreate();
	}

	public void Enter()
	{
		IsActive = true;
		OnEnter();
		OnAddEventListener();
	}

	public void Tick(float deltaTime)
	{
		if (IsActive)
		{
			OnTick(deltaTime);
		}
	}

	public void Exit()
	{
		OnRemoveEventListener();
		OnExit();
		IsActive = false;
	}

	protected virtual void OnCreate()
	{
	}

	protected virtual void OnEnter()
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

	protected virtual void OnExit()
	{
	}

	public void ForceExit()
	{
		IsForceExit = true;
		AutoExitAfterEnter = true;
	}
}
