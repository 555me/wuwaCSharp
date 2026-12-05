using System;

public class GuessJokerStageBase
{
	protected bool IsActive;

	protected GuessJokerStageFsm StageFsm;

	public GuessJokerStageBase(GuessJokerStageFsm stageFsm)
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
		Log.Instance.Info((ELogModule)322, (ELogAuthor)79, "Enter " + GetType().Name + " stage", default(ReadOnlySpan<(string, object)>));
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
		Log.Instance.Info((ELogModule)322, (ELogAuthor)79, "Exit " + GetType().Name + " stage", default(ReadOnlySpan<(string, object)>));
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
}
