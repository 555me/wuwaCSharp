using System;
using AkiClient.Game.Aki.Data.Qte;
using UnrealEngine;

public class CommonQteContinuousClickContext : CommonQteContextBase
{
	public float CurrentEnergyPercent;

	public float TargetEnergyPercent = -1f;

	public float DeltaEnergyPercentPerResponse;

	public float DeltaEnergyPercentPerMs;

	public float EnergyInterpSpeedPerMs;

	private float TargetEnergyPercentCurrent;

	public float MaxComboInterval;

	public bool ProgressOnBegin;

	private bool IsComboTiming;

	private float CurrentComboInterval;

	public int ResponseTimes;

	public CommonQteContinuousClickContext()
	{
		Type = ECommonQteContextType.SingleButtonContinuousClick;
	}

	protected override void OnSetConfig(SCommonQte config)
	{
		SCommonQte_ContinuousClick continuousClickConfig = config.BaseConfig.ContinuousClickConfig;
		CurrentEnergyPercent = continuousClickConfig.InitialEnergyPercent;
		TargetEnergyPercentCurrent = CurrentEnergyPercent;
		TargetEnergyPercent = continuousClickConfig.TargetEnergyPercent;
		DeltaEnergyPercentPerMs = continuousClickConfig.DeltaEnergyPercentPerSecond * (float)TimeUtil.Instance.Millisecond;
		EnergyInterpSpeedPerMs = continuousClickConfig.InterpSpeedForEnergyPercent * (float)TimeUtil.Instance.Millisecond;
		DeltaEnergyPercentPerResponse = continuousClickConfig.DeltaEnergyPercentPerClick;
		MaxComboInterval = ((continuousClickConfig.MaxComboInterval < 0f) ? continuousClickConfig.MaxComboInterval : Math.Max(0f, continuousClickConfig.MaxComboInterval * (float)TimeUtil.Instance.InverseMillisecond));
		ProgressOnBegin = continuousClickConfig.ProgressOnBegin;
		IsComboTiming = false;
		CurrentComboInterval = 0f;
		ResponseTimes = 0;
	}

	protected override void OnResponse()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null || (!IsPending() && !IsPendingSuccess()))
		{
			return;
		}
		if (IsPending())
		{
			if (IsComboTiming)
			{
				CurrentComboInterval = 0f;
			}
			ResponseTimes++;
			TargetEnergyPercentCurrent += DeltaEnergyPercentPerResponse;
			CommonQteController.Instance.PlayExtraEffect(HandleId);
			CommonQteController.Instance.PlayQteAudio(Config.AudioConfig.AudioEventResponse, UiActor);
			AudioSystem.Instance.SetRtpcValue("perform_qte_progress_default", GetProgress(), (Nullable)new SetRtpcValueArgs
			{
				Actor = UiActor
			});
		}
		CheckQteConditionAndDoSuccess();
	}

	protected override void OnQtePendingSuccess()
	{
		CommonQteController.Instance.WaitQteEnd(HandleId);
	}

	public override bool CheckQteConditionMatch()
	{
		SCommonQte? config = Config;
		if (config != null && config.BaseConfig.ContinuousClickConfig.EnableForceFailMode)
		{
			return false;
		}
		bool num = DeltaEnergyPercentPerResponse > 0f && CurrentEnergyPercent >= TargetEnergyPercent;
		bool flag = DeltaEnergyPercentPerResponse < 0f && CurrentEnergyPercent <= TargetEnergyPercent;
		return num | flag;
	}

	protected override void OnUpdateTime(float delta)
	{
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)200, (ELogAuthor)68, "Context中获取不到Config", new ReadOnlySpan<(string, object)>(("QteId", (object)QteId)));
			CommonQteController.Instance.StopCurrentQte();
			return;
		}
		PassTime += delta;
		if (IsPending() && IsComboTiming && MaxComboInterval >= 0f)
		{
			CurrentComboInterval += delta;
			if (CurrentComboInterval > MaxComboInterval)
			{
				QteFail();
				return;
			}
		}
		float currentEnergyPercent = CurrentEnergyPercent;
		if (IsPending())
		{
			TargetEnergyPercentCurrent = MathUtils.Instance.Clamp(TargetEnergyPercentCurrent, 0f, 100f);
			bool num = DeltaEnergyPercentPerResponse > 0f && TargetEnergyPercentCurrent >= TargetEnergyPercent;
			bool flag = DeltaEnergyPercentPerResponse < 0f && TargetEnergyPercentCurrent <= TargetEnergyPercent;
			if (!num && !flag)
			{
				TargetEnergyPercentCurrent = MathUtils.Instance.Clamp(TargetEnergyPercentCurrent + DeltaEnergyPercentPerMs * delta, 0f, 100f);
			}
		}
		if (EnergyInterpSpeedPerMs > 0f)
		{
			CurrentEnergyPercent = MathUtils.Instance.InterpConstantTo(CurrentEnergyPercent, TargetEnergyPercentCurrent, delta, EnergyInterpSpeedPerMs);
		}
		else
		{
			CurrentEnergyPercent = TargetEnergyPercentCurrent;
		}
		bool flag2 = currentEnergyPercent != CurrentEnergyPercent;
		if (!CheckQteConditionAndDoSuccess())
		{
			if (!IsPermanent && PassTime > Duration)
			{
				QteFail();
			}
			if (IsPending() & flag2)
			{
				AudioSystem.Instance.SetRtpcValue("perform_qte_progress_default", GetProgress(), (Nullable)new SetRtpcValueArgs
				{
					Actor = UiActor
				});
			}
		}
	}

	protected override string? OnGetAction(int? index = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		SCommonQteButton uIConfig = Config.BaseConfig.ContinuousClickConfig.UIConfig;
		return CommonQteContextBase.GetQteActionNameByActionId((uIConfig.ActionId > 0) ? uIConfig.ActionId : TEnumAsByte<ECommonQteInputAction>.op_Implicit(uIConfig.Action), QteId);
	}

	protected override SCommonQte_ContinuousClick? OnGetUiConfig()
	{
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return Config.BaseConfig.ContinuousClickConfig;
	}

	protected override SCommonQteButton? GetUiButtonConfig()
	{
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return Config.BaseConfig.ContinuousClickConfig.UIConfig;
	}

	public override bool IsAttachToActor()
	{
		return Config?.BaseConfig.ContinuousClickConfig.IsAttachToActor ?? false;
	}

	public override SCommonQte_Attach? GetAttachConfig()
	{
		return Config?.BaseConfig.ContinuousClickConfig.AttachConfig;
	}

	public override float GetProgress()
	{
		if (TargetEnergyPercent > 0f)
		{
			return CurrentEnergyPercent / TargetEnergyPercent;
		}
		return 0f;
	}

	public void StartComboTiming()
	{
		IsComboTiming = true;
		CurrentComboInterval = 0f;
	}
}
