using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView.PlotComponent;

public class PlotTextScrollComponent
{
	private UUIText? TextComponent;

	private UUIScrollViewComponent? TextScrollView;

	private float DelayCharNum;

	private float CharReadSpeed;

	private float ScrollDuration;

	private float ScrollElapsedTime;

	private bool IsPlaying;

	private bool IsPaused;

	private bool IsScrolling;

	private bool IsWaitingNextFrame;

	private TimerHandle? NextFrameTimer;

	private TimerHandle? DelayTextScrollAnimTimer;

	private TimerHandle? ScrollTextAnimTimer;

	private readonly Action? OnScrollCompleteDelegate;

	public void Init(PlotTextScrollComponentContext context)
	{
		TextComponent = context.TextComponent;
		TextScrollView = context.TextScrollView;
	}

	public void SetCharReadSpeed(float readSpeed)
	{
		CharReadSpeed = readSpeed;
	}

	public void SetDelayCharNum(float delayCharNum)
	{
		DelayCharNum = delayCharNum;
	}

	public void PlayNextFrame()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		if (!IsWaitingNextFrame)
		{
			IsWaitingNextFrame = true;
			NextFrameTimer = TimerSystem.GameplayTimeInstance.Next((TTimerAction)OnNextFramePlay, (Stat)null, (string)null);
		}
	}

	private void OnNextFramePlay(float handle)
	{
		IsWaitingNextFrame = false;
		RemoveNextFrameTimer();
		Play();
	}

	public void Play()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		if (TextComponent == null || TextScrollView == null || IsPlaying || IsPaused)
		{
			return;
		}
		float y = TextComponent.GetTextRenderSize().Y;
		float height = ((ULGUIBehaviour)TextScrollView).GetRootComponent().GetHeight();
		if (!(y <= height))
		{
			float num = DelayCharNum;
			int displayCharLength = TextComponent.GetDisplayCharLength();
			if ((float)displayCharLength <= DelayCharNum)
			{
				num = TextComponent.GetRenderLineCharNum(0);
			}
			float num2 = num / CharReadSpeed * 1000f;
			float num3 = (float)displayCharLength - num;
			int renderLineNum = TextComponent.GetRenderLineNum();
			float num4 = num3;
			if (renderLineNum > 1)
			{
				num4 = num3 - (float)TextComponent.GetRenderLineCharNum(0);
			}
			ScrollDuration = num4 / CharReadSpeed * 1000f;
			DelayTextScrollAnimTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)StartAutoScrollAnim, num2, (Stat)null, (string)null, true, 1f);
			IsPlaying = true;
		}
	}

	public void Stop()
	{
		if (IsWaitingNextFrame)
		{
			IsWaitingNextFrame = false;
			RemoveNextFrameTimer();
		}
		else if (IsPlaying)
		{
			Reset();
		}
	}

	public void Pause()
	{
		if (IsPlaying)
		{
			if (IsScrolling && ScrollTextAnimTimer != null && TimerSystem.GameplayTimeInstance.Has(ScrollTextAnimTimer))
			{
				TimerSystem.GameplayTimeInstance.Pause(ScrollTextAnimTimer, (string)null);
			}
			else if (DelayTextScrollAnimTimer != null && TimerSystem.GameplayTimeInstance.Has(DelayTextScrollAnimTimer))
			{
				TimerSystem.GameplayTimeInstance.Pause(DelayTextScrollAnimTimer, (string)null);
			}
			IsPaused = true;
		}
	}

	public void Resume()
	{
		if (IsPlaying && IsPaused)
		{
			if (IsScrolling && ScrollTextAnimTimer != null && TimerSystem.GameplayTimeInstance.Has(ScrollTextAnimTimer))
			{
				TimerSystem.GameplayTimeInstance.Resume(ScrollTextAnimTimer);
			}
			else if (DelayTextScrollAnimTimer != null && TimerSystem.GameplayTimeInstance.Has(DelayTextScrollAnimTimer))
			{
				TimerSystem.GameplayTimeInstance.Resume(DelayTextScrollAnimTimer);
			}
			IsPaused = false;
		}
	}

	public void JumpToEnd()
	{
		Stop();
		UUIScrollViewComponent? textScrollView = TextScrollView;
		if (textScrollView != null)
		{
			textScrollView.SetScrollProgress(1f);
		}
	}

	public void Clear()
	{
		Reset();
	}

	private void StartAutoScrollAnim(float handle)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		if (TextComponent != null && TextScrollView != null)
		{
			ScrollElapsedTime = 0f;
			ScrollTextAnimTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnScrollAnimUpdate, 100f, 1f, (Stat)null, (string)null, true);
			IsScrolling = true;
		}
	}

	private void OnScrollAnimUpdate(float delta)
	{
		float num = ScrollElapsedTime / ScrollDuration;
		UUIScrollViewComponent? textScrollView = TextScrollView;
		if (textScrollView != null)
		{
			textScrollView.SetScrollProgress(num);
		}
		if (num >= 1f)
		{
			OnScrollComplete();
		}
		else
		{
			ScrollElapsedTime += delta;
		}
	}

	private void OnScrollComplete()
	{
		if (IsScrolling)
		{
			Reset();
			OnScrollCompleteDelegate?.Invoke();
		}
	}

	private void Reset()
	{
		IsWaitingNextFrame = false;
		IsScrolling = false;
		IsPlaying = false;
		IsPaused = false;
		ScrollElapsedTime = 0f;
		RemoveScrollAnimTimer();
		RemoveDelayScrollAnimTimer();
		RemoveNextFrameTimer();
	}

	private void RemoveNextFrameTimer()
	{
		if (NextFrameTimer != null && TimerSystem.GameplayTimeInstance.Has(NextFrameTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(NextFrameTimer);
		}
		NextFrameTimer = null;
	}

	private void RemoveScrollAnimTimer()
	{
		if (ScrollTextAnimTimer != null && TimerSystem.GameplayTimeInstance.Has(ScrollTextAnimTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(ScrollTextAnimTimer);
		}
		ScrollTextAnimTimer = null;
	}

	private void RemoveDelayScrollAnimTimer()
	{
		if (DelayTextScrollAnimTimer != null && TimerSystem.GameplayTimeInstance.Has(DelayTextScrollAnimTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayTextScrollAnimTimer);
		}
		DelayTextScrollAnimTimer = null;
	}

	public float GetTextWriterAnimDuration()
	{
		return ScrollDuration;
	}

	public UUIText? GetTextComponent()
	{
		return TextComponent;
	}

	public UUIScrollViewComponent? GetTextScrollView()
	{
		return TextScrollView;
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
