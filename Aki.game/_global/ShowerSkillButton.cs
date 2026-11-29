using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class ShowerSkillButton : UiPanelBase
{
	private class EShowerSkillButtonDefine
	{
		public const int Button = 0;

		public const int CoolDownItem = 1;

		public const int CoolDownBarSprite = 2;

		public const int CoolDownText = 3;

		public const int SkillIconSprite = 4;
	}

	private const int SKILL_COOLDOWN_INTERVAL = 100;

	private const float SKILL_COOLDOWN_LOOP_INTERVAL = 0.1f;

	private Action? OnPressCallback;

	private bool Enable;

	private Action? DisabledHintCallback;

	private UUIItem? CoolDownUiItem;

	private UUIText? CoolDownUiText;

	private UUISprite? CoolDownBarUiSprite;

	private float CurrentCoolDownTime;

	private float TotalCoolDownTime;

	private double CoolDownStartTime;

	private TimerHandle? ChangeCoolDownRefreshTimerId;

	private readonly TimerHandle? HideCdTimerId;

	private readonly int CdFixedPoint = 1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnButtonClick)) };
	}

	protected override void OnStart()
	{
		CoolDownUiItem = GetItem(1);
		CoolDownBarUiSprite = GetSprite(2);
		CoolDownUiText = GetText(3);
		SetSkillButtonEnable(bEnable: true);
	}

	private void SetSkillButtonEnable(bool bEnable)
	{
		Enable = bEnable;
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(bEnable);
		}
	}

	public void TickSkillCoolDown(float delta)
	{
		if (!(CurrentCoolDownTime <= 0f) && !(TotalCoolDownTime <= 0f) && CoolDownBarUiSprite != null)
		{
			double num = (Time.Instance.WorldTimeSeconds - CoolDownStartTime) / (double)TotalCoolDownTime;
			CoolDownBarUiSprite.SetFillAmount((float)num);
			CoolDownUiText.SetText(CurrentCoolDownTime.ToString($"F{CdFixedPoint}"), true);
		}
	}

	public void ResetSkillCoolDown()
	{
		SetSkillButtonEnable(bEnable: true);
		UUIItem? coolDownUiItem = CoolDownUiItem;
		if (coolDownUiItem != null)
		{
			coolDownUiItem.SetUIActive(false);
		}
		ResetCoolDownTimer();
		CurrentCoolDownTime = 0f;
	}

	private void ResetCoolDownTimer()
	{
		if (ChangeCoolDownRefreshTimerId != null && TimerSystem.Instance.Has(ChangeCoolDownRefreshTimerId))
		{
			TimerSystem.Instance.Remove(ChangeCoolDownRefreshTimerId);
		}
		if (HideCdTimerId != null && TimerSystem.Instance.Has(HideCdTimerId))
		{
			TimerSystem.Instance.Remove(HideCdTimerId);
		}
	}

	public void PlaySwitchCd()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("ShowerVisionChangeCoolDown");
		if (intConfig.HasValue && intConfig.GetValueOrDefault() != 0)
		{
			float num = (float)TimeUtil.Instance.SetTimeSecond(intConfig.Value);
			PlaySkillTimeDown(num, num);
		}
	}

	private void PlaySkillTimeDown(float coolDownTime, float totalCoolDown)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		ResetCoolDownTimer();
		CurrentCoolDownTime = 0f;
		if (coolDownTime <= 0f)
		{
			CoolDownUiItem.SetUIActive(false);
			SetSkillButtonEnable(bEnable: true);
			return;
		}
		CurrentCoolDownTime = coolDownTime;
		TotalCoolDownTime = totalCoolDown;
		CoolDownStartTime = Time.Instance.WorldTimeSeconds - (double)(totalCoolDown - coolDownTime);
		UUIText? coolDownUiText = CoolDownUiText;
		if (coolDownUiText != null)
		{
			coolDownUiText.SetText(CurrentCoolDownTime.ToString($"F{CdFixedPoint}"), true);
		}
		ChangeCoolDownRefreshTimerId = TimerSystem.Instance.Forever((TTimerAction)OnSkillCoolDownRefresh, 100f, 1f, (Stat)null, (string)null, true);
		RefreshTimeDilationAtTimerCreate(ChangeCoolDownRefreshTimerId);
		CoolDownUiItem.SetUIActive(true);
		SetSkillButtonEnable(bEnable: false);
	}

	private void OnSkillCoolDownRefresh(float delta)
	{
		CurrentCoolDownTime -= 0.1f;
		CurrentCoolDownTime = (float)(Math.Round(CurrentCoolDownTime * 10f) / 10.0);
		if (CurrentCoolDownTime > 0f)
		{
			CoolDownUiText.SetText(CurrentCoolDownTime.ToString($"F{CdFixedPoint}"), true);
		}
		else
		{
			FinishSkillCoolDown();
		}
	}

	protected void FinishSkillCoolDown()
	{
		ResetSkillCoolDown();
	}

	private void RefreshTimeDilationAtTimerCreate(TimerHandle timerId)
	{
		float timeDilation = GetTimeDilation();
		if (timeDilation != 1f)
		{
			if (timeDilation > 0f)
			{
				TimerSystem.Instance.ChangeDilation(timerId, timeDilation, (string)null);
			}
			else
			{
				TimerSystem.Instance.Pause(timerId, (string)null);
			}
		}
	}

	private float GetTimeDilation()
	{
		return Time.Instance.TimeDilation;
	}

	public void SetPressCallback(Action onPressCallback)
	{
		OnPressCallback = onPressCallback;
	}

	private void OnButtonClick()
	{
		if (Enable)
		{
			if (DisabledHintCallback != null)
			{
				DisabledHintCallback();
			}
			else
			{
				OnPressCallback?.Invoke();
			}
		}
	}

	public void SetSkillIconSprite(string path)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(4);
		SetSpriteByPath(path, sprite, setSize: true);
		UActorComponent componentByClass = ((UActorComponent)sprite).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteTransition.StaticClass()));
		UUISpriteTransition uiSpriteTransition = (UUISpriteTransition)(object)((componentByClass is UUISpriteTransition) ? componentByClass : null);
		UniTaskExtensions.Forget(SetSpriteTransitionByPath(path, uiSpriteTransition, (EUISelectableSelectionState)5));
	}

	public void SetButtonInteractive(bool value)
	{
		((UUISelectableComponent)GetButton(0)).SetSelfInteractive(value);
	}

	public void SetDisabledHint(Action? callback)
	{
		DisabledHintCallback = callback;
	}
}
