using System;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.View.Astrology;

public class AstrologyDragTargetView : UiPanelBase
{
	private const int FINISH_ANIM_FALLBACK_MS = 1500;

	private const int CLOSE_ANIM_FALLBACK_MS = 1500;

	private UiSequencePlayer? SequencePlayer;

	private bool HasPlayedFinish;

	private bool HasPlayedClose;

	private bool IsHidePlaying;

	private Action? OnFinishAnimEnd;

	private Action? OnCloseAnimEnd;

	private TimerHandle? FinishFallbackTimer;

	private TimerHandle? CloseFallbackTimer;

	private TimerHandle? HideFallbackTimer;

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
		SequencePlayer.BindOnEndSequenceEvent(OnSequenceEnd);
	}

	protected override void OnBeforeShow()
	{
		HasPlayedFinish = false;
		SequencePlayer?.PlaySequencePurely("Start");
	}

	protected override void OnBeforeDestroy()
	{
		ClearFinishFallbackTimer();
		ClearCloseFallbackTimer();
		ClearHideFallbackTimer();
		OnFinishAnimEnd = null;
		OnCloseAnimEnd = null;
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public void SetScreenPosition(Vector2D position)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAnchorOffset(position.ToUeVector2D(false));
		}
	}

	public void PlayShow()
	{
		if (!HasPlayedClose && !IsDestroy)
		{
			CancelHide();
			SetUiActive(visibility: true);
			SequencePlayer?.PlaySequencePurely("Start");
		}
	}

	public void PlayCloseThenHide()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		if (!IsHidePlaying && !HasPlayedClose && !IsDestroy)
		{
			IsHidePlaying = true;
			SequencePlayer?.PlaySequencePurely("Close");
			HideFallbackTimer = TimerSystem.Instance.Delay((TTimerAction)HideSelf, 1500f, (Stat)null, (string)null, true, 1f);
		}
	}

	public void HideImmediately()
	{
		CancelHide();
		SetUiActive(visibility: false);
	}

	public void PlayFinish(Action? onAnimEnd = null)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		if (!HasPlayedFinish)
		{
			HasPlayedFinish = true;
			OnFinishAnimEnd = onAnimEnd;
			SequencePlayer?.PlaySequencePurely("Finish");
			if (onAnimEnd != null)
			{
				FinishFallbackTimer = TimerSystem.Instance.Delay((TTimerAction)NotifyFinishAnimEnd, 1500f, (Stat)null, (string)null, true, 1f);
			}
		}
	}

	public void PlayCloseThenDestroy(Action? onAnimEnd = null)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		if (!HasPlayedClose && !IsDestroy)
		{
			HasPlayedClose = true;
			OnCloseAnimEnd = onAnimEnd;
			ClearFinishFallbackTimer();
			OnFinishAnimEnd = null;
			CancelHide();
			SequencePlayer?.PlaySequencePurely("Close");
			CloseFallbackTimer = TimerSystem.Instance.Delay((TTimerAction)DestroySelf, 1500f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnSequenceEnd(string sequenceName)
	{
		if (sequenceName == "Finish")
		{
			NotifyFinishAnimEnd();
		}
		else if (sequenceName == "Close")
		{
			if (HasPlayedClose)
			{
				DestroySelf();
			}
			else if (IsHidePlaying)
			{
				HideSelf();
			}
		}
	}

	private void NotifyFinishAnimEnd()
	{
		ClearFinishFallbackTimer();
		Action? onFinishAnimEnd = OnFinishAnimEnd;
		OnFinishAnimEnd = null;
		onFinishAnimEnd?.Invoke();
	}

	private void NotifyFinishAnimEnd(float _)
	{
		NotifyFinishAnimEnd();
	}

	private void DestroySelf()
	{
		ClearCloseFallbackTimer();
		Action? onCloseAnimEnd = OnCloseAnimEnd;
		OnCloseAnimEnd = null;
		if (!IsDestroy)
		{
			Destroy();
		}
		onCloseAnimEnd?.Invoke();
	}

	private void DestroySelf(float _)
	{
		DestroySelf();
	}

	private void HideSelf()
	{
		ClearHideFallbackTimer();
		IsHidePlaying = false;
		SetUiActive(visibility: false);
	}

	private void HideSelf(float _)
	{
		HideSelf();
	}

	private void CancelHide()
	{
		ClearHideFallbackTimer();
		IsHidePlaying = false;
	}

	private void ClearFinishFallbackTimer()
	{
		TimerHandle? finishFallbackTimer = FinishFallbackTimer;
		if (finishFallbackTimer != null)
		{
			finishFallbackTimer.Remove();
		}
		FinishFallbackTimer = null;
	}

	private void ClearCloseFallbackTimer()
	{
		TimerHandle? closeFallbackTimer = CloseFallbackTimer;
		if (closeFallbackTimer != null)
		{
			closeFallbackTimer.Remove();
		}
		CloseFallbackTimer = null;
	}

	private void ClearHideFallbackTimer()
	{
		TimerHandle? hideFallbackTimer = HideFallbackTimer;
		if (hideFallbackTimer != null)
		{
			hideFallbackTimer.Remove();
		}
		HideFallbackTimer = null;
	}
}
