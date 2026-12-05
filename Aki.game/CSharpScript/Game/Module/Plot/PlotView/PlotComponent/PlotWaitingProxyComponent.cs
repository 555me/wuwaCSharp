using System;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotWaitingProxyComponent
{
	private bool IsWaiting;

	private float WaitDuration;

	private float ElapsedTime;

	private bool IsPaused;

	private Action? OnWaitingStartDelegate;

	private Action? OnWaitingCompleteDelegate;

	private Action? OnWaitingCancelDelegate;

	public void Init(PlotWaitingProxyComponentContext context)
	{
		OnWaitingCompleteDelegate = context.OnWaitingCompleteDelegate;
		OnWaitingCancelDelegate = context.OnWaitingCancelDelegate;
		OnWaitingStartDelegate = context.OnWaitingStartDelegate;
	}

	public void Wait(float duration)
	{
		if (!IsWaiting)
		{
			WaitDuration = duration;
			ElapsedTime = 0f;
			IsWaiting = true;
			IsPaused = false;
			OnWaitingStartDelegate?.Invoke();
		}
	}

	public void Cancel()
	{
		if (IsWaiting)
		{
			OnWaitingCancelDelegate?.Invoke();
			IsWaiting = false;
			IsPaused = false;
			ElapsedTime = 0f;
		}
	}

	public void Pause()
	{
		if (IsWaiting)
		{
			IsPaused = true;
		}
	}

	public void Resume()
	{
		if (IsWaiting)
		{
			IsPaused = false;
		}
	}

	public void OnTick(float delta)
	{
		if (IsWaiting && !IsPaused)
		{
			ElapsedTime += delta;
			if (ElapsedTime >= WaitDuration)
			{
				OnWaitingComplete();
			}
		}
	}

	private void OnWaitingComplete()
	{
		IsWaiting = false;
		IsPaused = false;
		ElapsedTime = 0f;
		OnWaitingCompleteDelegate?.Invoke();
	}

	public void Clear()
	{
		IsWaiting = false;
		IsPaused = false;
		ElapsedTime = 0f;
	}

	public bool GetIsWaiting()
	{
		return IsWaiting;
	}

	public float GetWaitDuration()
	{
		return WaitDuration;
	}

	public bool GetIsPaused()
	{
		return IsPaused;
	}
}
