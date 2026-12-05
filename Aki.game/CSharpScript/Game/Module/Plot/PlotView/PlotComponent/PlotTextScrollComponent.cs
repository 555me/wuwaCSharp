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

	private float PlayRate = 1f;

	private bool IsPlaying;

	private bool IsPaused;

	private bool IsScrolling;

	private bool IsWaitingNextFrame;

	private bool IsJumpToEndPending;

	private bool IsManualDragging;

	private TimerHandle? NextFrameTimer;

	private TimerHandle? DelayTextScrollAnimTimer;

	private TimerHandle? ScrollTextAnimTimer;

	private readonly Action? OnScrollCompleteDelegate;

	private Action? OnClickDelegate;

	public void Init(PlotTextScrollComponentContext context)
	{
		TextComponent = context.TextComponent;
		TextScrollView = context.TextScrollView;
	}

	public void EnableManualScroll(Action onClick)
	{
		if (TextScrollView != null)
		{
			OnClickDelegate = onClick;
			TextScrollView.SetCanScroll(true);
			TextScrollView.SetRayCastTargetForScrollView(true);
			TextScrollView.OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnManualDragBegin);
			TextScrollView.OnScrollViewDownUpCallback.Bind((Action<ULGUIPointerEventData>)OnManualPointerUp);
		}
	}

	public void SetCharReadSpeed(float readSpeed)
	{
		CharReadSpeed = readSpeed;
	}

	public void SetDelayCharNum(float delayCharNum)
	{
		DelayCharNum = delayCharNum;
	}

	public void SetPlayRate(float playRate)
	{
		PlayRate = playRate;
		if (DelayTextScrollAnimTimer != null && TimerSystem.GameplayTimeInstance.Has(DelayTextScrollAnimTimer))
		{
			TimerSystem.GameplayTimeInstance.ChangeDilation(DelayTextScrollAnimTimer, PlayRate, (string)null);
		}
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
		UUIScrollViewComponent? textScrollView = TextScrollView;
		if (textScrollView != null)
		{
			textScrollView.SetScrollProgress((float)(IsJumpToEndPending ? 1 : 0));
		}
		if (IsJumpToEndPending)
		{
			IsJumpToEndPending = false;
		}
		else
		{
			Play();
		}
	}

	public void Play()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		if (TextComponent == null || TextScrollView == null || IsPlaying)
		{
			return;
		}
		float y = TextComponent.GetRealSize().Y;
		float height = ((ULGUIBehaviour)TextScrollView).GetRootComponent().GetHeight();
		if (!(y <= height))
		{
			float val = DelayCharNum;
			int displayCharLength = TextComponent.GetDisplayCharLength();
			if ((float)displayCharLength <= DelayCharNum)
			{
				val = TextComponent.GetRenderLineCharNum(0);
			}
			val = Math.Min(val, Math.Max(displayCharLength - 1, 1));
			float num = Math.Max(val / CharReadSpeed * 1000f, 20f);
			float num2 = (float)displayCharLength - val;
			int renderLineNum = TextComponent.GetRenderLineNum();
			float val2 = num2;
			if (renderLineNum > 1)
			{
				val2 = num2 - (float)TextComponent.GetRenderLineCharNum(0);
			}
			ScrollDuration = Math.Max(val2, 1f) / CharReadSpeed * 1000f;
			DelayTextScrollAnimTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)StartAutoScrollAnim, num, (Stat)null, (string)null, true, PlayRate);
			if (IsPaused && DelayTextScrollAnimTimer != null)
			{
				TimerSystem.GameplayTimeInstance.Pause(DelayTextScrollAnimTimer, (string)null);
			}
			IsPlaying = true;
		}
	}

	public void Stop()
	{
		if (IsWaitingNextFrame)
		{
			IsWaitingNextFrame = false;
			IsJumpToEndPending = false;
			RemoveNextFrameTimer();
		}
		else if (IsPlaying)
		{
			Reset();
		}
	}

	public void Pause()
	{
		if (IsPaused)
		{
			return;
		}
		IsPaused = true;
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
		}
	}

	public void Resume()
	{
		if (!IsPaused)
		{
			return;
		}
		IsPaused = false;
		if (IsPlaying)
		{
			if (IsScrolling && ScrollTextAnimTimer != null && TimerSystem.GameplayTimeInstance.Has(ScrollTextAnimTimer))
			{
				TimerSystem.GameplayTimeInstance.Resume(ScrollTextAnimTimer);
			}
			else if (DelayTextScrollAnimTimer != null && TimerSystem.GameplayTimeInstance.Has(DelayTextScrollAnimTimer))
			{
				TimerSystem.GameplayTimeInstance.Resume(DelayTextScrollAnimTimer);
			}
		}
	}

	public void JumpToEnd()
	{
		if (IsWaitingNextFrame)
		{
			IsJumpToEndPending = true;
			return;
		}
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
		IsPaused = false;
		if (OnClickDelegate != null)
		{
			UUIScrollViewComponent? textScrollView = TextScrollView;
			if (textScrollView != null)
			{
				((FScriptDelegate)textScrollView.OnPointerBeginDragCallBack).Unbind();
			}
			UUIScrollViewComponent? textScrollView2 = TextScrollView;
			if (textScrollView2 != null)
			{
				((FScriptDelegate)textScrollView2.OnScrollViewDownUpCallback).Unbind();
			}
			OnClickDelegate = null;
		}
	}

	private bool OnManualDragBegin(ULGUIPointerEventData? eventData)
	{
		IsManualDragging = true;
		Stop();
		return true;
	}

	private void OnManualPointerUp(ULGUIPointerEventData? eventData)
	{
		if (IsManualDragging)
		{
			IsManualDragging = false;
		}
		else
		{
			OnClickDelegate?.Invoke();
		}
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
			ScrollElapsedTime += delta * PlayRate;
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
		IsJumpToEndPending = false;
		IsScrolling = false;
		IsPlaying = false;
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
