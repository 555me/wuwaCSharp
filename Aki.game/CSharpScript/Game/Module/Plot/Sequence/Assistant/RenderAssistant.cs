using System;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Core.Common;
using CSharpScript.Game.GameSettings;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class RenderAssistant : SeqBaseAssistant
{
	private bool IsEachSet;

	private bool IsAllSet;

	private readonly FName EyesLightName = new FName("LightDisableSwitch");

	private float IsEnableMobileKuroSpotlightsShadow;

	private bool IsMuteMetalFxDevice;

	private readonly PreStreamScheduler PreStream = new PreStreamScheduler();

	public override void PreAllPlay(Action<bool>? callback = null)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		if (Model.IsControlEntity)
		{
			return;
		}
		IsEnableMobileKuroSpotlightsShadow = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.Mobile.EnableKuroSpotlightsShadow");
		RenderUtil.CloseToonSceneShadow();
		RenderUtil.OpenMobileSpotLightShadow();
		GameSettingsDeviceRender.Instance.SetSequenceFrameRateLimit();
		if (Info.Instance.IsLowMemoryDevice)
		{
			int value = UStreamableRenderAsset.EncodeStreamingLODBiasMapping(0, 0, 0, 3, 4);
			UKuroSequencePerformanceManager.SimpleExecuteCommand($"r.Streaming.RuntimeLODBiasDeviceMappingIndices {value}");
		}
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.AutoExposure 0", (APlayerController)null);
		}
		Model.PreviousMotionBlur = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.MotionBlur.Amount");
		if (Model.PreviousMotionBlur != 0f)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MotionBlur.Amount 0", (APlayerController)null);
		}
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, RenderDataManager.Instance.GetEyesParameterMaterialParameterCollection(), EyesLightName, 0f);
		GameSettingsDeviceRender.Instance.TemporaryDisableFrameGeneration("PrePlaySequence");
		ULevelSequence currentSequence = Model.GetCurrentSequence();
		UKuroSequencePerformanceManager.OpenKuroPerformanceMode(currentSequence);
		if (UKuroStaticLibrary.GetEnableMobileLowStreaming(currentSequence))
		{
			float? num;
			if (currentSequence == null)
			{
				num = null;
			}
			else
			{
				UKuroSequenceConsoleCommandDataAsset sequenceDataAsset = currentSequence.SequenceDataAsset;
				num = ((sequenceDataAsset != null) ? new float?(sequenceDataAsset.MobileLowStreamingScale) : ((float?)null));
			}
			float? num2 = num;
			if (num2.HasValue)
			{
				GameModeModel.Instance.ScaleStreamingSource(EStreamingSourceScaleType.Plot, num2.Value);
			}
		}
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(819, ((object)UKuroSequencePerformanceManager.GetPerformanceMode()/*cast due to constrained. prefix*/).ToString());
		}
		IsAllSet = true;
		int? currentValue = GameSettingsManager.Instance.GetCurrentValue(EFunction.METALFX);
		if (Model.GetType() == EPlotSequenceType.过场 && GameSettingsDeviceRender.Instance.IsMetalFxDevice() && currentValue.HasValue && currentValue > 0)
		{
			IsMuteMetalFxDevice = true;
			GameSettingsUtils.ApplyMetalFxEnable(0);
		}
	}

	public override void PreEachPlay()
	{
		IsEachSet = true;
		PreStream.Collect();
	}

	public override void EachStop()
	{
		IsEachSet = false;
		PreStream.Release();
	}

	public override void AllStop(Action<bool>? callback = null)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		if (!Model.IsControlEntity)
		{
			RenderUtil.OpenToonSceneShadow();
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Mobile.EnableKuroSpotlightsShadow {IsEnableMobileKuroSpotlightsShadow}", (APlayerController)null);
			if (Info.Instance.IsLowMemoryDevice)
			{
				int value = UStreamableRenderAsset.EncodeStreamingLODBiasMapping(0, 1, 2, 3, 4);
				UKuroSequencePerformanceManager.SimpleExecuteCommand($"r.Streaming.RuntimeLODBiasDeviceMappingIndices {value}");
			}
			GameSettingsDeviceRender.Instance.CancleSequenceFrameRateLimit();
			if (Info.Instance.IsPcOrGamepadPlatform())
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.AutoExposure 1", (APlayerController)null);
			}
			if (Model.PreviousMotionBlur != 0f)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.MotionBlur.Amount {Model.PreviousMotionBlur}", (APlayerController)null);
			}
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, RenderDataManager.Instance.GetEyesParameterMaterialParameterCollection(), EyesLightName, 1f);
			GameSettingsDeviceRender.Instance.CancelTemporaryDisableFrameGeneration("PrePlaySequence");
			UKuroSequencePerformanceManager.CloseKuroPerformanceMode();
			GameModeModel.Instance.CleanScaleStreamingSource(EStreamingSourceScaleType.Plot);
			if (PerfSightController.IsEnable)
			{
				UPerfSightHelper.PostEvent(819, ((object)UKuroSequencePerformanceManager.GetPerformanceMode()/*cast due to constrained. prefix*/).ToString());
			}
			ReleaseSeqStreamingData();
			PreStream.Release();
			if (IsMuteMetalFxDevice)
			{
				IsMuteMetalFxDevice = false;
				GameSettingsUtils.ApplyMetalFxEnable(1);
			}
			IsAllSet = false;
		}
	}

	public override void End()
	{
		if (IsEachSet)
		{
			EachStop();
		}
		if (IsAllSet)
		{
			AllStop();
		}
	}

	public void TickPreStream()
	{
		PreStream.Tick();
	}

	public bool CheckSeqStreamingData()
	{
		bool result = true;
		if (!SequenceRenderSettings.GetTexureStreamingEnable(GameSettingsManager.Instance.GetCurrentValue(EFunction.IMAGEQUALITY).HasValue ? ((EGameQualitySettingLevel)GameSettingsManager.Instance.GetCurrentValue(EFunction.IMAGEQUALITY).Value) : EGameQualitySettingLevel.Middle))
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "当前画质等级不开启纹理流送", default(ReadOnlySpan<(string, object)>));
			return result;
		}
		BP_SequenceData_C sequenceData = Model.SequenceData;
		bool gmForceCollectExtraTexture = SequenceController.Instance.GmForceCollectExtraTexture;
		for (int i = 0; i < sequenceData.剧情资源.Num(); i++)
		{
			ULevelSequence val = sequenceData.剧情资源.Get(i);
			bool flag = sequenceData.CollectExtraTexture | gmForceCollectExtraTexture;
			if (!UKuroSequenceRuntimeFunctionLibrary.HandleSeqTexStreaming(val, true, flag))
			{
				result = false;
			}
		}
		if (!Model.DoNotHandlePlayerForControlEntityMode && Model.SequenceData.NeedSwitchMainCharacter && Model.MainSeqCharacterMesh != null && !UKuroMeshTextureFunctionLibrary.IsSkeletalMeshComponentStreamingComplete(Model.MainSeqCharacterMesh))
		{
			result = false;
		}
		return result;
	}

	public void ReleaseSeqStreamingData()
	{
		if (!SequenceRenderSettings.GetTexureStreamingEnable(GameSettingsManager.Instance.GetCurrentValue(EFunction.IMAGEQUALITY).HasValue ? ((EGameQualitySettingLevel)GameSettingsManager.Instance.GetCurrentValue(EFunction.IMAGEQUALITY).Value) : EGameQualitySettingLevel.Middle))
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)7, "当前画质等级不开启纹理流送", default(ReadOnlySpan<(string, object)>));
			return;
		}
		BP_SequenceData_C sequenceData = Model.SequenceData;
		bool gmForceCollectExtraTexture = SequenceController.Instance.GmForceCollectExtraTexture;
		for (int i = 0; i < sequenceData.剧情资源.Num(); i++)
		{
			ULevelSequence val = sequenceData.剧情资源.Get(i);
			bool flag = sequenceData.CollectExtraTexture | gmForceCollectExtraTexture;
			UKuroSequenceRuntimeFunctionLibrary.HandleSeqTexStreaming(val, false, flag);
		}
		if (!Model.DoNotHandlePlayerForControlEntityMode && Model.SequenceData.NeedSwitchMainCharacter && Model.MainSeqCharacterMesh != null)
		{
			UKuroMeshTextureFunctionLibrary.HandleSkeletalMeshComponentStreaming(Model.MainSeqCharacterMesh, false);
		}
	}

	public void SetMotionBlurState(bool isEnable)
	{
		if (isEnable)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MotionBlurQuality 4", (APlayerController)null);
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MotionBlurQuality 0", (APlayerController)null);
		}
	}

	public override void CmdShadowUpdate()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.CacheMode3CacheUpdateIntervalsOverride 0,0,0", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.CSMMode3EnableUpdateIntervalOverride 1", (APlayerController)null);
	}

	public RenderAssistant()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
	}
}
