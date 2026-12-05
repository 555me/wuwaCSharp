using System;
using UnrealEngine;

public abstract class LguiTweenBase<T>
{
	public bool IsFinished;

	protected ULTweener? Tweener;

	public Action<T>? UpdateTween;

	public Action? StartTween;

	public Action? CompleteTween;

	protected void PlayFillAmount(T value)
	{
		UpdateTween?.Invoke(value);
	}

	private void PlayTweenStart()
	{
		StartTween?.Invoke();
	}

	private void PlayTweenComplete()
	{
		IsFinished = true;
		KillTween();
		CompleteTween?.Invoke();
	}

	public void PlayTween(T start, T end, float time, UCurveFloat? curve = null)
	{
		IsFinished = false;
		KillTween();
		Tweener = CreateTween(start, end, time);
		if (Tweener != null)
		{
			if (curve != null)
			{
				Tweener.SetEase((LTweenEase)28);
				Tweener.SetCurveFloat(curve);
			}
			Tweener.OnStartCallBack.Bind((Action)PlayTweenStart);
			Tweener.OnCompleteCallBack.Bind((Action)PlayTweenComplete);
		}
	}

	public void SetCurrentEase(LTweenEase ease)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (Tweener != null)
		{
			Tweener.SetEase(ease);
		}
	}

	public ULTweener? GetTweener()
	{
		return Tweener;
	}

	public void KillTween()
	{
		if (Tweener != null)
		{
			Tweener.Kill(false);
			((FScriptDelegate)Tweener.OnStartCallBack).Unbind();
			((FScriptDelegate)Tweener.OnCompleteCallBack).Unbind();
			Tweener = null;
		}
	}

	public void BindStartTween(Action startTween)
	{
		StartTween = startTween;
	}

	public void BindUpdateTween(Action<T> updateTween)
	{
		UpdateTween = updateTween;
	}

	public void BindCompleteTween(Action completeTween)
	{
		CompleteTween = completeTween;
	}

	public void Destroy()
	{
		KillTween();
		OnDestroy();
	}

	protected virtual void OnDestroy()
	{
	}

	protected abstract ULTweener? CreateTween(T start, T end, float time);
}
