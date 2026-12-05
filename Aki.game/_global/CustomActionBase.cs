using System;

public abstract class CustomActionBase
{
	protected const int MODEL_BUFFER_TIME = 200;

	protected const float MAX_ROTATION_TIME = 1000f;

	protected const float ROTATION_ANGLE_TOLERANCE = 10f;

	protected bool IsStart;

	protected bool IsFinish;

	protected bool IsSuccessful;

	protected Action? OnStart;

	protected Action? Callback;

	public bool CheckStart()
	{
		return IsStart;
	}

	public bool CheckFinish(float delta)
	{
		OnCheckFinish(delta);
		return IsFinish;
	}

	public bool CheckSuccessful()
	{
		return IsSuccessful;
	}

	public void RunAction()
	{
		if (!IsStart && !IsFinish)
		{
			IsStart = true;
			OnStart?.Invoke();
			OnRunAction();
		}
	}

	public void Abort(bool success)
	{
		OnAbort();
		Finish(success);
	}

	protected abstract void OnRunAction();

	protected virtual void OnFinish(bool success)
	{
	}

	protected virtual void OnCheckFinish(float delta)
	{
	}

	protected virtual void OnAbort()
	{
	}

	protected void Finish(bool success)
	{
		if (!IsFinish)
		{
			IsSuccessful = success;
			IsFinish = true;
			Callback?.Invoke();
			OnFinish(success);
		}
	}
}
