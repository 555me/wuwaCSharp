using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotTextWriterComponent
{
	private UUIText? TextComponent;

	private UUIEffectTextAnimation? TextAnimComp;

	private ULGUIPlayTweenComponent? TweenComp;

	private bool IsPlaying;

	private bool IsPaused;

	private Action? OnAnimCompleteDelegate;

	private Action? OnStopDelegate;

	public void Init(PlotTextWriterComponentContext context)
	{
		TextAnimComp = context.TextAnimComp;
		TweenComp = context.TweenComp;
		TextComponent = context.TextComponent;
		OnAnimCompleteDelegate = context.OnAnimCompleteDelegate;
		OnStopDelegate = context.OnStopDelegate;
		ULGUIPlayTweenComponent? tweenComp = TweenComp;
		if (tweenComp == null)
		{
			return;
		}
		ULGUIPlayTween playTween = tweenComp.GetPlayTween();
		if (playTween != null)
		{
			ULTweener tweener = playTween.GetTweener();
			if (tweener != null)
			{
				tweener.OnCompleteCallBack.Bind((Action)OnTweenComplete);
			}
		}
	}

	public void SetPlayDuration(float duration)
	{
		ULGUIPlayTweenComponent? tweenComp = TweenComp;
		ULGUIPlayTween val = ((tweenComp != null) ? tweenComp.GetPlayTween() : null);
		if (val != null)
		{
			val.duration = duration;
		}
	}

	public void Play()
	{
		UUIEffectTextAnimation? textAnimComp = TextAnimComp;
		if (textAnimComp != null)
		{
			textAnimComp.SetSelectorOffset(1f);
		}
		ULGUIPlayTweenComponent? tweenComp = TweenComp;
		if (tweenComp != null)
		{
			tweenComp.Play();
		}
		BindOnTweenComplete();
		IsPlaying = true;
	}

	public void Stop()
	{
		if (IsPlaying)
		{
			UnbindOnTweenComplete();
			ULGUIPlayTweenComponent? tweenComp = TweenComp;
			if (tweenComp != null)
			{
				tweenComp.Stop();
			}
			IsPlaying = false;
			IsPaused = false;
			OnStopDelegate?.Invoke();
		}
	}

	public void Pause()
	{
		if (!IsPaused && IsPlaying)
		{
			ULGUIPlayTweenComponent? tweenComp = TweenComp;
			if (tweenComp != null)
			{
				tweenComp.Pause();
			}
			IsPaused = true;
		}
	}

	public void Resume()
	{
		if (IsPaused)
		{
			IsPaused = false;
			ULGUIPlayTweenComponent? tweenComp = TweenComp;
			if (tweenComp != null)
			{
				tweenComp.Resume();
			}
		}
	}

	public void JumpToEnd()
	{
		Stop();
		UUIEffectTextAnimation? textAnimComp = TextAnimComp;
		if (textAnimComp != null)
		{
			textAnimComp.SetSelectorOffset(0f);
		}
	}

	public void Clear()
	{
		UnbindOnTweenComplete();
		TextAnimComp = null;
		TweenComp = null;
	}

	private void BindOnTweenComplete()
	{
		ULGUIPlayTweenComponent? tweenComp = TweenComp;
		if (tweenComp == null)
		{
			return;
		}
		ULGUIPlayTween playTween = tweenComp.GetPlayTween();
		if (playTween != null)
		{
			ULTweener tweener = playTween.GetTweener();
			if (tweener != null)
			{
				tweener.OnCompleteCallBack.Bind((Action)OnTweenComplete);
			}
		}
	}

	private void UnbindOnTweenComplete()
	{
		ULGUIPlayTweenComponent? tweenComp = TweenComp;
		if (tweenComp == null)
		{
			return;
		}
		ULGUIPlayTween playTween = tweenComp.GetPlayTween();
		if (playTween != null)
		{
			ULTweener tweener = playTween.GetTweener();
			if (tweener != null)
			{
				((FScriptDelegate)tweener.OnCompleteCallBack).Unbind();
			}
		}
	}

	protected void OnTextWriterAnimComplete()
	{
		IsPlaying = false;
		IsPaused = false;
		UnbindOnTweenComplete();
		OnAnimCompleteDelegate?.Invoke();
	}

	protected void OnTweenComplete()
	{
		OnTextWriterAnimComplete();
	}

	public ULGUIPlayTweenComponent? GetTweenComponent()
	{
		return TweenComp;
	}

	public UUIText? GetTextComponent()
	{
		return TextComponent;
	}

	public UUIEffectTextAnimation? GetTextAnimComponent()
	{
		return TextAnimComp;
	}

	public bool GetIsPlaying()
	{
		return IsPlaying;
	}

	public bool GetIsPaused()
	{
		return IsPaused;
	}
}
