using System;
using AkiClient.Game.Aki.Data.Qte;
using UnrealEngine;

public class CommonQteLongPressContext : CommonQteContextBase
{
	public float InitProgress;

	public float MaxProgress;

	public float TargetProgress;

	public float IncreaseSpeed;

	public float DecreaseSpeed;

	public float CurrentProgress;

	public int ProgressAudioHandle;

	public int RegressAudioHandle;

	private bool IsPressing;

	private bool CheckInResponseEnd;

	private bool IsInResponseEnd;

	public CommonQteLongPressContext()
	{
		Type = ECommonQteContextType.SingleButtonLongPress;
	}

	protected override void OnSetConfig(SCommonQte config)
	{
		SCommonQte_LongPress longPressConfig = config.BaseConfig.LongPressConfig;
		InitProgress = longPressConfig.InitProgress;
		MaxProgress = longPressConfig.MaxProgress;
		TargetProgress = longPressConfig.TargetProgress;
		IncreaseSpeed = longPressConfig.IncreaseSpeed * (float)TimeUtil.Instance.Millisecond;
		DecreaseSpeed = longPressConfig.DecreaseSpeed * (float)TimeUtil.Instance.Millisecond;
		CheckInResponseEnd = longPressConfig.IsCheckOnRelease;
		CurrentProgress = InitProgress;
	}

	protected override void OnResponse()
	{
		if (!((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null) && (IsPending() || IsPendingSuccess()))
		{
			if (IsPending())
			{
				IsPressing = true;
				CommonQteController.Instance.PlayExtraEffect(HandleId);
				AudioHandle = CommonQteController.Instance.PlayQteAudio(Config.AudioConfig.AudioEventResponse, UiActor);
			}
			CheckQteConditionAndDoSuccess();
		}
	}

	protected override void OnResponseEnd()
	{
		IsPressing = false;
		CommonQteController.Instance.StopExtraEffect(HandleId);
		if (AudioHandle != 0)
		{
			CommonQteController.Instance.StopQteAudio(AudioHandle);
			AudioHandle = 0;
		}
		if (CheckInResponseEnd)
		{
			IsInResponseEnd = true;
			CheckQteConditionAndDoSuccess();
			IsInResponseEnd = false;
		}
	}

	protected override void OnUpdateTime(float delta)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)200, (ELogAuthor)68, "Context中获取不到Config", new ReadOnlySpan<(string, object)>(("QteId", (object)QteId)));
			CommonQteController.Instance.StopCurrentQte();
			return;
		}
		PassTime += delta;
		float currentProgress = CurrentProgress;
		if (IsPressing)
		{
			CurrentProgress = Math.Min(MaxProgress, CurrentProgress + IncreaseSpeed * delta);
		}
		else
		{
			CurrentProgress = Math.Max(0f, CurrentProgress - DecreaseSpeed * delta);
		}
		bool flag = currentProgress != CurrentProgress;
		if (CheckQteConditionAndDoSuccess())
		{
			return;
		}
		if (!IsPermanent && PassTime > Duration)
		{
			QteFail();
		}
		if (!(IsPending() & flag))
		{
			return;
		}
		AudioSystem.Instance.SetRtpcValue("perform_qte_progress_default", GetProgress(), (Nullable)new SetRtpcValueArgs
		{
			Actor = UiActor
		});
		if (CurrentProgress > currentProgress)
		{
			if (RegressAudioHandle != 0)
			{
				CommonQteController.Instance.StopQteAudio(RegressAudioHandle);
				RegressAudioHandle = 0;
			}
			if (ProgressAudioHandle == 0 && Config.AudioConfig.AudioEventProgress != (TSoftObjectPtr<UAkAudioEvent>)null)
			{
				ProgressAudioHandle = CommonQteController.Instance.PlayQteAudio(Config.AudioConfig.AudioEventProgress, UiActor);
				CommonQteController.Instance.SeekAudio(Number.op_Implicit((CurrentProgress - InitProgress) / IncreaseSpeed), Config.AudioConfig.AudioEventProgress, UiActor, ProgressAudioHandle);
			}
		}
		else if (CurrentProgress < currentProgress)
		{
			if (ProgressAudioHandle != 0)
			{
				CommonQteController.Instance.StopQteAudio(ProgressAudioHandle);
				ProgressAudioHandle = 0;
			}
			if (RegressAudioHandle == 0 && Config.AudioConfig.AudioEventRegress != (TSoftObjectPtr<UAkAudioEvent>)null)
			{
				RegressAudioHandle = CommonQteController.Instance.PlayQteAudio(Config.AudioConfig.AudioEventRegress, UiActor);
				CommonQteController.Instance.SeekAudio(Number.op_Implicit((TargetProgress - CurrentProgress) / DecreaseSpeed), Config.AudioConfig.AudioEventRegress, UiActor, RegressAudioHandle);
			}
		}
	}

	protected override void OnQteFail()
	{
		StopQteAudio();
	}

	protected override void OnQteSuccess()
	{
		StopQteAudio();
	}

	protected void StopQteAudio()
	{
		if (ProgressAudioHandle != 0)
		{
			CommonQteController.Instance.StopQteAudio(ProgressAudioHandle, Config.AudioConfig.AudioEventProgressFadeOutTime);
			ProgressAudioHandle = 0;
		}
		if (RegressAudioHandle != 0)
		{
			CommonQteController.Instance.StopQteAudio(RegressAudioHandle, Config.AudioConfig.AudioEventRegressFadeOutTime);
			RegressAudioHandle = 0;
		}
	}

	protected override string? OnGetAction(int? index = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		SCommonQteButton uIConfig = Config.BaseConfig.LongPressConfig.UIConfig;
		return CommonQteContextBase.GetQteActionNameByActionId((uIConfig.ActionId > 0) ? uIConfig.ActionId : TEnumAsByte<ECommonQteInputAction>.op_Implicit(uIConfig.Action), QteId);
	}

	protected override SCommonQte_LongPress? OnGetUiConfig()
	{
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return Config.BaseConfig.LongPressConfig;
	}

	protected override SCommonQteButton? GetUiButtonConfig()
	{
		if ((UnrealScriptStructProxy)(object)Config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		return Config.BaseConfig.LongPressConfig.UIConfig;
	}

	public override bool CheckQteConditionMatch()
	{
		if (CheckInResponseEnd)
		{
			if (IsInResponseEnd)
			{
				return CheckProgressCondition();
			}
			return false;
		}
		return CheckProgressCondition();
	}

	private bool CheckProgressCondition()
	{
		return CurrentProgress >= TargetProgress;
	}

	public override float GetProgress()
	{
		return CurrentProgress * 0.01f;
	}

	public override bool IsAttachToActor()
	{
		return Config?.BaseConfig.LongPressConfig.IsAttachToActor ?? false;
	}

	public override SCommonQte_Attach? GetAttachConfig()
	{
		return Config?.BaseConfig.LongPressConfig.AttachConfig;
	}
}
