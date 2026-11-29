using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Qte;
using AkiClient.Game.Aki.Data.QuickTimeAction;
using AkiClient.Game.Aki.Data.QuickTimeAction.Customization;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Input.BattleInputData;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickTimeAction.Context;

public class QtaCustomizationLimitedHoldLogic : QtaCustomizationBaseLogic
{
	private SQtaCustomization_LimitedHold? SubConfig;

	private readonly QtaCzProgress MainProgress = new QtaCzProgress();

	private readonly List<QtaCzBgBar> BgBarList = new List<QtaCzBgBar>();

	private int TimesRelease;

	private int TimesLimit;

	private float TimeoutOnPressCheck;

	private float TimeoutOnIdleCheck;

	private float PassTimeWithDilation;

	private readonly QtaCzBgAnchor BgAnchor = new QtaCzBgAnchor();

	private readonly List<string> Actions = new List<string>();

	private bool IsPressing;

	private readonly Dictionary<int, List<float>> EventParamMap = new Dictionary<int, List<float>>();

	private bool IsEnterFxPlayed;

	private bool IsValidState;

	public override void OnSetConfig(QtaCustomizationContext qtaContext, SQta qtaConfig, BP_QtaCustomizationBase_C daConfig)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)qtaConfig == (UnrealScriptStructProxy)null || daConfig == null)
		{
			QtaLog.Error((QtaContextBase?)qtaContext, "限次长按Qta初始化：缺少配置", default(ReadOnlySpan<(string, object)>));
			QtaController.Instance.StopCurrentQta();
			return;
		}
		if (!(daConfig is BP_QtaCustomization_LimitedHold_C bP_QtaCustomization_LimitedHold_C))
		{
			QtaLog.Error((QtaContextBase?)qtaContext, "限次长按Qta初始化：配置的DA类型不正确", default(ReadOnlySpan<(string, object)>));
			QtaController.Instance.StopCurrentQta();
			return;
		}
		SQtaCustomization_LimitedHold config = bP_QtaCustomization_LimitedHold_C.Config;
		if (config.ProgressList.Num() < 1)
		{
			QtaLog.Error((QtaContextBase?)qtaContext, "限次长按Qta初始化：缺少副(背景)进度条配置", default(ReadOnlySpan<(string, object)>));
			QtaController.Instance.StopCurrentQta();
			return;
		}
		QtaConfig = qtaConfig;
		SubConfig = config;
		QtaContext = qtaContext;
		MainProgress.InitByConfig(config.MainProgress, TEnumAsByte<EQtaCustomization_ProgressResetType>.op_Implicit(config.MainProgressResetType));
		for (int i = 0; i < config.ProgressList.Num(); i++)
		{
			QtaCzBgBar qtaCzBgBar = new QtaCzBgBar();
			qtaCzBgBar.InitByConfig(config.ProgressList.Get(i));
			BgBarList.Add(qtaCzBgBar);
		}
		TimesLimit = config.TimesLimit;
		TimeoutOnPressCheck = config.TimeoutOnPress * (float)TimeUtil.Instance.InverseMillisecond;
		TimeoutOnIdleCheck = config.TimeoutOnIdle * (float)TimeUtil.Instance.InverseMillisecond;
		Actions.Clear();
		for (int j = 0; j < qtaConfig.BaseConfig.InputConfig.Num(); j++)
		{
			Nullable val = qtaConfig.BaseConfig.InputConfig.Get(j)?.Action;
			int index = (val.HasValue ? TEnumAsByte<ECommonQteInputAction>.op_Implicit(val.GetValueOrDefault()) : 0);
			if (QtaActionNames.Has(index))
			{
				Actions.Add(QtaActionNames.Get(index));
			}
		}
		foreach (string action2 in Actions)
		{
			BattleInputData battleInputData = InputModel.Instance?.GetCurrentInputData();
			if (battleInputData != null)
			{
				EInputAction? action = battleInputData.GetAction(action2);
				if (action.HasValue && InputController.Instance.IsKeyDown(action.Value))
				{
					IsPressing = true;
					break;
				}
			}
		}
	}

	public override void OnQtaStart()
	{
		if (!((UnrealScriptStructProxy)(object)SubConfig == (UnrealScriptStructProxy)null) && QtaContext != null)
		{
			QtaCustomizationLimitedHoldLogic qtaCustomizationLimitedHoldLogic = (QtaCustomizationLimitedHoldLogic)QtaContext.QtaCustomizationLogic;
			BgAnchor.InitParam(qtaCustomizationLimitedHoldLogic.GetBgValue());
			AddEvents();
		}
	}

	private void AddEvents()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		int num = SubConfig?.SpeedTriggerList.Num() ?? 0;
		if (num <= 0)
		{
			return;
		}
		EventParamMap.Clear();
		for (int i = 0; i < num; i++)
		{
			SQtaCustomizationParam_Event sQtaCustomizationParam_Event = SubConfig.SpeedTriggerList.Get(i);
			if (GameplayTagExtensions.TagId(sQtaCustomizationParam_Event.EventTag) == 0)
			{
				QtaLog.Error((QtaContextBase?)QtaContext, "限次长按Qta初始化：事件触发配置缺少tag", default(ReadOnlySpan<(string, object)>));
				continue;
			}
			EventParamMap[GameplayTagExtensions.TagId(sQtaCustomizationParam_Event.EventTag)] = new List<float> { sQtaCustomizationParam_Event.Param1, sQtaCustomizationParam_Event.Param2 };
		}
		if (EventParamMap.Count > 0 && !EventSystem.Instance.Has(EEventName.CheckClientEvent, (Delegate)new Action<FGameplayTag>(OnCheckClientEvent)))
		{
			EventSystem.Instance.Add(EEventName.CheckClientEvent, (Delegate)new Action<FGameplayTag>(OnCheckClientEvent));
		}
	}

	private void RemoveEvents()
	{
		if (EventSystem.Instance.Has(EEventName.CheckClientEvent, (Delegate)new Action<FGameplayTag>(OnCheckClientEvent)))
		{
			EventSystem.Instance.Remove(EEventName.CheckClientEvent, (Delegate)new Action<FGameplayTag>(OnCheckClientEvent));
		}
	}

	private void OnCheckClientEvent(FGameplayTag tag)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (EventParamMap.TryGetValue(GameplayTagExtensions.TagId(tag), out List<float> value))
		{
			SetSpeed(value[0], value[1]);
		}
	}

	public override List<string>? OnGetActions()
	{
		return Actions;
	}

	private void SetSpeed(float frontSpeed, float bgSpeed)
	{
		MainProgress.SetSpeed(frontSpeed);
		foreach (QtaCzBgBar bgBar in BgBarList)
		{
			bgBar.CzProgress.SetSpeed(bgSpeed);
		}
	}

	public override void OnQtaResponse(bool press = true)
	{
		if (press)
		{
			OnResponseStart();
		}
		else
		{
			OnResponseEnd();
		}
	}

	private void OnResponseStart()
	{
		if (!((UnrealScriptStructProxy)(object)SubConfig == (UnrealScriptStructProxy)null) && !((UnrealScriptStructProxy)(object)QtaConfig == (UnrealScriptStructProxy)null) && QtaContext != null && (QtaContext.IsPending() || QtaContext.IsPendingSuccess()))
		{
			if (QtaContext.IsPending())
			{
				IsPressing = true;
				QtaController.Instance.PlayEffect(EQtaPromptType.按下提示, QtaContext.HandleId);
			}
			CheckCanEnd();
		}
	}

	private void OnResponseEnd()
	{
		IsPressing = false;
		TimesRelease++;
		if (QtaContext != null)
		{
			QtaController.Instance.PlayEffect(EQtaPromptType.抬起提示, QtaContext.HandleId);
			CheckCanEnd();
		}
	}

	public override void OnUpdateTime(float delta)
	{
		if ((UnrealScriptStructProxy)(object)SubConfig == (UnrealScriptStructProxy)null)
		{
			QtaLog.Error((QtaContextBase?)QtaContext, "Context中获取不到Config", default(ReadOnlySpan<(string, object)>));
			QtaController.Instance.StopCurrentQta();
		}
		else
		{
			if (QtaContext == null)
			{
				return;
			}
			PassTime += delta;
			PassTimeWithDilation += delta * Time.Instance.TimeDilation * Time.Instance.FlowTimeDilation;
			MainProgress.Update(delta, IsPressing);
			foreach (QtaCzBgBar bgBar in BgBarList)
			{
				bgBar.CzProgress.Update(delta);
			}
			if (!CheckCanEnd())
			{
				CheckEnterValidRange();
				if (!QtaContext.IsPermanent && PassTime > QtaContext.Duration)
				{
					QtaContext.SetQtaResult(EQtaResult.Timeout);
				}
			}
		}
	}

	public override float GetProgress()
	{
		return MainProgress.Progress;
	}

	public override float GetBgProgress(int index = 0)
	{
		if (index >= 0 && index < BgBarList.Count)
		{
			return BgBarList[index].CzProgress.Progress;
		}
		return 0f;
	}

	public QtaCzBgBarValue GetBgValue(int index = 0)
	{
		QtaCzBgBarValue qtaCzBgBarValue = new QtaCzBgBarValue();
		if (index >= 0 && index < BgBarList.Count)
		{
			qtaCzBgBarValue.Anchor = BgBarList[index].Anchor;
			qtaCzBgBarValue.Angle = BgBarList[index].Angle;
			qtaCzBgBarValue.Progress = BgBarList[index].CzProgress.Progress;
		}
		return qtaCzBgBarValue;
	}

	private void CheckEnterValidRange()
	{
		bool flag = CheckIsValid();
		if (IsValidState == flag)
		{
			return;
		}
		if (flag)
		{
			if (!IsEnterFxPlayed)
			{
				IsEnterFxPlayed = true;
				QtaController.Instance.PlayEffect(EQtaPromptType.进入有效范围提示, QtaContext.HandleId);
				QtaController.Instance.OnQtaMoment(QtaContext.HandleId, EQtaMomentName.EnterValidRange);
			}
		}
		else if (IsEnterFxPlayed)
		{
			IsEnterFxPlayed = false;
			QtaController.Instance.PlayEffect(EQtaPromptType.离开有效范围提示, QtaContext.HandleId);
			QtaController.Instance.OnQtaMoment(QtaContext.HandleId, EQtaMomentName.ExitValidRange);
		}
		IsValidState = flag;
	}

	public bool IsWithinRange()
	{
		return CheckIsValid();
	}

	protected override bool CheckIsValid()
	{
		float mainPct = 1f - GetProgress();
		float bgProgress = GetBgProgress();
		return BgAnchor.CheckIsValid(mainPct, bgProgress);
	}

	private bool CheckCanEnd()
	{
		if (QtaContext.State != EQtaState.Pending)
		{
			return true;
		}
		if (CheckCanEndInner())
		{
			QtaContext.SetQtaResult(CheckIsValid() ? EQtaResult.Success : EQtaResult.Fail);
			return true;
		}
		return false;
	}

	private bool CheckCanEndInner()
	{
		if (TimesRelease < TimesLimit && (!IsPressing || !(TimeoutOnPressCheck > 0f) || !(PassTimeWithDilation > TimeoutOnPressCheck)) && (IsPressing || !(TimeoutOnIdleCheck > 0f) || !(PassTimeWithDilation > TimeoutOnIdleCheck)))
		{
			return MainProgress.IsFinish;
		}
		return true;
	}

	public override void OnQtaEnd(bool success = false)
	{
		RemoveEvents();
		QtaLog.Info((QtaContextBase?)QtaContext, "OnQtaEnd:定制型-限次长按型", default(ReadOnlySpan<(string, object)>));
	}
}
