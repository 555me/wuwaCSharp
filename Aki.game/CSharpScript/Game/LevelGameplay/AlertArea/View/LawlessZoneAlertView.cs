using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.AlertArea.View;

public class LawlessZoneAlertView : UiTickViewBase
{
	private AlertAreaBarProgress? LeftBarProgress;

	private AlertAreaBarProgress? RightBarProgress;

	private int AreaId;

	private float AlertValue;

	private EAlertVisualState AlertVisualState;

	private EProgressUpdateState ProgressUpdateState;

	private float BarProgressPercent;

	private float DecreaseBarProgressPercent;

	private float StartBarProgressPercent;

	private float StartDecreaseBarProgressPercent;

	private float TargetProgressPercent;

	private float ProgressUpdateElapsed;

	private BattleUiTweenAnimPlayer? TweenPlayer;

	private bool IsStartTweenPlaying;

	private bool IsResetTweenPlaying;

	private bool IsIncreaseTweenPlaying;

	private bool IsMaxTweenPlaying;

	private bool IsStateAddTweenPlaying;

	private bool TargetStealthState;

	private bool DisplayedStealthState;

	private bool HasPendingStealthChange;

	private float? PendingStealthAlertValue;

	private int AlertScreenEffectHandleId;

	private float AlertScreenEffectTimer;

	private bool IsAlertScreenEffectPersistent;

	private int FullAlertScreenEffectHandleId;

	public LawlessZoneAlertView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		AreaId = (int)OpenParam;
		AlertValue = ClampAlertValue(AlertAreaModel.Instance.GetAreaAlertValue(AreaId));
		LeftBarProgress = new AlertAreaBarProgress();
		RightBarProgress = new AlertAreaBarProgress();
		LeftBarProgress.Initialize(GetSprite(0), GetSprite(1), GetTexture(3), GetSprite(2));
		RightBarProgress.Initialize(GetSprite(4), GetSprite(5), GetTexture(7), GetSprite(6));
		BarProgressPercent = AlertValue;
		DecreaseBarProgressPercent = AlertValue;
		TargetProgressPercent = AlertValue;
		AlertVisualState = ((AlertValue >= 100f) ? EAlertVisualState.Full : EAlertVisualState.Normal);
		SetBarProgressByPercent(AlertValue, showFrontLight: false);
		SetDecreaseBarProgressByPercent(AlertValue);
		InitializeTweens();
		PlayStartTween();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int, float>(EEventName.OnUpdateAreaAlertValue, OnUpdateAreaAlertValue);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int, float>(EEventName.OnUpdateAreaAlertValue, OnUpdateAreaAlertValue);
	}

	protected override void OnTick(float delta)
	{
		UpdateBarProgress(delta);
		TickAlertScreenEffect(delta);
	}

	protected override void OnBeforeDestroy()
	{
		ClearTweens();
		StopAlertScreenEffect();
		StopFullAlertScreenEffect();
		LeftBarProgress = null;
		RightBarProgress = null;
		AreaId = 0;
		AlertValue = 0f;
		AlertVisualState = EAlertVisualState.Normal;
		ProgressUpdateState = EProgressUpdateState.Idle;
		BarProgressPercent = 0f;
		DecreaseBarProgressPercent = 0f;
		StartBarProgressPercent = 0f;
		StartDecreaseBarProgressPercent = 0f;
		TargetProgressPercent = 0f;
		ProgressUpdateElapsed = 0f;
		TargetStealthState = false;
		DisplayedStealthState = false;
		HasPendingStealthChange = false;
		PendingStealthAlertValue = null;
	}

	public void SetStealthState(bool enabled)
	{
		TargetStealthState = enabled;
		if (!enabled)
		{
			PendingStealthAlertValue = null;
		}
		if (IsAlertAnimationPlaying())
		{
			HasPendingStealthChange = true;
		}
		else
		{
			ApplyStealthState();
		}
	}

	private void OnUpdateAreaAlertValue(int areaId, float value)
	{
		if (AreaId != areaId)
		{
			return;
		}
		AlertValue = ClampAlertValue(AlertAreaModel.Instance.GetAreaAlertValue(areaId));
		if (DisplayedStealthState)
		{
			bool flag = AlertValue < BarProgressPercent;
			SyncProgressImmediately(AlertValue);
			if (flag)
			{
				StopAlertScreenEffect();
			}
			else
			{
				ReconcileAlertScreenEffectWhileStealth(AlertValue);
			}
		}
		else if (TargetStealthState && IsAlertAnimationPlaying())
		{
			PendingStealthAlertValue = AlertValue;
		}
		else
		{
			ChangeTargetProgress(AlertValue);
		}
	}

	private void ChangeTargetProgress(float targetPercent)
	{
		TargetProgressPercent = ClampAlertValue(targetPercent);
		if (TargetProgressPercent > BarProgressPercent)
		{
			StartIncrease();
		}
		else if (TargetProgressPercent < BarProgressPercent || TargetProgressPercent < DecreaseBarProgressPercent)
		{
			StartDecrease();
		}
		else
		{
			CompleteAlertAnimation();
		}
	}

	private void StartIncrease()
	{
		StopStartAnimation();
		StopMaxAnimation();
		StopDecreaseAnimation();
		if (IsResetTweenPlaying)
		{
			ForceCompleteResetTween();
		}
		StartBarProgressPercent = BarProgressPercent;
		DecreaseBarProgressPercent = BarProgressPercent;
		StartDecreaseBarProgressPercent = BarProgressPercent;
		ProgressUpdateElapsed = 0f;
		SetDecreaseBarProgressByPercent(DecreaseBarProgressPercent);
		if (AlertVisualState == EAlertVisualState.Normal)
		{
			PlayIncreaseTween();
			AlertVisualState = EAlertVisualState.Alerting;
		}
		PlayStateAddTween();
		ProgressUpdateState = EProgressUpdateState.Increase;
		PlayOrRefreshAlertScreenEffect(TargetProgressPercent);
	}

	private void StartDecrease()
	{
		bool num = AlertVisualState == EAlertVisualState.Full || BarProgressPercent >= 100f;
		bool flag = ProgressUpdateState == EProgressUpdateState.Increase || IsIncreaseTweenPlaying;
		StopStartAnimation();
		StopMaxAnimation();
		StopStateAddTween();
		StartBarProgressPercent = BarProgressPercent;
		StartDecreaseBarProgressPercent = DecreaseBarProgressPercent;
		ProgressUpdateElapsed = 0f;
		SetFrontLightActive(active: false);
		StopAlertScreenEffect();
		if (num)
		{
			StartFullAlertRollback();
		}
		else if (IsResetTweenPlaying)
		{
			ProgressUpdateState = EProgressUpdateState.WaitDecreaseReset;
		}
		else if (flag || AlertVisualState == EAlertVisualState.Alerting)
		{
			StartDecreaseAfterAlerting();
		}
		else
		{
			BeginDecreaseProgress();
		}
	}

	private void StartDecreaseAfterAlerting()
	{
		ProgressUpdateState = EProgressUpdateState.WaitDecreaseReset;
		if (IsIncreaseTweenPlaying)
		{
			ForceCompleteIncreaseTween();
		}
		BattleUiTweenAnimPlayer? tweenPlayer = TweenPlayer;
		if (tweenPlayer == null || !tweenPlayer.HasTweenAnim(9))
		{
			AlertVisualState = EAlertVisualState.Normal;
			BeginDecreaseProgress();
		}
		else
		{
			PlayResetTween();
		}
	}

	private void StartFullAlertRollback()
	{
		AlertVisualState = EAlertVisualState.Full;
		ProgressUpdateState = EProgressUpdateState.WaitDecreaseRestart;
		if (IsIncreaseTweenPlaying)
		{
			ForceCompleteIncreaseTween();
		}
		BattleUiTweenAnimPlayer? tweenPlayer = TweenPlayer;
		if (tweenPlayer == null || !tweenPlayer.HasTweenAnim(14))
		{
			AlertVisualState = EAlertVisualState.Normal;
			BeginDecreaseProgress();
		}
		else
		{
			TweenPlayer.PlayTweenAnim(14);
		}
	}

	private void UpdateBarProgress(float delta)
	{
		switch (ProgressUpdateState)
		{
		case EProgressUpdateState.Increase:
			UpdateIncreaseProgress(delta);
			break;
		case EProgressUpdateState.DecreaseProgress:
			UpdateDecreaseProgress(delta);
			break;
		case EProgressUpdateState.DecreaseHold:
			UpdateDecreaseHold(delta);
			break;
		case EProgressUpdateState.DecreaseBuffer:
			UpdateDecreaseBuffer(delta);
			break;
		case EProgressUpdateState.WaitDecreaseReset:
		case EProgressUpdateState.WaitDecreaseRestart:
			break;
		}
	}

	private void UpdateIncreaseProgress(float delta)
	{
		ProgressUpdateElapsed += delta;
		float progressAlpha = GetProgressAlpha(300f);
		BarProgressPercent = Lerp(StartBarProgressPercent, TargetProgressPercent, progressAlpha);
		DecreaseBarProgressPercent = Lerp(StartDecreaseBarProgressPercent, TargetProgressPercent, progressAlpha);
		SetBarProgressByPercent(BarProgressPercent, showFrontLight: true);
		SetDecreaseBarProgressByPercent(DecreaseBarProgressPercent);
		if (progressAlpha >= 1f)
		{
			CompleteIncrease();
		}
	}

	private void UpdateDecreaseProgress(float delta)
	{
		ProgressUpdateElapsed += delta;
		float progressAlpha = GetProgressAlpha(300f);
		BarProgressPercent = Lerp(StartBarProgressPercent, TargetProgressPercent, progressAlpha);
		SetBarProgressByPercent(BarProgressPercent, showFrontLight: false);
		if (progressAlpha >= 1f)
		{
			ChangeProgressUpdateState(EProgressUpdateState.DecreaseHold);
		}
	}

	private void UpdateDecreaseHold(float delta)
	{
		ProgressUpdateElapsed += delta;
		if (ProgressUpdateElapsed >= 200f)
		{
			StartDecreaseBarProgressPercent = DecreaseBarProgressPercent;
			ChangeProgressUpdateState(EProgressUpdateState.DecreaseBuffer);
		}
	}

	private void UpdateDecreaseBuffer(float delta)
	{
		ProgressUpdateElapsed += delta;
		float progressAlpha = GetProgressAlpha(300f);
		DecreaseBarProgressPercent = Lerp(StartDecreaseBarProgressPercent, TargetProgressPercent, progressAlpha);
		SetDecreaseBarProgressByPercent(DecreaseBarProgressPercent);
		if (progressAlpha >= 1f)
		{
			CompleteDecrease();
		}
	}

	private float GetProgressAlpha(float duration)
	{
		return Math.Min(ProgressUpdateElapsed / duration, 1f);
	}

	private void ChangeProgressUpdateState(EProgressUpdateState state)
	{
		ProgressUpdateState = state;
		ProgressUpdateElapsed = 0f;
	}

	private void CompleteIncrease()
	{
		ProgressUpdateState = EProgressUpdateState.Idle;
		SetFrontLightActive(active: false);
		if (BarProgressPercent >= 100f)
		{
			AlertVisualState = EAlertVisualState.Full;
			StopAlertScreenEffect();
			PlayMaxTween();
			PlayFullAlertScreenEffect();
			TryApplyPendingStealthState();
		}
		else
		{
			TryPlayResetAfterIncrease();
		}
	}

	private void CompleteDecrease()
	{
		ProgressUpdateState = EProgressUpdateState.Idle;
		AlertVisualState = EAlertVisualState.Normal;
		TryApplyPendingStealthState();
	}

	private void TryPlayResetAfterIncrease()
	{
		if (ProgressUpdateState == EProgressUpdateState.Idle && AlertVisualState == EAlertVisualState.Alerting && !IsIncreaseTweenPlaying && !IsResetTweenPlaying)
		{
			BattleUiTweenAnimPlayer? tweenPlayer = TweenPlayer;
			if (tweenPlayer != null && tweenPlayer.HasTweenAnim(9))
			{
				PlayResetTween();
				return;
			}
			AlertVisualState = EAlertVisualState.Normal;
			TryApplyPendingStealthState();
		}
	}

	private void CompleteAlertAnimation()
	{
		ProgressUpdateState = EProgressUpdateState.Idle;
		SetFrontLightActive(active: false);
		TryApplyPendingStealthState();
	}

	private void OnReStartComplete()
	{
		if (ProgressUpdateState == EProgressUpdateState.WaitDecreaseRestart)
		{
			AlertVisualState = EAlertVisualState.Normal;
			BeginDecreaseProgress();
		}
	}

	private void BeginDecreaseProgress()
	{
		StartBarProgressPercent = BarProgressPercent;
		StartDecreaseBarProgressPercent = DecreaseBarProgressPercent;
		ProgressUpdateElapsed = 0f;
		ProgressUpdateState = EProgressUpdateState.DecreaseProgress;
	}

	private void OnIncreaseComplete()
	{
		IsIncreaseTweenPlaying = false;
		TryPlayResetAfterIncrease();
		if (AlertVisualState != EAlertVisualState.Alerting)
		{
			TryApplyPendingStealthState();
		}
	}

	private void OnStartComplete()
	{
		IsStartTweenPlaying = false;
		TryApplyPendingStealthState();
	}

	private void OnResetComplete()
	{
		IsResetTweenPlaying = false;
		AlertVisualState = EAlertVisualState.Normal;
		if (ProgressUpdateState == EProgressUpdateState.WaitDecreaseReset)
		{
			BeginDecreaseProgress();
		}
		else
		{
			TryApplyPendingStealthState();
		}
	}

	private void OnMaxComplete()
	{
		IsMaxTweenPlaying = false;
		StopFullAlertScreenEffect();
		TryApplyPendingStealthState();
	}

	private void OnStateAddComplete()
	{
		IsStateAddTweenPlaying = false;
		TryApplyPendingStealthState();
	}

	private void ApplyStealthState()
	{
		HasPendingStealthChange = false;
		if (DisplayedStealthState != TargetStealthState)
		{
			if (!TargetStealthState)
			{
				SyncProgressImmediately(AlertAreaModel.Instance.GetAreaAlertValue(AreaId));
			}
			DisplayedStealthState = TargetStealthState;
			if (DisplayedStealthState)
			{
				TweenPlayer?.StopTweenAnim(11);
				TweenPlayer?.PlayTweenAnim(10);
			}
			else
			{
				TweenPlayer?.StopTweenAnim(10);
				TweenPlayer?.PlayTweenAnim(11);
			}
		}
	}

	private void TryApplyPendingStealthState()
	{
		if (IsAlertAnimationPlaying())
		{
			return;
		}
		if (PendingStealthAlertValue.HasValue)
		{
			bool flag = PendingStealthAlertValue.Value < BarProgressPercent;
			SyncProgressImmediately(PendingStealthAlertValue.Value);
			if (flag)
			{
				StopAlertScreenEffect();
			}
			else
			{
				ReconcileAlertScreenEffectWhileStealth(PendingStealthAlertValue.Value);
			}
			PendingStealthAlertValue = null;
		}
		if (HasPendingStealthChange)
		{
			ApplyStealthState();
		}
	}

	private bool IsAlertAnimationPlaying()
	{
		if (ProgressUpdateState == EProgressUpdateState.Idle && !IsStartTweenPlaying && !IsResetTweenPlaying && !IsIncreaseTweenPlaying && !IsMaxTweenPlaying)
		{
			return IsStateAddTweenPlaying;
		}
		return true;
	}

	private void SyncProgressImmediately(float value)
	{
		StopAlertAnimations();
		value = ClampAlertValue(value);
		AlertValue = value;
		BarProgressPercent = value;
		DecreaseBarProgressPercent = value;
		StartBarProgressPercent = value;
		StartDecreaseBarProgressPercent = value;
		TargetProgressPercent = value;
		ProgressUpdateElapsed = 0f;
		ProgressUpdateState = EProgressUpdateState.Idle;
		AlertVisualState = ((value >= 100f) ? EAlertVisualState.Full : EAlertVisualState.Normal);
		SetBarProgressByPercent(value, showFrontLight: false);
		SetDecreaseBarProgressByPercent(value);
	}

	private void InitializeTweens()
	{
		TweenPlayer = new BattleUiTweenAnimPlayer();
		InitializeTween(EChildComponent.AniStart);
		InitializeTween(EChildComponent.AniReset);
		InitializeTween(EChildComponent.AniStealthIn);
		InitializeTween(EChildComponent.AniStealthOut);
		InitializeTween(EChildComponent.AniIncrease);
		InitializeTween(EChildComponent.AniMax);
		InitializeTween(EChildComponent.AniReStart);
		InitializeTween(EChildComponent.AniStateAdd);
		RegisterTweenCallbacks();
	}

	private void InitializeTween(EChildComponent component)
	{
		TweenPlayer?.InitTweenAnim((int)component, GetItem((int)component), stopOnInited: true);
	}

	private void RegisterTweenCallbacks()
	{
		TweenPlayer?.RegisterOnComplete(8, OnStartComplete);
		TweenPlayer?.RegisterOnComplete(9, OnResetComplete);
		TweenPlayer?.RegisterOnComplete(12, OnIncreaseComplete);
		TweenPlayer?.RegisterOnComplete(13, OnMaxComplete);
		TweenPlayer?.RegisterOnComplete(14, OnReStartComplete);
		TweenPlayer?.RegisterOnComplete(15, OnStateAddComplete);
	}

	private void ClearTweens()
	{
		TweenPlayer?.Clear(stopAll: true);
		TweenPlayer = null;
		IsStartTweenPlaying = false;
		IsResetTweenPlaying = false;
		IsIncreaseTweenPlaying = false;
		IsMaxTweenPlaying = false;
		IsStateAddTweenPlaying = false;
	}

	private void StopStartAnimation()
	{
		TweenPlayer?.StopTweenAnim(8);
		IsStartTweenPlaying = false;
	}

	private void StopAlertAnimations()
	{
		StopIncreaseAnimation();
		StopDecreaseAnimation();
		StopMaxAnimation();
		ProgressUpdateState = EProgressUpdateState.Idle;
		SetFrontLightActive(active: false);
	}

	private void StopMaxAnimation()
	{
		TweenPlayer?.StopTweenAnim(13);
		IsMaxTweenPlaying = false;
		StopFullAlertScreenEffect();
	}

	private void StopIncreaseAnimation()
	{
		TweenPlayer?.StopTweenAnim(12);
		IsIncreaseTweenPlaying = false;
		StopStateAddTween();
	}

	private void StopStateAddTween()
	{
		TweenPlayer?.StopTweenAnim(15);
		IsStateAddTweenPlaying = false;
	}

	private void StopDecreaseAnimation()
	{
		bool flag = ProgressUpdateState == EProgressUpdateState.WaitDecreaseReset;
		bool flag2 = ProgressUpdateState == EProgressUpdateState.WaitDecreaseRestart;
		if ((flag | flag2) || ProgressUpdateState == EProgressUpdateState.DecreaseProgress || ProgressUpdateState == EProgressUpdateState.DecreaseHold || ProgressUpdateState == EProgressUpdateState.DecreaseBuffer)
		{
			ProgressUpdateState = EProgressUpdateState.Idle;
		}
		if (flag)
		{
			ForceCompleteResetTween();
		}
		else if (flag2)
		{
			TweenPlayer?.ForceCompleteTweenAnim(14);
			AlertVisualState = EAlertVisualState.Normal;
		}
		else
		{
			TweenPlayer?.StopTweenAnim(14);
		}
	}

	private void ForceCompleteIncreaseTween()
	{
		IsIncreaseTweenPlaying = false;
		TweenPlayer?.ForceCompleteTweenAnim(12);
	}

	private void ForceCompleteResetTween()
	{
		IsResetTweenPlaying = false;
		TweenPlayer?.ForceCompleteTweenAnim(9);
		AlertVisualState = EAlertVisualState.Normal;
	}

	private void PlayIncreaseTween()
	{
		IsIncreaseTweenPlaying = TweenPlayer?.HasTweenAnim(12) ?? false;
		TweenPlayer?.PlayTweenAnim(12);
	}

	private void PlayStartTween()
	{
		IsStartTweenPlaying = TweenPlayer?.HasTweenAnim(8) ?? false;
		TweenPlayer?.PlayTweenAnim(8);
	}

	private void PlayResetTween()
	{
		IsResetTweenPlaying = TweenPlayer?.HasTweenAnim(9) ?? false;
		TweenPlayer?.PlayTweenAnim(9);
	}

	private void PlayMaxTween()
	{
		IsMaxTweenPlaying = TweenPlayer?.HasTweenAnim(13) ?? false;
		TweenPlayer?.PlayTweenAnim(13);
	}

	private void PlayStateAddTween()
	{
		IsStateAddTweenPlaying = TweenPlayer?.HasTweenAnim(15) ?? false;
		TweenPlayer?.PlayTweenAnim(15);
	}

	private static float ClampAlertValue(float value)
	{
		return Math.Clamp(value, 0f, 100f);
	}

	private static float Lerp(float start, float end, float alpha)
	{
		return start + (end - start) * alpha;
	}

	private void SetBarProgressByPercent(float percent, bool showFrontLight)
	{
		LeftBarProgress?.SetBarProgressByPercent(percent, showFrontLight);
		RightBarProgress?.SetBarProgressByPercent(percent, showFrontLight);
	}

	private void SetDecreaseBarProgressByPercent(float percent)
	{
		LeftBarProgress?.SetDecreaseBarProgressByPercent(percent);
		RightBarProgress?.SetDecreaseBarProgressByPercent(percent);
	}

	private void SetFrontLightActive(bool active)
	{
		LeftBarProgress?.SetFrontLightActive(active);
		RightBarProgress?.SetFrontLightActive(active);
	}

	private void PlayOrRefreshAlertScreenEffect(float value)
	{
		if (AlertScreenEffectHandleId == 0)
		{
			string effectPath = EffectUtil.GetEffectPath("LawlessZoneScreenEffect");
			AlertScreenEffectHandleId = ScreenEffectModel.Instance.PlayScreenEffect(effectPath, "Ui.GameplayUi");
		}
		if (value >= 80f)
		{
			IsAlertScreenEffectPersistent = true;
			AlertScreenEffectTimer = 0f;
		}
		else
		{
			IsAlertScreenEffectPersistent = false;
			AlertScreenEffectTimer = 3000f;
		}
	}

	private void TickAlertScreenEffect(float delta)
	{
		if (AlertScreenEffectHandleId != 0 && !IsAlertScreenEffectPersistent && !(AlertScreenEffectTimer <= 0f))
		{
			AlertScreenEffectTimer -= delta;
			if (AlertScreenEffectTimer <= 0f)
			{
				StopAlertScreenEffect();
			}
		}
	}

	private void ReconcileAlertScreenEffectWhileStealth(float value)
	{
		if (value <= 0f || value >= 100f)
		{
			StopAlertScreenEffect();
		}
		else if (AlertScreenEffectHandleId != 0)
		{
			if (value >= 80f)
			{
				IsAlertScreenEffectPersistent = true;
				AlertScreenEffectTimer = 0f;
			}
			else
			{
				IsAlertScreenEffectPersistent = false;
				AlertScreenEffectTimer = 3000f;
			}
		}
	}

	private void StopAlertScreenEffect()
	{
		AlertScreenEffectTimer = 0f;
		IsAlertScreenEffectPersistent = false;
		if (AlertScreenEffectHandleId != 0)
		{
			ScreenEffectModel.Instance.EndScreenEffect(AlertScreenEffectHandleId);
			AlertScreenEffectHandleId = 0;
		}
	}

	private void PlayFullAlertScreenEffect()
	{
		StopFullAlertScreenEffect();
		string effectPath = EffectUtil.GetEffectPath("LawlessZoneFailScreenEffect");
		FullAlertScreenEffectHandleId = ScreenEffectModel.Instance.PlayScreenEffect(effectPath, "Ui.GameplayUi");
	}

	private void StopFullAlertScreenEffect()
	{
		if (FullAlertScreenEffectHandleId != 0)
		{
			ScreenEffectModel.Instance.EndScreenEffect(FullAlertScreenEffectHandleId);
			FullAlertScreenEffectHandleId = 0;
		}
	}
}
