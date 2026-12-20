using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.RoleLangCustomModel;
using CSharpScript.Game.Render;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Game.GameSettings;

public class GameSettingsUtils : IStaticVariableResetter
{
	private readonly struct RenderDistanceValues(float grassCullDistance, float grass30CullDistanceMax, float farCullDistanceMin, float farCullDistanceMax, float loadingRange, float plannedLoadingRange)
	{
		public readonly float GrassCullDistanceMax = grassCullDistance;

		public readonly float Grass3_0CullDistanceMax = grass30CullDistanceMax;

		public readonly float FarCullDistanceMin = farCullDistanceMin;

		public readonly float FarCullDistanceMax = farCullDistanceMax;

		public readonly float LoadingRange = loadingRange;

		public readonly float PlannedLoadingRange = plannedLoadingRange;
	}

	private sealed class RenderDistanceConfig
	{
		private readonly List<RenderDistanceValues> BaseValues = new List<RenderDistanceValues>();

		public IReadOnlyList<DeviceRenderFeature>? SourceFeatures { get; private set; }

		public RenderDistanceValues MaximumValues { get; private set; }

		public void Load(IReadOnlyList<DeviceRenderFeature> configs)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			float renderDistancePlatformScale = GetRenderDistancePlatformScale();
			BaseValues.Clear();
			foreach (DeviceRenderFeature config in configs)
			{
				BaseValues.Add(CreateBaseRenderDistanceValues(config, renderDistancePlatformScale));
			}
			DeviceRenderFeature val = configs[configs.Count - 1];
			MaximumValues = new RenderDistanceValues((float)val.GrassCullDistanceMax * renderDistancePlatformScale, (float)val.Grass30CullDistanceMax * renderDistancePlatformScale, (float)val.FarCullDistanceMinMax * renderDistancePlatformScale, (float)val.FarCullDistanceMaxMax * renderDistancePlatformScale, (float)val.LoadingRangeScaleMax / 100f * renderDistancePlatformScale, (float)val.PlannedLoadingRangeScaleMax / 100f * renderDistancePlatformScale);
			SourceFeatures = configs;
		}

		public RenderDistanceValues GetBaseValues(int stepIndex)
		{
			int count = BaseValues.Count;
			int renderDistanceQualityIndex = GameSettingsDeviceRender.GetRenderDistanceQualityIndex(stepIndex, count);
			RenderDistanceValues result = BaseValues[renderDistanceQualityIndex];
			int renderDistanceRecommendStepIndex = GameSettingsDeviceRender.GetRenderDistanceRecommendStepIndex(renderDistanceQualityIndex, count);
			if (renderDistanceQualityIndex == count - 1 || stepIndex == renderDistanceRecommendStepIndex)
			{
				return result;
			}
			int index = renderDistanceQualityIndex + 1;
			RenderDistanceValues renderDistanceValues = BaseValues[index];
			int renderDistanceRecommendStepIndex2 = GameSettingsDeviceRender.GetRenderDistanceRecommendStepIndex(index, count);
			float num = (float)(stepIndex - renderDistanceRecommendStepIndex) / (float)(renderDistanceRecommendStepIndex2 - renderDistanceRecommendStepIndex);
			return new RenderDistanceValues(result.GrassCullDistanceMax + (renderDistanceValues.GrassCullDistanceMax - result.GrassCullDistanceMax) * num, result.Grass3_0CullDistanceMax + (renderDistanceValues.Grass3_0CullDistanceMax - result.Grass3_0CullDistanceMax) * num, result.FarCullDistanceMin + (renderDistanceValues.FarCullDistanceMin - result.FarCullDistanceMin) * num, result.FarCullDistanceMax + (renderDistanceValues.FarCullDistanceMax - result.FarCullDistanceMax) * num, result.LoadingRange + (renderDistanceValues.LoadingRange - result.LoadingRange) * num, result.PlannedLoadingRange + (renderDistanceValues.PlannedLoadingRange - result.PlannedLoadingRange) * num);
		}
	}

	private static int? NvidiaSuperSamplingQualityCache;

	private static int? KuroLocalRenderSettingIndexCache;

	private static bool XessEnabled;

	private static bool Fsr3FgEnable;

	private static EFFXFIApplyMode Fsr3FgApplyMode;

	private static Dictionary<int, int>? Fsr3FgSwitchStates;

	private static bool Fsr3FgInTemporaryApplyState;

	private const string GrassCullDistanceKey = "r.Kuro.Foliage.GrassCullDistanceMax";

	private const string Grass3_0CullDistanceKey = "r.Kuro.Foliage.Grass3_0CullDistanceMax";

	private const string FarCullMinKey = "r.Kuro.Foliage.FarCullDistanceMin";

	private const string FarCullMaxKey = "r.Kuro.Foliage.FarCullDistanceMax";

	private const string MobileGrassCullDistanceKey = "r.Kuro.Foliage.MobileGrassCullDistanceMax";

	private const string MobileGrass3_0CullDistanceKey = "r.Kuro.Foliage.MobileGrass3_0CullDistanceMax";

	private const string MobileFarCullMinKey = "r.Kuro.Foliage.MobileFarCullDistanceMin";

	private const string MobileFarCullMaxKey = "r.Kuro.Foliage.MobileFarCullDistanceMax";

	private const string GrassLodKey = "foliage.LODDistanceScale";

	private const string LoadingKey = "wp.Runtime.LoadingRangeScale";

	private const string PlannedKey = "wp.Runtime.PlannedLoadingRangeScale";

	private static RenderDistanceConfig? DistanceConfig;

	private static int? AppliedDistanceQuality;

	private static bool HasAppliedRenderDistance;

	private static float? GrassLODDistanceScaleCache;

	internal static bool IsNonCombatMechaVoiceBlocked { get; private set; }

	internal static event Action? NonCombatMechaVoiceSettingChanged;

	static GameSettingsUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Fsr3FgSwitchStates = new Dictionary<int, int>
		{
			{ 0, 0 },
			{ 1, 0 },
			{ 3, 0 },
			{ 4, 0 }
		};
		GrassLODDistanceScaleCache = null;
	}

	public static void ResetStaticDefaultValue()
	{
		NvidiaSuperSamplingQualityCache = null;
		KuroLocalRenderSettingIndexCache = null;
		XessEnabled = false;
		Fsr3FgEnable = false;
		Fsr3FgApplyMode = EFFXFIApplyMode.Default;
		Fsr3FgInTemporaryApplyState = false;
		Fsr3FgSwitchStates = null;
		GrassLODDistanceScaleCache = null;
		DistanceConfig = null;
		AppliedDistanceQuality = null;
		HasAppliedRenderDistance = false;
		IsNonCombatMechaVoiceBlocked = false;
		NonCombatMechaVoiceSettingChanged = null;
	}

	public static bool ApplyBlockNonCombatMechaVoice(int value)
	{
		bool flag = value == 1;
		if (IsNonCombatMechaVoiceBlocked != flag)
		{
			IsNonCombatMechaVoiceBlocked = flag;
			NonCombatMechaVoiceSettingChanged?.Invoke();
		}
		return true;
	}

	public static bool ApplyVolume(float value, string volumeTag)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UAkGameplayStatics.SetRTPCValue((UAkRtpc)null, value, 0, (AActor)null, FNameUtil.GetDynamicFName(volumeTag).Value);
		if (volumeTag == "volume_master")
		{
			ApplyAudioHapticVolumeCompensation(value);
		}
		return true;
	}

	private static void ApplyAudioHapticVolumeCompensation(float masterVolume)
	{
		if (!(masterVolume <= 0f))
		{
			UKuroAudioStatics.SetDualSenseAudioHapticVolumeComp(100f / masterVolume);
		}
	}

	public static bool ApplyImageQualityOnly(int value)
	{
		if (UKuroRenderingRuntimeBPPluginBPLibrary.GetCVarFloat("r.Kuro.Movie.EnableCGMovieRendering") > 0f)
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)11, "当前在movie 渲染模式下不应用配置", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(800, value.ToString());
			UPerfSightHelper.PostEvent(814, GameSettingsDeviceRender.Instance.GetD3D12Type().ToString());
			UPerfSightHelper.PostEvent(815, GameSettingsDeviceRender.Instance.CPUFrequency.ToString());
			UPerfSightHelper.PostEvent(816, GameSettingsDeviceRender.Instance.CPUCoresIncludingHyperthreads.ToString());
			UPerfSightHelper.PostEvent(825, GameSettingsDeviceRender.Instance.IsVulkanRHI().ToString());
			UPerfSightHelper.PostEvent(841, GameSettingsDeviceRender.Instance.IsMetalCpp().ToString());
		}
		FCrashSightProxy.SetCustomData("DX12", GameSettingsDeviceRender.Instance.GetD3D12Type().ToString());
		FCrashSightProxy.SetCustomData("Vulkan", GameSettingsDeviceRender.Instance.IsVulkanRHI().ToString());
		FCrashSightProxy.SetCustomData("Metal-cpp", GameSettingsDeviceRender.Instance.IsMetalCpp().ToString());
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		if (gameUserSettings == null)
		{
			Log.Instance.Info((ELogModule)250, (ELogAuthor)65, "GetGameUserSettings失败", new ReadOnlySpan<(string, object)>(("qualityLevel", (object)value)));
			return false;
		}
		RestoreGrassLodDistanceBase();
		bool flag = Info.Instance.IsPcOrGamepadPlatform();
		bool flag2 = Info.Instance.IsMobilePlatform();
		bool flag3 = Info.Instance.IsPs5Platform();
		bool flag4 = Info.Instance.IsXboxPlatform() && !Info.Instance.IsWinGDKPlatform();
		int? num = null;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("isPcOrGamepadPlatform", flag.ToString());
		buffer[1] = ("isMobilePlatform", flag2.ToString());
		buffer[2] = ("isPs5Platform", flag3.ToString());
		buffer[3] = ("isXboxConsolePlatform", flag4.ToString());
		instance.Info((ELogModule)250, (ELogAuthor)65, "ApplyImageQualityOnly: ", (ReadOnlySpan<(string, object)>)buffer);
		if (flag)
		{
			if (flag3 | flag4)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("platform", flag3 ? "PS5" : "Xbox");
				buffer2[1] = ("menuQualityLevel", value);
				buffer2[2] = ("gameQualitySettingLevel", value);
				instance2.Info((ELogModule)250, (ELogAuthor)60, "优先应用的画质等级[done]@[Console]", (ReadOnlySpan<(string, object)>)buffer2);
				gameUserSettings.SetGameQualitySettingLevel((float)value);
				if (flag3)
				{
					num = value;
				}
			}
			else
			{
				gameUserSettings.SetGameQualitySettingLevel((float)value);
				if (Info.Instance.IsMacPlatform())
				{
					if (value > 2)
					{
						UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ScreenPercentage 70", (APlayerController)null);
					}
					else
					{
						switch (value)
						{
						case 2:
							UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ScreenPercentage 65", (APlayerController)null);
							break;
						case 1:
							UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ScreenPercentage 60", (APlayerController)null);
							break;
						case 0:
							UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ScreenPercentage 55", (APlayerController)null);
							break;
						}
					}
				}
				Log.Instance.Info((ELogModule)250, (ELogAuthor)65, "优先应用的画质等级[done]@[Pc或手柄平台]", new ReadOnlySpan<(string, object)>(("quality level", (object)value)));
			}
			gameUserSettings.ApplySettings(true);
			if (num.HasValue)
			{
				ApplyPs5RenderResolution(num.Value);
			}
		}
		else if (flag2)
		{
			gameUserSettings.SetMobileGameQualitySettingLevel((float)value);
			Log.Instance.Info((ELogModule)250, (ELogAuthor)65, "优先应用的画质等级[done]@[移动端平台]", new ReadOnlySpan<(string, object)>(("quality level", (object)value)));
		}
		ReApplyMaterialQualityLevel(value);
		RefreshDistanceSettingsAfterQuality(value);
		return true;
	}

	private static void ApplyPs5RenderResolution(int gameQualitySettingLevel)
	{
		string consoleModelName = UKuroStaticLibrary.GetConsoleModelName();
		bool flag = consoleModelName == "PS5PRO";
		int num = ((flag && gameQualitySettingLevel == 1) ? 50 : 77);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.ScreenPercentage {num}", (APlayerController)null);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("consoleModelName", consoleModelName);
		buffer[1] = ("isPs5Pro", flag.ToString());
		buffer[2] = ("gameQualitySettingLevel", gameQualitySettingLevel);
		buffer[3] = ("qualityMode", (gameQualitySettingLevel == 1) ? "性能优先" : "画质优先");
		buffer[4] = ("screenPercentage", num);
		instance.Info((ELogModule)250, (ELogAuthor)60, "PS5渲染分辨率配置", (ReadOnlySpan<(string, object)>)buffer);
	}

	public static void SetIsCustomImageQuality(bool value)
	{
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.IsCustomImageQuality, value);
	}

	public static bool ReApplyMaterialQualityLevel(int? value = null)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		int? num = value ?? GameSettingsManager.Instance.GetCurrentValue(EFunction.IMAGEQUALITY);
		if (!num.HasValue)
		{
			return false;
		}
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, RenderDataManager.Instance.GetGlobalShaderParameters(), new FName("KuroMaterialQualityLevel"), (float)num.Value);
		return true;
	}

	public static bool ApplyShadowQuality(int value)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"sg.ShadowQuality {value}", (APlayerController)null);
		if (GameSettingsManager.Instance.IsValid(EFunction.SCENEAO))
		{
			ApplySceneAo(GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.SCENEAO), value);
		}
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(808, value.ToString());
		}
		return true;
	}

	public static bool ApplyDisplayMode(int value)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		EWindowMode[] array = new EWindowMode[2]
		{
			(EWindowMode)1,
			(EWindowMode)2
		};
		int num = MathUtils.Instance.Clamp(value, 0, array.Length - 1);
		EWindowMode fullscreenMode = array[num];
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		gameUserSettings.SetFullscreenMode(fullscreenMode);
		gameUserSettings.ApplySettings(true);
		EventSystem.Instance.Emit(EEventName.SetDisplayMode);
		return true;
	}

	public static bool ApplyResourceStandard(int value)
	{
		return true;
	}

	public static bool ApplyResolution(int value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		FIntPoint resolutionByList = GameSettingsDeviceRender.Instance.GetResolutionByList(value);
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		gameUserSettings.SetScreenResolution(resolutionByList);
		gameUserSettings.ApplySettings(true);
		if (PerfSightController.IsEnable)
		{
			int num = 1;
			if (resolutionByList.X > 4000)
			{
				num = 4;
			}
			else if (resolutionByList.X > 3000)
			{
				num = 3;
			}
			else if (resolutionByList.X > 2000)
			{
				num = 2;
			}
			UPerfSightHelper.PostEvent(803, num.ToString());
		}
		EventSystem.Instance.Emit(EEventName.SetResolution);
		return true;
	}

	public static bool ApplyBrightness(float value)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		float num = 2.2f;
		num = ((!(value < 0f)) ? MathUtils.Instance.Lerp(2.2f, 3.5f, value) : MathUtils.Instance.Lerp(1.5f, 2.2f, value + 1f));
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.TonemapperGamma {num}", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.LUT.Regenerate 1", (APlayerController)null);
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, RenderDataManager.Instance.GetUiShowBrightnessMaterialParameterCollection(), RenderConfig.UIShowBrightness, num);
		return true;
	}

	public static bool ApplyHighestFps(int value)
	{
		int frameByList = GameSettingsDeviceRender.Instance.GetFrameByList(value);
		GameSettingsDeviceRender.Instance.ApplyFrameRate(frameByList);
		return true;
	}

	public static bool ApplyNiagaraQuality(int value)
	{
		if (!Info.Instance.IsPcOrGamepadPlatform())
		{
			bool flag = GameSettingsDeviceRender.Instance.IsIosAndAndroidHighDevice();
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.DisableDistortion {((!((value > 0) & flag)) ? 1 : 0)}", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"fx.Niagara.QualityLevel {((value > 0) ? 1 : 0)}", (APlayerController)null);
		}
		else
		{
			int value2 = value + 1;
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"fx.Niagara.QualityLevel {value2}", (APlayerController)null);
		}
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(807, value.ToString());
		}
		return true;
	}

	public static bool ApplyImageDetail(int value)
	{
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(805, value.ToString());
		}
		if (!Info.Instance.IsPcOrGamepadPlatform())
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Kuro.ToonOutlineDrawDistanceMobile {((value > 1) ? 500 : 500)}", (APlayerController)null);
			int value2 = MathUtils.Instance.Clamp(value, 0, 2);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"foliage.DensityType {value2}", (APlayerController)null);
			bool flag = GameSettingsDeviceRender.Instance.IsAndroidPlatformScreenBetter();
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Mobile.SceneObjMobileSSR {(((value > 2) & flag) ? 1 : 0)}", (APlayerController)null);
			bool flag2 = GameSettingsDeviceRender.Instance.IsAndroidPlatformNotLow();
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Mobile.TreeRimLight {(((value > 2) & flag2) ? 1 : 0)}", (APlayerController)null);
			AWorldSettings val = UObjectGlobals.GetWorld((UObject)(object)GlobalData.World).K2_GetWorldSettings();
			int num = MathUtils.Instance.Clamp(value, 0, 2) + 1;
			if (val != null && val.bEnableWorldPartition)
			{
				Log.Instance.Info((ELogModule)250, (ELogAuthor)60, "UpdateFoliageDataLayer", new ReadOnlySpan<(string, object)>(("foliageDataLayerValue", (object)num)));
				UKuroRenderingRuntimeBPPluginBPLibrary.UpdateFoliageDataLayer((UObject)(object)GlobalData.World, num);
			}
			bool flag3 = flag && GameSettingsDeviceRender.Instance.IsAndroidAdreno();
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Kuro.AutoExposure {(((value > 2) & flag3) ? 1 : 0)}", (APlayerController)null);
			UStreamableRenderAsset.SetKuroStreamingQualityLevel(value);
			Log.Instance.Info((ELogModule)250, (ELogAuthor)93, "SetKuroStreamingQualityLevel", new ReadOnlySpan<(string, object)>(("streamingQualityLevel", (object)value)));
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Kuro.ToonOutlineDrawDistancePc {((value > 1) ? 4000 : 2000)}", (APlayerController)null);
			int videoMemoryGB = UKuroStaticLibrary.GetVideoMemoryGB();
			int num2 = ((videoMemoryGB > 2) ? ((value != 0) ? (value + 1) : 0) : ((value >= 2) ? (value - 1) : 0));
			UStreamableRenderAsset.SetKuroStreamingQualityLevel(num2);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("videoMemoryGB", videoMemoryGB);
			buffer[1] = ("streamingQualityLevel", num2);
			instance.Info((ELogModule)250, (ELogAuthor)93, "SetKuroStreamingQualityLevel", (ReadOnlySpan<(string, object)>)buffer);
		}
		return true;
	}

	public static bool ApplyAntiAliasing(int value)
	{
		if (!Info.Instance.IsPcOrGamepadPlatform())
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.DefaultFeature.AntiAliasing {((value != 0) ? 2 : 0)}", (APlayerController)null);
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.DefaultFeature.AntiAliasing {((value != 0) ? 2 : 0)}", (APlayerController)null);
		}
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(802, value.ToString());
		}
		return true;
	}

	public static bool ApplySceneAo(int value, int? shadowQualityOverride = null)
	{
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			int value2 = ((value > 0) ? (-1) : 0);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.AmbientOcclusionLevels {value2}", (APlayerController)null);
			RenderDataManager.Instance.SetGrassAo(value);
			if (value > 1)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.DistanceFieldAO 1", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.DistanceFieldAOQuality {value}", (APlayerController)null);
			}
			else
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.DistanceFieldAO 0", (APlayerController)null);
			}
			if (PerfSightController.IsEnable)
			{
				UPerfSightHelper.PostEvent(810, value.ToString());
			}
		}
		else
		{
			bool flag = GameSettingsDeviceRender.Instance.IsAndroidPlatformAOValid() || GameSettingsDeviceRender.Instance.IsIOSPlatformAOValid() || GameSettingsDeviceRender.Instance.IsOpenHarmonyPlatformAOValid();
			int num = ((((shadowQualityOverride ?? GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.SHADOWQUALITY)) > 0) & flag) ? value : 0);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Mobile.SSAO {num}", (APlayerController)null);
			UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, RenderDataManager.Instance.GetGlobalShaderParameters(), new FName("EnableMobileScreenAO"), (float)num);
			RenderDataManager.Instance.SetGrassAo(num);
			if (PerfSightController.IsEnable)
			{
				UPerfSightHelper.PostEvent(810, num.ToString());
			}
		}
		return true;
	}

	public static bool ApplyNpcDensity(int value)
	{
		int num = value;
		int kuroRenderQualityLocalIndex = GameSettingsController.Instance.KuroRenderQualityLocalIndex;
		if (kuroRenderQualityLocalIndex >= 30 && kuroRenderQualityLocalIndex <= 39 && num > 1)
		{
			num = 1;
			Log.Instance.Info((ELogModule)250, (ELogAuthor)60, "KuroLocalRenderSettingIndex Change npcDensity 2", default(ReadOnlySpan<(string, object)>));
		}
		if (UKuroStaticLibrary.IsLowMemoryDevice() && num > 1)
		{
			num = 1;
		}
		CreatureController.Instance.RefreshDensityLevel(num);
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(806, num.ToString());
		}
		return true;
	}

	public static bool ApplyNvidiaSuperSamplingEnable(int value, EGameSettingsApplyReason reason)
	{
		if (Info.Instance.IsPs5Platform())
		{
			return false;
		}
		if (!GameSettingsDeviceRender.Instance.IsDlssGpuDevice())
		{
			return false;
		}
		if (GameSettingsDeviceRender.Instance.IsNvidiaDlessPluginLoaded())
		{
			if (value == 1)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Enable 1", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAASamples 8", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAAFilterSize 1", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.FidelityFX.FSR.SecondaryUpscale 0", (APlayerController)null);
				GameSettingsManager.Instance.ReApply(EFunction.NVIDIADLSSFG, EGameSettingsApplyReason.AnyTime, isLog: false);
				GameSettingsManager.Instance.ReApply(EFunction.NVIDIAREFLEX, EGameSettingsApplyReason.AnyTime, isLog: false);
			}
			else
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Enable 0", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAASamples 4", (APlayerController)null);
				ApplyNvidiaSuperSamplingFrameGenerate(0);
			}
			if (reason != EGameSettingsApplyReason.WhenLoading)
			{
				GameSettingsManager.Instance.ReApply(EFunction.PCVSYNC, reason, isLog: false);
			}
			if (GameSettingsDeviceRender.Instance.InCacheSceneColorMode == 1)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.CacheSceneColor.Start", (APlayerController)null);
			}
			if (PerfSightController.IsEnable)
			{
				UPerfSightHelper.PostEvent(804, value.ToString());
			}
		}
		return true;
	}

	public static bool ApplyNvidiaSuperSamplingFrameGenerate(int value)
	{
		if (!GameSettingsDeviceRender.Instance.IsDlss3GpuDevice())
		{
			return false;
		}
		if (GameSettingsDeviceRender.Instance.IsStreamlineDlssgPluginLoaded())
		{
			GameSettingsDeviceRender.Instance.EnableDLSSG(value);
			if (PerfSightController.IsEnable)
			{
				UPerfSightHelper.PostEvent(820, value.ToString());
			}
		}
		return true;
	}

	public static bool ApplyPcVsync(int value)
	{
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		gameUserSettings.SetVSyncEnabled(value == 1);
		gameUserSettings.ApplySettings(true);
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(834, value.ToString());
		}
		return true;
	}

	public static bool ApplyNvidiaSuperSamplingQuality(int value)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (!GameSettingsDeviceRender.Instance.IsDlssGpuDevice())
		{
			return false;
		}
		int kuroRenderQualityLocalIndex = GameSettingsController.Instance.KuroRenderQualityLocalIndex;
		if (NvidiaSuperSamplingQualityCache == value && KuroLocalRenderSettingIndexCache == kuroRenderQualityLocalIndex)
		{
			return false;
		}
		KuroLocalRenderSettingIndexCache = kuroRenderQualityLocalIndex;
		NvidiaSuperSamplingQualityCache = value;
		if (GameSettingsDeviceRender.Instance.IsNvidiaDlssPluginLoaded())
		{
			if (value == 99)
			{
				if (kuroRenderQualityLocalIndex >= 30 && kuroRenderQualityLocalIndex <= 39)
				{
					FIntPoint screenResolution = UGameUserSettings.GetGameUserSettings().GetScreenResolution();
					int x = screenResolution.X;
					int y = screenResolution.Y;
					if (x > 3000 || y > 3000)
					{
						UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Quality.Auto 0", (APlayerController)null);
						UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Quality -2", (APlayerController)null);
						Log.Instance.Info((ELogModule)250, (ELogAuthor)60, "KuroLocalRenderSettingIndex Change DLSS.Quality -2", default(ReadOnlySpan<(string, object)>));
					}
					else
					{
						UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Quality.Auto 0", (APlayerController)null);
						UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Quality -1", (APlayerController)null);
						Log.Instance.Info((ELogModule)250, (ELogAuthor)60, "KuroLocalRenderSettingIndex Change DLSS.Quality -1", default(ReadOnlySpan<(string, object)>));
					}
				}
				else
				{
					UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Quality.Auto 1", (APlayerController)null);
				}
			}
			else
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Quality.Auto 0", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.NGX.DLSS.Quality {value}", (APlayerController)null);
			}
			if (PerfSightController.IsEnable)
			{
				UPerfSightHelper.PostEvent(812, value.ToString());
			}
		}
		return true;
	}

	public static bool ApplyNvidiaSuperSamplingSharpness(float value)
	{
		if (!GameSettingsDeviceRender.Instance.IsDlssGpuDevice())
		{
			return false;
		}
		if (GameSettingsDeviceRender.IsDlssBlueprintModuleLoaded() && GameSettingsDeviceRender.Instance.IsNvidiaDlssPluginLoaded())
		{
			UDLSSLibrary.SetDLSSSharpness(value);
		}
		return true;
	}

	public static bool ApplyNvidiaReflex(int value)
	{
		return true;
	}

	public static bool ApplyHdrEnable(int value)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.HDR.EnableHDROutput {value}", (APlayerController)null);
		return true;
	}

	public static bool ApplyFsrEnable(int value)
	{
		if (GameSettingsDeviceRender.Instance.IsDlssGpuDevice())
		{
			return false;
		}
		if (GameSettingsDeviceRender.Instance.IsMetalFxDevice())
		{
			return false;
		}
		if (Info.Instance.IsGamepadPlatform())
		{
			return false;
		}
		if (!Info.Instance.IsPcPlatform())
		{
			if (value == 1)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.FidelityFX.FSR.RCAS.Enabled 1", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAA.ClampTolerant 0", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAA.SharpenLimitDepth 10", (APlayerController)null);
			}
			else
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.FidelityFX.FSR.RCAS.Enabled 0", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAA.ClampTolerant 2", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAA.SharpenLimitDepth -1", (APlayerController)null);
			}
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Enable 0", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAASamples 4", (APlayerController)null);
			if (value == 1)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.FidelityFX.FSR.PrimaryUpscale 1", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ScreenPercentage 77", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MipMapLODBias -0.3765", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAACurrentFrameWeight 0.09", (APlayerController)null);
			}
			else
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.FidelityFX.FSR.PrimaryUpscale 0", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ScreenPercentage 100", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MipMapLODBias 0.0", (APlayerController)null);
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAACurrentFrameWeight 0.25", (APlayerController)null);
			}
		}
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(813, value.ToString());
		}
		return true;
	}

	public static bool ApplyXessEnable(int value)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.XeSS.Enabled {value}", (APlayerController)null);
		return true;
	}

	public static bool ApplyXessQuality(int value)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.XeSS.Quality {value}", (APlayerController)null);
		return true;
	}

	public static bool ApplyXess2Enable(int value)
	{
		bool flag = value != 0;
		if (flag != XessEnabled)
		{
			XessEnabled = flag;
			GameSettingsDeviceRender.Instance.EnableXeSS(XessEnabled);
		}
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(830, value.ToString());
		}
		return true;
	}

	public static bool ApplyXess2Fg(int value)
	{
		GameSettingsDeviceRender.Instance.EnableXefg(value);
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(827, value.ToString());
		}
		return true;
	}

	public static bool ApplyXess2Quality(int value)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.XeSS.Quality {value + 2}", (APlayerController)null);
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(831, value.ToString());
		}
		return true;
	}

	public static bool ApplyFsr3Enable(int value)
	{
		if (!UKuroFFXFSR3BlueprintLibrary.IsGlobalSwitchOn())
		{
			return false;
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.FidelityFX.FSR3.Enabled {value}", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.TemporalAA.Upsampling {value}", (APlayerController)null);
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(832, value.ToString());
		}
		return true;
	}

	public static bool ApplyFsr3Fg(int value, EFFXFIApplyMode mode)
	{
		if (!UKuroFFXFSR3BlueprintLibrary.IsGlobalSwitchOn())
		{
			return false;
		}
		if (!GameSettingsDeviceRender.Instance.IsFFXFISupported())
		{
			return false;
		}
		Fsr3FgApplyMode = mode;
		Fsr3FgSwitchStates[(int)mode] = value;
		Fsr3FgEnable = value != 0;
		if (IsInTemporaryFFXFIApplyState() && !IsTemporaryFFXFIApplyMode(mode))
		{
			return true;
		}
		GameSettingsDeviceRender.Instance.ApplyUnlimitedFrameRate(Fsr3FgEnable);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.FidelityFX.FI.Enabled {value}", (APlayerController)null);
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(826, value.ToString());
		}
		return true;
	}

	public static bool IsFsr3FgEnable()
	{
		return Fsr3FgEnable;
	}

	public static EFFXFIApplyMode GetFsr3FgApplyMode()
	{
		return Fsr3FgApplyMode;
	}

	public static int GetFsr3FgSwitchState(EFFXFIApplyMode mode)
	{
		if (!Fsr3FgSwitchStates.TryGetValue((int)mode, out var value))
		{
			return 0;
		}
		return value;
	}

	public static bool IsTemporaryFFXFIApplyMode(EFFXFIApplyMode mode)
	{
		return mode != EFFXFIApplyMode.Default;
	}

	public static bool IsInTemporaryFFXFIApplyState()
	{
		return Fsr3FgInTemporaryApplyState;
	}

	public static void EnterTemporaryFFXFIApplyState()
	{
		Fsr3FgInTemporaryApplyState = true;
	}

	public static void LeaveTemporaryFFXFIApplyState()
	{
		Fsr3FgInTemporaryApplyState = false;
	}

	public static bool ApplyFsr3Quality(int value)
	{
		if (!UKuroFFXFSR3BlueprintLibrary.IsGlobalSwitchOn())
		{
			return false;
		}
		int value2 = 2 - value;
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.FidelityFX.FSR3.QualityMode {value2}", (APlayerController)null);
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(833, value.ToString());
		}
		return true;
	}

	public static bool ApplyPssrEnable(int value, EGameSettingsApplyReason reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("r.SIE.PSSR.Enable", value);
		buffer[1] = ("reason", reason);
		instance.Info((ELogModule)250, (ELogAuthor)60, "ApplyPssrEnable", (ReadOnlySpan<(string, object)>)buffer);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.SIE.PSSR.Enable {value}", (APlayerController)null);
		if (PerfSightController.IsEnable && UKuroStaticLibrary.GetConsoleModelName() == "PS5PRO")
		{
			UPerfSightHelper.PostEvent(842, (value != 0) ? "1" : "0");
		}
		return true;
	}

	public static bool ApplyMetalFxEnable(int value)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.MetalFxUpscale {value}", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.TemporalAA.SharpenLimitDepth {((value == 1) ? 20 : (-1))}", (APlayerController)null);
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(818, value.ToString());
		}
		return true;
	}

	public static bool ApplyBloomEnable(int value)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Kuro.KuroBloomEnable {value}", (APlayerController)null);
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(811, value.ToString());
		}
		return true;
	}

	public static bool ApplyIrxEnable(int value)
	{
		if (value == 1)
		{
			GameSettingsDeviceRender.Instance.TurnOnIRX();
		}
		else
		{
			GameSettingsDeviceRender.Instance.TurnOffIRX();
		}
		return true;
	}

	public static bool ApplySceneLightQuality(int value)
	{
		if (!Info.Instance.IsMobilePlatform())
		{
			int[] array = new int[6] { 4, 4, 4, 4, 5, 5 };
			int num = MathUtils.Instance.Clamp(value, 0, array.Length - 1);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Kuro.GlobalLightQuality {array[num]}", (APlayerController)null);
			return true;
		}
		if (GameSettingsDeviceRender.Instance.IsIosAndAndroidHighDevice())
		{
			int[] array2 = new int[5] { 1, 2, 3, 4, 4 };
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Kuro.GlobalLightQuality {array2[value]}", (APlayerController)null);
		}
		else
		{
			int[] array3 = new int[5] { 1, 2, 3, 3, 3 };
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Kuro.GlobalLightQuality {array3[value]}", (APlayerController)null);
		}
		return true;
	}

	public static bool ApplyVolumeFog(int value)
	{
		if (!GameSettingsDeviceRender.Instance.IsEnableVolumeFog())
		{
			return false;
		}
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			int value2 = ((value > 0) ? 1 : 0);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.volumetricfog {value2}", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Kuro.VRS.VolumeCloudQuality {value}", (APlayerController)null);
			if (PerfSightController.IsEnable)
			{
				UPerfSightHelper.PostEvent(809, value.ToString());
			}
		}
		return true;
	}

	public static bool ApplyVolumeLight(int value)
	{
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.lightShaftQuality {value}", (APlayerController)null);
		}
		if (Info.Instance.IsMobilePlatform())
		{
			bool flag = GameSettingsDeviceRender.Instance.IsIosAndAndroidHighDevice();
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.MobileLightShaft {(flag ? value : 0)}", (APlayerController)null);
		}
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(835, value.ToString());
		}
		return true;
	}

	public static bool ApplyMotionBlur(float value)
	{
		double num = CameraModel.Instance?.MainModel.MotionBlurModifier ?? 0.2;
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.MotionBlur.Amount {(double)value * num}", (APlayerController)null);
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(836, ((int)value).ToString());
		}
		return true;
	}

	public static bool ApplyMobileResolution(int value)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsMobilePlatform())
		{
			return false;
		}
		if ((int)Info.Instance.PlatformType == 2)
		{
			if (value == 0)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAA.SharpenLimitDepth 50", (APlayerController)null);
			}
			else
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAA.SharpenLimitDepth -1", (APlayerController)null);
			}
			if (GameSettingsDeviceRender.Instance.IsAndroidPlatformScreenBetter())
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAA.Sharpness 0.5", (APlayerController)null);
			}
			if (GameSettingsDeviceRender.Instance.IsAndroidPlatformScreenBad())
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.TemporalAA.Sharpness 0.1", (APlayerController)null);
			}
		}
		if (GameSettingsDeviceRender.Instance.InCacheSceneColorMode == 1)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.CacheSceneColor.Start", (APlayerController)null);
		}
		int num = GameSettingsDeviceRender.Instance.GetMobileResolutionByIndex(value);
		float consoleVariableFloatValue = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.MobileContentScaleFactor");
		float consoleVariableFloatValue2 = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.SecondaryScreenPercentage.GameViewport");
		float num2 = 1f;
		FVector2D physicalScreenResolutionV = UKuroScreenBlueprintFunctionLibrary.GetPhysicalScreenResolutionV2();
		float x = physicalScreenResolutionV.X;
		float y = physicalScreenResolutionV.Y;
		if (GameSettingsDeviceRender.Instance.IsAndroidHighResolutionDevice() && y > 0f)
		{
			if (y > x && y < 1280f * consoleVariableFloatValue)
			{
				num2 = 1280f * consoleVariableFloatValue / y;
			}
			else if (y < x && y < 720f * consoleVariableFloatValue)
			{
				num2 = 720f * consoleVariableFloatValue / y;
			}
			float num3 = Math.Min(consoleVariableFloatValue2 * num2, 100f);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.SecondaryScreenPercentage.GameViewport {num3}", (APlayerController)null);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("deviceScaleCorrect", num2);
			buffer[1] = ("secondaryScreenPercentage", consoleVariableFloatValue2);
			buffer[2] = ("newSecondaryScreenPercentage", num3);
			instance.Info((ELogModule)23, (ELogAuthor)41, "分辨率校正", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (GameSettingsDeviceRender.Instance.GetDefaultScreenResolution().Y < 750 && consoleVariableFloatValue2 < 70f)
		{
			num = (int)Math.Min((float)num * 1.5f, 100f);
		}
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(803, value.ToString());
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.ScreenPercentage {num}", (APlayerController)null);
		return true;
	}

	public static bool ApplySuperResolution(int value)
	{
		return false;
	}

	public static bool ApplyHarmonySuperResolution(int value)
	{
		if (value > 0)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.HmsXegSpatialUpscale.Enabled 1", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.HmsXegSpatialUpscale.Method 1", (APlayerController)null);
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.HmsXegSpatialUpscale.Enabled 0", (APlayerController)null);
		}
		Log.Instance.Info((ELogModule)250, (ELogAuthor)93, "鸿蒙智能超级分辨率", new ReadOnlySpan<(string, object)>(("value", (object)value)));
		return true;
	}

	public static bool ApplyHarmonyRayTracingBoost(int value)
	{
		if (value <= 0)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ohosrt.enabled 0", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Mobile.RTReflection 0", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Mobile.CharacterPlanarReflection 0", (APlayerController)null);
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.ohosrt.enabled 1", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Mobile.RTReflection 1", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Mobile.CharacterPlanarReflection 1", (APlayerController)null);
			float value2 = ((value >= 2) ? 1f : 0.75f);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Mobile.GenRayBufferPass.ResolutionScale {value2}", (APlayerController)null);
		}
		Log.Instance.Info((ELogModule)250, (ELogAuthor)93, "鸿蒙光线追踪", new ReadOnlySpan<(string, object)>(("value", (object)value)));
		return true;
	}

	public static void ApplyHorizontalViewSensitivity(float value)
	{
		CameraModel.Instance.MainModel.SetCameraBaseYawSensitivity(value);
	}

	public static void ApplyVerticalViewSensitivity(float value)
	{
		CameraModel.Instance.MainModel.SetCameraBasePitchSensitivity(value);
	}

	public static void ApplyAimHorizontalViewSensitivity(float value)
	{
		CameraModel.Instance.MainModel.SetCameraAimingYawSensitivity(value);
	}

	public static void ApplyAimVerticalViewSensitivity(float value)
	{
		CameraModel.Instance.MainModel.SetCameraAimingPitchSensitivity(value);
	}

	public static void ApplyCameraShakeStrength(float value)
	{
		float num = 0f;
		if (Info.Instance.IsMobilePlatform())
		{
			num = value;
		}
		else
		{
			switch ((int)value)
			{
			case 0:
				num = MenuModel.Instance.LowShake;
				break;
			case 1:
				num = MenuModel.Instance.MiddleShake;
				break;
			case 2:
				num = MenuModel.Instance.HighShake;
				break;
			}
		}
		CameraModel.Instance.MainModel.SetCameraShakeModify(num);
	}

	public static bool ApplyTextLanguage(int value)
	{
		string languageCodeById = GameSettingsManager.Instance.GetLanguageCodeById(value);
		if (string.IsNullOrEmpty(languageCodeById))
		{
			return false;
		}
		string packageLanguage = LanguageSystem.Instance.PackageLanguage;
		LanguageSystem.Instance.PackageLanguage = languageCodeById;
		KuroSdkController.Instance.PostKuroSdkEvent(EKuroSdkEventKey.KuroNotiLanguage);
		EventSystem.Instance.Emit(EEventName.TextLanguageChange, packageLanguage, languageCodeById);
		return true;
	}

	public static bool ApplyTextLanguageOnGameStart(int value)
	{
		string languageCodeById = GameSettingsManager.Instance.GetLanguageCodeById(value);
		if (languageCodeById == null)
		{
			return false;
		}
		LanguageSystem.Instance.PackageLanguage = languageCodeById;
		return true;
	}

	public static bool ApplyLanguageAudio(int value)
	{
		string audioCodeById = GameSettingsManager.Instance.GetAudioCodeById(value);
		if (string.IsNullOrEmpty(audioCodeById))
		{
			return false;
		}
		LanguageSystem.Instance.SetPackageAudio(audioCodeById, (UObject)(object)GlobalData.World);
		if (LocalStorage.HasPlayerId() && RoleLangCustomModel.Instance != null)
		{
			if (!RoleLangCustomModel.Instance.CanSetCustom)
			{
				RoleLangCustomModel.Instance.CanSetCustom = true;
				RoleLangCustomModel.Instance.CheckAndApplyPlayerVoiceAll();
			}
			else
			{
				RoleLangCustomModel.Instance.ApplyPlayerVoiceAll();
			}
		}
		return true;
	}

	public static void ApplyMobileHorizontalViewSensitivity(float value)
	{
		CameraModel.Instance.MainModel.SetCameraBaseYawSensitivity(value);
	}

	public static void ApplyMobileVerticalViewSensitivity(float value)
	{
		CameraModel.Instance.MainModel.SetCameraBasePitchSensitivity(value);
	}

	public static void ApplyMobileAimHorizontalViewSensitivity(float value)
	{
		CameraModel.Instance.MainModel.SetCameraAimingYawSensitivity(value);
	}

	public static void ApplyMobileAimVerticalViewSensitivity(float value)
	{
		CameraModel.Instance.MainModel.SetCameraAimingPitchSensitivity(value);
	}

	public static void ApplyCommonSpringArmLength(float value)
	{
		CameraModel.Instance.MainModel.CameraSettingNormalAdditionArmLength = value;
	}

	public static void ApplyFightSpringArmLength(float value)
	{
		CameraModel.Instance.MainModel.CameraSettingFightAdditionArmLength = value;
	}

	public static void ApplyResetFocusEnable(int value)
	{
		CameraModel.Instance.MainModel.IsEnableResetFocus = value == 1;
	}

	public static void ApplyIsSidestepCameraEnable(int value)
	{
		CameraModel.Instance.MainModel.IsEnableSidestepCamera = value == 1;
	}

	public static void ApplyIsSoftLockCameraEnable(int value)
	{
		CameraModel.Instance.MainModel.SetSettingSoftLockState(value == 1);
	}

	public static bool ApplyJoystickShakeStrength(int value)
	{
		ApplyJoystickShakeInternal((EGlobalKuroForceFeedbackType)(byte)GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.JoystickShakeType), value);
		return true;
	}

	public static bool ApplyJoystickShakeType(int value)
	{
		int currentValueSafely = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.JoystickShakeStrength);
		ApplyJoystickShakeInternal((EGlobalKuroForceFeedbackType)(byte)value, currentValueSafely);
		return true;
	}

	private static void ApplyJoystickShakeInternal(EGlobalKuroForceFeedbackType joystickShakeType, int joystickShakeStrength)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		ABasePlayerController.SetKuroForceFeedbackConfig(joystickShakeType, joystickShakeStrength);
		UKuroAudioStatics.SetDualSenseAudioHapticSettingActive((int)joystickShakeType == 0);
	}

	public static bool ApplyGamepadSpeakerSwitch(int value)
	{
		UDualSenseInputBPLibrary.SetSpeakerMuted(value == 0);
		return true;
	}

	public static bool ApplyGamepadSpeakerVolume(int value)
	{
		UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Float("ds.SpeakerUserVolume", (float)value / 100f);
		return true;
	}

	public static void ApplyWalkOrRunRate(float value)
	{
		RoleGaitStatic.SetWalkOrRunRateForRocker(value);
	}

	public static void ApplyJoystickMode(int value)
	{
		BattleUiModel.Instance.SetIsDynamicJoystick(value == 1);
	}

	public static void ApplyAutoSwitchSkillButtonMode(int value)
	{
		BattleUiModel.Instance.SetIsAutoSwitchSkillButtonMode(value == 0);
	}

	public static void ApplyAimAssistEnable(int value)
	{
		CameraModel.Instance?.MainModel.SetAimAssistEnable(value == 1);
	}

	public static void ApplyKeyboardLockEnemyMode(int value)
	{
		FormationDataController.Instance.SetKeyboardLockEnemyMode((ELockEnemyMode)value);
	}

	public static void ApplyHorizontalViewRevert(int value)
	{
		IReadOnlyList<AxisRevert> axisRevertConfigListByRevertType = MenuBaseConfig.Instance.GetAxisRevertConfigListByRevertType(0);
		if (axisRevertConfigListByRevertType != null)
		{
			ApplyAxisRevert(value == 1, axisRevertConfigListByRevertType);
		}
	}

	public static void ApplyVerticalViewRevert(int value)
	{
		IReadOnlyList<AxisRevert> axisRevertConfigListByRevertType = MenuBaseConfig.Instance.GetAxisRevertConfigListByRevertType(1);
		if (axisRevertConfigListByRevertType != null)
		{
			ApplyAxisRevert(value == 1, axisRevertConfigListByRevertType);
		}
	}

	public static void RefreshViewRevertState(EInputControllerMainType mainType)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		int value = 0;
		int value2 = 0;
		if ((int)mainType == 2)
		{
			value = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.HorizontalViewRevert);
			value2 = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.VerticalViewRevert);
		}
		ApplyHorizontalViewRevert(value);
		ApplyVerticalViewRevert(value2);
	}

	private static void ApplyAxisRevert(bool bRevert, IReadOnlyList<AxisRevert> axisRevertConfigList)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		foreach (AxisRevert axisRevertConfig in axisRevertConfigList)
		{
			AxisRevert current = axisRevertConfig;
			string axisName = current.AxisName;
			InputAxisBinding axisBinding = InputSettingsManager.Instance.GetAxisBinding(axisName);
			if (axisBinding == null)
			{
				continue;
			}
			IEnumerable<DicStringInt> enumerable = current.RevertInfoIter();
			Dictionary<EInputBindingType, Dictionary<string, InputAxisKey>> allInputAxisKeyMap = axisBinding.GetAllInputAxisKeyMap();
			if (allInputAxisKeyMap == null)
			{
				continue;
			}
			foreach (KeyValuePair<EInputBindingType, Dictionary<string, InputAxisKey>> item in allInputAxisKeyMap)
			{
				EInputBindingType key = item.Key;
				Dictionary<string, InputAxisKey> value = item.Value;
				Dictionary<string, float> dictionary = new Dictionary<string, float>();
				foreach (DicStringInt item2 in enumerable)
				{
					DicStringInt current3 = item2;
					string key2 = current3.Key;
					int value2 = current3.Value;
					if (value.TryGetValue(key2, out var value3))
					{
						float value4 = 0f;
						float scale = value3.Scale;
						if (value2 == 0)
						{
							if (bRevert)
							{
								value4 = ((scale > 0f) ? (0f - scale) : scale);
							}
							else
							{
								value4 = ((scale > 0f) ? scale : (0f - scale));
							}
						}
						if (value2 == 1)
						{
							if (bRevert)
							{
								value4 = ((scale > 0f) ? scale : (0f - scale));
							}
							else
							{
								value4 = ((scale > 0f) ? (0f - scale) : scale);
							}
						}
						dictionary[key2] = value4;
					}
				}
				if (dictionary.Count > 0)
				{
					axisBinding.SetKeys(dictionary, key);
				}
			}
		}
	}

	public static void ApplyGamepadLockEnemyMode(int value)
	{
		FormationDataController.Instance.SetGamepadLockEnemyMode((ELockEnemyMode)value);
	}

	public static void ApplyEnemyHitDisplayMode(int value)
	{
		BulletModel.Instance.OpenHitMaterial = value == 1;
	}

	public static void ApplyPushEnableState(int value, EGameSettingsApplyReason? reason = null)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (value == 0)
		{
			KuroPushController.Instance.TurnOffPush();
			return;
		}
		bool checkPermissionState = reason == EGameSettingsApplyReason.WhenUi;
		KuroPushController.Instance.TurnOnPush(checkPermissionState);
	}

	public static void ApplyAutoAdjustImageQuality(int value)
	{
		GameSettingsDeviceRender.Instance.SetIsAutoAdjustImageQuality(value == 1);
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(824, value.ToString());
		}
	}

	public static void ApplyShowDamage(int value)
	{
		DamageUiManager.Instance.SetDamageViewVisible(value == 1);
	}

	public static void ApplyDynamicBones(int value)
	{
		CreatureController.Instance.SetKawaiiEnable(value);
	}

	public static void ApplyDolbyAtmos(int value)
	{
		AudioSystem.Instance.SetRtpcValue("dolby_atmos", (float)value, (Nullable)null);
	}

	public static bool ApplyUiPureMode(int value)
	{
		if (value == 1)
		{
			BattleUiControl.Instance.TryOpenPureMode();
			return false;
		}
		return BattleUiControl.Instance.TryClosePureMode();
	}

	public static bool ApplyRayTracing(int value)
	{
		if (value > 0)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"sg.RayTracingQuality {value}", (APlayerController)null);
		}
		string text = UBlueprintPathsLibrary.ProjectSavedDir() + "SaveGames/RTX.json";
		if (UKuroStaticLibrary.FileExists(text))
		{
			UKuroStaticLibrary.DeleteFile(text, false, false, false);
		}
		UKuroRenderingRuntimeBPPluginBPLibrary.SetRayTracingEnable(value > 0);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.ToonReflection {((value > 0) ? 1 : 0)}", (APlayerController)null);
		bool flag = !GameSettingsDeviceRender.Instance.IsNvidiaGPU() || GameSettingsDeviceRender.Instance.IsDlss3GpuDevice();
		bool flag2 = (value > 0) & flag;
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.MegaLights.Allowed {(flag2 ? 1 : 0)}", (APlayerController)null);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("rayTracing", value);
		buffer[1] = ("allowMegaLights", flag2);
		instance.Info((ELogModule)250, (ELogAuthor)74, "MegaLights 开关", (ReadOnlySpan<(string, object)>)buffer);
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(821, value.ToString());
		}
		return true;
	}

	public static bool ApplyRayTracedReflection(int value)
	{
		if (value > 0)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Lumen.Reflections.Allow 1", (APlayerController)null);
			Log.Instance.Info((ELogModule)250, (ELogAuthor)74, "光追反射开启", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Lumen.Reflections.Allow 0", (APlayerController)null);
			Log.Instance.Info((ELogModule)250, (ELogAuthor)74, "光追反射关闭", default(ReadOnlySpan<(string, object)>));
		}
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(822, value.ToString());
		}
		EventSystem.Instance.Emit(EEventName.UpdateRayTraceReflection, value > 0);
		return true;
	}

	public static bool ApplyRayTracedGI(int value)
	{
		if (value > 0)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Lumen.DiffuseIndirect.Allow 1", (APlayerController)null);
			Log.Instance.Info((ELogModule)250, (ELogAuthor)74, "光追全局光照开启", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Lumen.DiffuseIndirect.Allow 0", (APlayerController)null);
			Log.Instance.Info((ELogModule)250, (ELogAuthor)74, "光追全局光照关闭", default(ReadOnlySpan<(string, object)>));
		}
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(823, value.ToString());
		}
		return true;
	}

	public static bool ApplyRayTracedShadow(int value)
	{
		if (value > 0)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.RayTracing.Shadows 1", (APlayerController)null);
			Log.Instance.Info((ELogModule)250, (ELogAuthor)74, "光追阴影开启", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.RayTracing.Shadows 0", (APlayerController)null);
			Log.Instance.Info((ELogModule)250, (ELogAuthor)74, "光追阴影关闭", default(ReadOnlySpan<(string, object)>));
		}
		return true;
	}

	public static bool ApplySaturationClient(int value)
	{
		float value2 = 1f;
		if (value <= 50)
		{
			value2 = MathUtils.Instance.Lerp(0f, 1f, (float)(value * 2) / 100f);
		}
		if (value > 50)
		{
			value2 = MathUtils.Instance.Lerp(1f, 2f, (float)((value - 50) * 2) / 100f);
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Client.Saturation {value2}", (APlayerController)null);
		return true;
	}

	public static bool ApplyContrastClient(int value)
	{
		float value2 = 1f;
		if (value <= 50)
		{
			value2 = MathUtils.Instance.Lerp(0.5f, 1f, (float)(value * 2) / 100f);
		}
		if (value > 50)
		{
			value2 = MathUtils.Instance.Lerp(1f, 2f, (float)((value - 50) * 2) / 100f);
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Client.Contrast {value2}", (APlayerController)null);
		return true;
	}

	public static void ApplySkinDamageMode(int value)
	{
		CharacterSkinDamageComponent.EnableSkinDamage = value == 1;
		EventSystem.Instance.Emit(EEventName.OnResetSkinDamageMode);
	}

	public static void ApplyAFMEOption(int value)
	{
		GameSettingsDeviceRender.Instance.EnableAFME(value);
		if (PerfSightController.IsEnable)
		{
			if (UKismetSystemLibrary.GetConsoleVariableIntValue("r.KuroFI.Enable") == 1)
			{
				UPerfSightHelper.PostEvent(829, (value != 0) ? "1" : "0");
			}
			else
			{
				UPerfSightHelper.PostEvent(828, (value != 0) ? "1" : "0");
			}
		}
	}

	public static bool ApplyAutoRun(int value)
	{
		if (BattleUiModel.Instance == null)
		{
			return false;
		}
		if (BattleUiModel.Instance.FormationData == null)
		{
			return false;
		}
		BattleUiModel.Instance.FormationData.AutoMovingSettingEnable = value > 0;
		return true;
	}

	public static bool ApplyAutoSprint(int value)
	{
		if (BattleUiModel.Instance == null)
		{
			return false;
		}
		if (BattleUiModel.Instance.FormationData == null)
		{
			return false;
		}
		BattleUiModel.Instance.FormationData.AutoSprintSettingEnable = value > 0;
		return true;
	}

	public static bool ApplyVulkan(int value)
	{
		UKuroRenderingRuntimeBPPluginBPLibrary.SetVulkanPromotion(value > 0);
		return true;
	}

	public static bool ApplyWaterInteract(int value)
	{
		if (value == 0)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MarchingCubes.EnablePrePass 0", (APlayerController)null);
		}
		else
		{
			HashSet<string> hashSet = new HashSet<string> { "Windows_AMD_Graphics", "Windows_IntelARCB570", "Windows_IntelARCA770", "Windows_IntelARCMiddle", "Windows_Intel" };
			string deviceProfileProfileName = UKuroRenderingRuntimeBPPluginBPLibrary.GetDeviceProfileProfileName();
			if (!hashSet.Contains(deviceProfileProfileName))
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.MarchingCubes.EnablePrePass 1", (APlayerController)null);
			}
		}
		SceneBattleInteractModel.Instance.Open = value > 0;
		EventSystem.Instance.Emit(EEventName.SetEnvironmentInteraction, value);
		return true;
	}

	public static bool ApplyVegetationDither(int value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		FName val = new FName("FoliageDitherState");
		UKismetMaterialLibrary.SetScalarParameterValue((UObject)(object)GlobalData.World, RenderDataManager.Instance.GetGlobalShaderParameters(), val, (value > 0) ? 1f : 0f);
		return true;
	}

	public static bool ApplyVegetationDensity(int value)
	{
		switch (value)
		{
		case 0:
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "foliage.DensityScale 0.6", (APlayerController)null);
			break;
		case 1:
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "foliage.DensityScale 0.7", (APlayerController)null);
			break;
		case 2:
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "foliage.DensityScale 0.8", (APlayerController)null);
			break;
		case 3:
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "foliage.DensityScale 1", (APlayerController)null);
			break;
		}
		return true;
	}

	public static bool ApplyImageDisplayMode(int value)
	{
		switch (value)
		{
		case 0:
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.KuroEnableScreenFilter 0", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Tonemapper.BrightnessAndTextureDisable 1", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.BlueLightFilter.Disable 1", (APlayerController)null);
			break;
		case 1:
			if (FilterSettingController.Instance.IsFilterSettingChange())
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.KuroEnableScreenFilter 1", (APlayerController)null);
			}
			else
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.KuroEnableScreenFilter 0", (APlayerController)null);
			}
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Tonemapper.BrightnessAndTextureDisable 1", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.BlueLightFilter.Disable 1", (APlayerController)null);
			break;
		case 2:
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.KuroEnableScreenFilter 0", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Tonemapper.BrightnessAndTextureDisable 0", (APlayerController)null);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.BlueLightFilter.Disable 0", (APlayerController)null);
			break;
		}
		return true;
	}

	public static bool ApplyEyeProtectionMode(int value)
	{
		UKuroGISystem.ApplyEyeProtectionEnvironment(GlobalData.World, (float)value);
		if (value == 2)
		{
			float currentValueSafelyFloat = GameSettingsManager.Instance.GetCurrentValueSafelyFloat(EFunction.EyeProtectionTemp);
			float currentValueSafelyFloat2 = GameSettingsManager.Instance.GetCurrentValueSafelyFloat(EFunction.EyeProtectionStrength);
			float currentValueSafelyFloat3 = GameSettingsManager.Instance.GetCurrentValueSafelyFloat(EFunction.EyeProtectionBrightness);
			float currentValueSafelyFloat4 = GameSettingsManager.Instance.GetCurrentValueSafelyFloat(EFunction.EyeProtectionTexture);
			ApplyEyeProtectionTemp(currentValueSafelyFloat, value);
			ApplyEyeProtectionStrength(currentValueSafelyFloat2, value);
			ApplyEyeProtectionBrightness(currentValueSafelyFloat3, value);
			ApplyEyeProtectionTexture(currentValueSafelyFloat4, value);
		}
		return true;
	}

	public static bool ApplyEyeProtectionTemp(float value, int mode)
	{
		UKuroGISystem.ApplyEyeProtectionTemperature(GlobalData.World, value, (float)mode);
		return true;
	}

	public static bool ApplyEyeProtectionStrength(float value, int mode)
	{
		UKuroGISystem.ApplyEyeProtectionStrength(GlobalData.World, value, (float)mode);
		return true;
	}

	public static bool ApplyEyeProtectionBrightness(float value, int mode)
	{
		UKuroGISystem.ApplyEyeProtectionBrightness(GlobalData.World, value, (float)mode);
		return true;
	}

	public static bool ApplyEyeProtectionTexture(float value, int mode)
	{
		UKuroGISystem.ApplyEyeProtectionTexture(GlobalData.World, value, (float)mode);
		return true;
	}

	public static bool ApplyAutoExposure(int value)
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Kuro.AutoExposurePlayerCustom {value}", (APlayerController)null);
		return true;
	}

	public static void ApplyAdjustiveGamePadTrigger(int value)
	{
		UTriggerEffectBPLibrary.SetTriggerEffectState((APlayerController)(object)Global.CharacterController, value == 1);
	}

	public static float MapGamepadDeadZoneUiToEngine(int uiValue)
	{
		if (Info.Instance.IsIosPlatform())
		{
			return (float)(uiValue - 10) * 0.01f;
		}
		return (float)uiValue / 100f * 0.9f;
	}

	public static void ApplyGamepadLeftStickDeadZone(int uiValue)
	{
		ApplyGamepadDeadZoneToKeys(uiValue, new EKey[2]
		{
			EKey.Gamepad_LeftX,
			EKey.Gamepad_LeftY
		});
	}

	public static void ApplyGamepadRightStickDeadZone(int uiValue)
	{
		ApplyGamepadDeadZoneToKeys(uiValue, new EKey[2]
		{
			EKey.Gamepad_RightX,
			EKey.Gamepad_RightY
		});
	}

	public static void ApplyGamepadLeftTriggerDeadZone(int uiValue)
	{
		ApplyGamepadDeadZoneToKeys(uiValue, new EKey[1] { EKey.Gamepad_LeftTriggerAxis });
	}

	public static void ApplyGamepadRightTriggerDeadZone(int uiValue)
	{
		ApplyGamepadDeadZoneToKeys(uiValue, new EKey[1] { EKey.Gamepad_RightTriggerAxis });
	}

	private static void ApplyGamepadDeadZoneToKeys(int uiValue, EKey[] keys)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		float num = MapGamepadDeadZoneUiToEngine(uiValue);
		int num2 = 0;
		foreach (EKey eKey in keys)
		{
			UKuroStaticLibrary.SetInputKeyDeadZone((UObject)(object)Global.CharacterController, num2, new FKey
			{
				KeyName = new FName((string)eKey)
			}, num);
		}
	}

	public static void ApplyMotorAutoLongPressSpeedUp(int value)
	{
		BattleUiModel.Instance.MotorcycleData.AutoNitrogenSettingEnable = value == 1;
	}

	public static void ApplyMotorAutoAcceleratorSettingEnable(int value)
	{
		BattleUiModel.Instance.MotorcycleData.AutoAcceleratorSettingEnable = value == 1;
	}

	public static void ApplyMotorDriftAcceleratorSettingEnable(int value)
	{
		BattleUiModel.Instance.MotorcycleData.DriftAcceleratorSettingEnable = value == 1;
	}

	public static void ApplyMotorHudVisible(int value)
	{
		BattleUiModel.Instance.MotorcycleData.SetHudVisible(value == 0, "设置系统设置");
	}

	public static void ApplyMotorIsDynamicJoystick(int value)
	{
		BattleUiModel.Instance.MotorcycleData.SetIsDynamicJoystick(value == 1);
	}

	public static void ApplyUiBrightness(float value)
	{
		int? dataCacheOrCurValue = MenuModel.Instance.GetDataCacheOrCurValue(EFunction.PeakBrightness);
		UKuroGISystem.ApplyHDRMetaData(GlobalData.World, value, (float)dataCacheOrCurValue.GetValueOrDefault());
	}

	public static void ApplyPeakBrightness(float value)
	{
		int? dataCacheOrCurValue = MenuModel.Instance.GetDataCacheOrCurValue(EFunction.UiBrightness);
		UKuroGISystem.ApplyHDRMetaData(GlobalData.World, (float)dataCacheOrCurValue.GetValueOrDefault(), value);
	}

	public static void ApplyAnisoLevel(int value)
	{
		switch (value)
		{
		case 0:
			UKuroRenderingRuntimeBPPluginBPLibrary.SetAnisoLevel(1);
			break;
		case 1:
			UKuroRenderingRuntimeBPPluginBPLibrary.SetAnisoLevel(2);
			break;
		case 2:
			UKuroRenderingRuntimeBPPluginBPLibrary.SetAnisoLevel(4);
			break;
		case 3:
			UKuroRenderingRuntimeBPPluginBPLibrary.SetAnisoLevel(8);
			break;
		case 4:
			UKuroRenderingRuntimeBPPluginBPLibrary.SetAnisoLevel(16);
			break;
		}
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(837, value.ToString());
		}
	}

	private static float GetRenderDistancePlatformScale()
	{
		if (!Info.Instance.IsMacPlatform())
		{
			return 1f;
		}
		return 0.85f;
	}

	private static RenderDistanceValues CreateBaseRenderDistanceValues(DeviceRenderFeature feature, float platformScale)
	{
		return new RenderDistanceValues((float)feature.GrassCullDistance * platformScale, (float)feature.Grass30CullDistance * platformScale, (float)feature.FarCullDistanceMin * platformScale, (float)feature.FarCullDistanceMax * platformScale, (float)feature.LoadingRangeScale / 100f * platformScale, (float)feature.PlannedLoadingRangeScale / 100f * platformScale);
	}

	private static RenderDistanceConfig? GetRenderDistanceConfig()
	{
		IReadOnlyList<DeviceRenderFeature> renderDistanceFeatures = GameSettingsDeviceRender.Instance.GetRenderDistanceFeatures();
		if (renderDistanceFeatures == null)
		{
			return null;
		}
		if (DistanceConfig == null || DistanceConfig.SourceFeatures != renderDistanceFeatures)
		{
			RenderDistanceConfig renderDistanceConfig = new RenderDistanceConfig();
			renderDistanceConfig.Load(renderDistanceFeatures);
			DistanceConfig = renderDistanceConfig;
		}
		return DistanceConfig;
	}

	private static void RestoreGrassLodDistanceBase()
	{
		if (GrassLODDistanceScaleCache.HasValue)
		{
			float value = GrassLODDistanceScaleCache.Value;
			UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Float("foliage.LODDistanceScale", value);
			GrassLODDistanceScaleCache = null;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("LodTarget", value);
			buffer[1] = ("LodActual", UKismetSystemLibrary.GetConsoleVariableFloatValue("foliage.LODDistanceScale"));
			instance.Info((ELogModule)250, (ELogAuthor)126, "RenderDistance.GrassLOD.Restore", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private static void ApplyGrassLODDistance(int stepIndex)
	{
		int num = Math.Max(stepIndex - GameSettingsDeviceRender.GetRenderDistanceBaseMaxStepIndex(), 0);
		if (num == 0)
		{
			RestoreGrassLodDistanceBase();
			return;
		}
		if (!GrassLODDistanceScaleCache.HasValue)
		{
			GrassLODDistanceScaleCache = UKismetSystemLibrary.GetConsoleVariableFloatValue("foliage.LODDistanceScale");
		}
		float num2 = (Info.Instance.IsPcOrGamepadPlatform() ? 0.3f : 0.15f);
		float num3 = GrassLODDistanceScaleCache.Value + num2 * (float)num;
		UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Float("foliage.LODDistanceScale", num3);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("StepIndex", stepIndex);
		buffer[1] = ("ExtensionLevel", num);
		buffer[2] = ("LODDistanceScaleBase", GrassLODDistanceScaleCache.Value);
		buffer[3] = ("LODDistanceScaleTarget", num3);
		buffer[4] = ("LODDistanceScaleActual", UKismetSystemLibrary.GetConsoleVariableFloatValue("foliage.LODDistanceScale"));
		instance.Info((ELogModule)250, (ELogAuthor)126, "RenderDistance.GrassLOD", (ReadOnlySpan<(string, object)>)buffer);
	}

	private static RenderDistanceValues CalculateRenderDistanceValues(RenderDistanceConfig config, float value)
	{
		int renderDistanceStepIndex = GameSettingsDeviceRender.GetRenderDistanceStepIndex(value);
		int renderDistanceBaseMaxStepIndex = GameSettingsDeviceRender.GetRenderDistanceBaseMaxStepIndex();
		RenderDistanceValues baseValues = config.GetBaseValues(renderDistanceStepIndex);
		if (renderDistanceStepIndex <= renderDistanceBaseMaxStepIndex)
		{
			return baseValues;
		}
		int renderDistanceMaxStepIndex = GameSettingsDeviceRender.GetRenderDistanceMaxStepIndex();
		float num = (float)(renderDistanceStepIndex - renderDistanceBaseMaxStepIndex) / (float)(renderDistanceMaxStepIndex - renderDistanceBaseMaxStepIndex);
		RenderDistanceValues maximumValues = config.MaximumValues;
		return new RenderDistanceValues(baseValues.GrassCullDistanceMax + (maximumValues.GrassCullDistanceMax - baseValues.GrassCullDistanceMax) * num, baseValues.Grass3_0CullDistanceMax + (maximumValues.Grass3_0CullDistanceMax - baseValues.Grass3_0CullDistanceMax) * num, baseValues.FarCullDistanceMin + (maximumValues.FarCullDistanceMin - baseValues.FarCullDistanceMin) * num, baseValues.FarCullDistanceMax + (maximumValues.FarCullDistanceMax - baseValues.FarCullDistanceMax) * num, baseValues.LoadingRange + (maximumValues.LoadingRange - baseValues.LoadingRange) * num, baseValues.PlannedLoadingRange + (maximumValues.PlannedLoadingRange - baseValues.PlannedLoadingRange) * num);
	}

	private static void ApplyFoliageDistanceValues(RenderDistanceValues values)
	{
		bool flag = Info.Instance.IsMobilePlatform();
		string text = (flag ? "r.Kuro.Foliage.MobileGrassCullDistanceMax" : "r.Kuro.Foliage.GrassCullDistanceMax");
		string text2 = (flag ? "r.Kuro.Foliage.MobileGrass3_0CullDistanceMax" : "r.Kuro.Foliage.Grass3_0CullDistanceMax");
		string text3 = (flag ? "r.Kuro.Foliage.MobileFarCullDistanceMin" : "r.Kuro.Foliage.FarCullDistanceMin");
		string text4 = (flag ? "r.Kuro.Foliage.MobileFarCullDistanceMax" : "r.Kuro.Foliage.FarCullDistanceMax");
		UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Float(text, values.GrassCullDistanceMax);
		UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Float(text2, values.Grass3_0CullDistanceMax);
		UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Float(text3, values.FarCullDistanceMin);
		UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Float(text4, values.FarCullDistanceMax);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray9<(string, object)> buffer = default;
		buffer[0] = ("IsMobile", flag);
		buffer[1] = ("GrassCullTarget", values.GrassCullDistanceMax);
		buffer[2] = ("GrassCullActual", UKismetSystemLibrary.GetConsoleVariableFloatValue(text));
		buffer[3] = ("Grass3_0CullTarget", values.Grass3_0CullDistanceMax);
		buffer[4] = ("Grass3_0CullActual", UKismetSystemLibrary.GetConsoleVariableFloatValue(text2));
		buffer[5] = ("FarCullMinTarget", values.FarCullDistanceMin);
		buffer[6] = ("FarCullMinActual", UKismetSystemLibrary.GetConsoleVariableFloatValue(text3));
		buffer[7] = ("FarCullMaxTarget", values.FarCullDistanceMax);
		buffer[8] = ("FarCullMaxActual", UKismetSystemLibrary.GetConsoleVariableFloatValue(text4));
		instance.Info((ELogModule)250, (ELogAuthor)126, "RenderDistance.Foliage", (ReadOnlySpan<(string, object)>)buffer);
	}

	private static void ApplyWpDistanceValues(RenderDistanceValues values)
	{
		UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Float("wp.Runtime.LoadingRangeScale", values.LoadingRange);
		UKuroStaticLibrary.SetConsoleVariableWithCurrentPriority_Float("wp.Runtime.PlannedLoadingRangeScale", values.PlannedLoadingRange);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("LoadingRangeScaleTarget", values.LoadingRange);
		buffer[1] = ("LoadingRangeScaleActual", UKismetSystemLibrary.GetConsoleVariableFloatValue("wp.Runtime.LoadingRangeScale"));
		buffer[2] = ("PlannedLoadingRangeScaleTarget", values.PlannedLoadingRange);
		buffer[3] = ("PlannedLoadingRangeScaleActual", UKismetSystemLibrary.GetConsoleVariableFloatValue("wp.Runtime.PlannedLoadingRangeScale"));
		instance.Info((ELogModule)250, (ELogAuthor)126, "RenderDistance.WP", (ReadOnlySpan<(string, object)>)buffer);
	}

	private static bool ApplyPresetRenderDistance(int quality)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		Nullable deviceRenderFeature = GameSettingsDeviceRender.Instance.GetDeviceRenderFeature((EGameQualitySettingLevel)quality);
		if (!deviceRenderFeature.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("DeviceType", GameSettingsDeviceRender.Instance.DeviceType.ToString());
			buffer[1] = ("Quality", quality);
			instance.Error((ELogModule)250, (ELogAuthor)126, "RenderDistance.PresetMissing", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		RenderDistanceValues values = CreateBaseRenderDistanceValues(deviceRenderFeature.Value, GetRenderDistancePlatformScale());
		ApplyFoliageDistanceValues(values);
		ApplyWpDistanceValues(values);
		HasAppliedRenderDistance = true;
		return true;
	}

	public static bool ApplyLoadingRangeScale(float value)
	{
		if (!GameSettingsManager.Instance.IsValid(EFunction.LOADINGRANGESCALELEVEL, allowRebuild: false))
		{
			return false;
		}
		RenderDistanceConfig renderDistanceConfig = GetRenderDistanceConfig();
		if (renderDistanceConfig == null)
		{
			return false;
		}
		float value2 = GameSettingsDeviceRender.NormalizeRenderDistanceValue(value);
		int renderDistanceStepIndex = GameSettingsDeviceRender.GetRenderDistanceStepIndex(value2);
		RenderDistanceValues values = CalculateRenderDistanceValues(renderDistanceConfig, value2);
		ApplyFoliageDistanceValues(values);
		ApplyWpDistanceValues(values);
		ApplyGrassLODDistance(renderDistanceStepIndex);
		HasAppliedRenderDistance = true;
		return true;
	}

	public static void RefreshDistanceSettingsAfterQuality(int quality)
	{
		AppliedDistanceQuality = quality;
		if (!GameSettingsManager.Instance.IsValid(EFunction.LOADINGRANGESCALELEVEL, allowRebuild: false))
		{
			ApplyPresetRenderDistance(quality);
			return;
		}
		float? renderDistanceRecommendation = GameSettingsDeviceRender.Instance.GetRenderDistanceRecommendation(quality);
		if (renderDistanceRecommendation.HasValue)
		{
			ApplyLoadingRangeScale(GameSettingsManager.Instance.GetCurrentValueSafelyFloat(EFunction.LOADINGRANGESCALELEVEL, renderDistanceRecommendation.Value, allowRebuild: false));
		}
	}

	public static void RestoreDistanceQualityDefaults()
	{
		RestoreGrassLodDistanceBase();
		if (HasAppliedRenderDistance)
		{
			ApplyPresetRenderDistance(AppliedDistanceQuality ?? ((int)GameSettingsDeviceRender.Instance.GameQualitySettingLevel));
			HasAppliedRenderDistance = false;
		}
	}
}
