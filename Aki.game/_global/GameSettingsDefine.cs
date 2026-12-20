using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.GameSettings;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Ui.HotFix;

public class GameSettingsDefine : IStaticVariableResetter
{
	public const int HEAVY_SCENEVULUME_INDEX_START = 30;

	public const int HEAVY_SCENEVULUME_INDEX_END = 39;

	public const int NPC_DENSITY_THRESHOLD = 1;

	public const int NPC_DENSITY_PC_THRESHOLD = 1;

	public const int WINDOWS_RESOLUTION_INDEX = 2;

	public const int MAIN_TYPE_OF_KEY_SETTING = 3;

	public static EGameSettingsInitSourceType[]? gameSettingsInitSourceTypePriority;

	public GameSettings masterVolume = new GameSettings
	{
		GameSettingId = EFunction.MASTERVOLUMEFUNCTION,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MasterVolume,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyVolume(value, "volume_master"),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVolume("volume_master")
	};

	public GameSettings voiceVolume = new GameSettings
	{
		GameSettingId = EFunction.VOICEVOLUMEFUNCTION,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.VoiceVolume,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyVolume(value, "volume_voice"),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVolume("volume_voice")
	};

	public GameSettings musicVolume = new GameSettings
	{
		GameSettingId = EFunction.MUSICVOLUMEFUNCTION,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MusicVolume,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyVolume(value, "volume_music"),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVolume("volume_music")
	};

	public GameSettings sfxVolume = new GameSettings
	{
		GameSettingId = EFunction.SFXVOLUMEFUNCTION,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.SFXVolume,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyVolume(value, "volume_sfx"),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVolume("volume_sfx")
	};

	public GameSettings uiVolume = new GameSettings
	{
		GameSettingId = EFunction.UIVOLUMEFUNCTION,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.UIVolume,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyVolume(value, "volume_sfx_ui"),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVolume("volume_sfx_ui")
	};

	public GameSettings ambVolume = new GameSettings
	{
		GameSettingId = EFunction.AMBVOLUMEFUNCTION,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.AMBVolume,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyVolume(value, "volume_sfx_amb"),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVolume("volume_sfx_amb")
	};

	public GameSettings backendVolume = new GameSettings
	{
		GameSettingId = EFunction.BackendVolume,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.BackendVolume,
		DumpCallback = () => ""
	};

	public GameSettings imageQuality = new GameSettings
	{
		GameSettingId = EFunction.IMAGEQUALITY,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.ImageQuality,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			bool result = GameSettingsUtils.ApplyImageQualityOnly(value);
			GameSettingsUtils.ApplySceneLightQuality(value);
			return result;
		},
		HandleDoneCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			EventSystem.Instance.Emit(EEventName.SetImageQualityWithValue, value);
			EventSystem.Instance.Emit(EEventName.SetImageQuality);
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpImageQuality()
	};

	public GameSettings loadingRangeScaleLevel = new GameSettings
	{
		GameSettingId = EFunction.LOADINGRANGESCALELEVEL,
		ValueType = EGameSettingsValueType.Float,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.RenderDistanceSliderLevel,
		ApplyCallbackFloat = (float value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyLoadingRangeScale(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpLoadingRangeScaleLevel()
	};

	public GameSettings displayMode = new GameSettings
	{
		GameSettingId = EFunction.DISPLAYMODE,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.PcWindowMode,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyDisplayMode(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpDisplayMode()
	};

	public GameSettings resourceStandard = new GameSettings
	{
		GameSettingId = EFunction.RESOURCESTANDARD,
		GetCallbackOrGlobalKey = (Func<int>)(() =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Expected I4, but got Unknown
			return new int?((int)HotFixManager.LocalResourceQualityTier).GetValueOrDefault();
		}),
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyResourceStandard(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpResourceStandard()
	};

	public GameSettings resolution = new GameSettings
	{
		GameSettingId = EFunction.RESOLUTION,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.PcResolutionIndex,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyResolution(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpResolution()
	};

	public GameSettings brightness = new GameSettings
	{
		GameSettingId = EFunction.BRIGHTNESS,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.Brightness,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyBrightness(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpBrightness()
	};

	public GameSettings highestFps = new GameSettings
	{
		GameSettingId = EFunction.HIGHESTFPS,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.CustomFrameRate,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyHighestFps(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpHighestFps()
	};

	public GameSettings shadowQuality = new GameSettings
	{
		GameSettingId = EFunction.SHADOWQUALITY,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.ShadowQuality,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyShadowQuality(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpShadowQuality()
	};

	public GameSettings niagaraQuality = new GameSettings
	{
		GameSettingId = EFunction.NIAGARAQUALITY,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.NiagaraQuality,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyNiagaraQuality(value),
		HandleDoneCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			EventSystem.Instance.Emit(EEventName.SetNiagaraQuality);
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpNiagaraQuality()
	};

	public GameSettings imageDetail = new GameSettings
	{
		GameSettingId = EFunction.IMAGEDETAIL,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.ImageDetail,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyImageDetail(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpImageDetail()
	};

	public GameSettings antiAliasing = new GameSettings
	{
		GameSettingId = EFunction.ANTIALISING,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.AntiAliasing,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyAntiAliasing(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpAntiAliasing()
	};

	public GameSettings sceneAo = new GameSettings
	{
		GameSettingId = EFunction.SCENEAO,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.SceneAo,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplySceneAo(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpSceneAo()
	};

	public GameSettings npcDensity = new GameSettings
	{
		GameSettingId = EFunction.NPCDENSITY,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.NpcDensity,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyNpcDensity(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpNpcDensity()
	};

	public GameSettings nvidiaDlss = new GameSettings
	{
		GameSettingId = EFunction.NVIDIADLSS,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.NvidiaSuperSamplingEnable,
		ApplyCallback = GameSettingsUtils.ApplyNvidiaSuperSamplingEnable,
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpNvidiaDlss()
	};

	public GameSettings nvidiaDlssFg = new GameSettings
	{
		GameSettingId = EFunction.NVIDIADLSSFG,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.NvidiaSuperSamplingFrameGenerate,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyNvidiaSuperSamplingFrameGenerate(value),
		HandleDoneCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			EventSystem.Instance.Emit(EEventName.SetDLSSFGWithValue, value);
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpNvidiaDlssFg()
	};

	public GameSettings nvidiaDlssQuality = new GameSettings
	{
		GameSettingId = EFunction.NVIDIADLSSQUALITY,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.NvidiaSuperSamplingQuality,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyNvidiaSuperSamplingQuality(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpNvidiaDlssQuality()
	};

	public GameSettings nvidiaDlssSharpness = new GameSettings
	{
		GameSettingId = EFunction.NVIDIADLSSSHARPNESS,
		ValueType = EGameSettingsValueType.Float,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.NvidiaSuperSamplingSharpness,
		ApplyCallbackFloat = (float value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyNvidiaSuperSamplingSharpness(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpNvidiaDlssSharpness()
	};

	public GameSettings nvidiaReflex = new GameSettings
	{
		GameSettingId = EFunction.NVIDIAREFLEX,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.NvidiaReflex,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyNvidiaReflex(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpNvidiaReflex()
	};

	public GameSettings hdr = new GameSettings
	{
		GameSettingId = EFunction.HDR,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.Hdr,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyHdrEnable(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpHdr()
	};

	public GameSettings fsr = new GameSettings
	{
		GameSettingId = EFunction.FSR,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.FsrEnable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyFsrEnable(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpFsr()
	};

	public GameSettings xess = new GameSettings
	{
		GameSettingId = EFunction.XESS,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.XessEnable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyXessEnable(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpXess()
	};

	public GameSettings xessQuality = new GameSettings
	{
		GameSettingId = EFunction.XESS_QUALITY,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.XessQuality,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyXessQuality(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpXessQuality()
	};

	public GameSettings xess2 = new GameSettings
	{
		GameSettingId = EFunction.XESS2,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.Xess2Enable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyXess2Enable(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpXess2()
	};

	public GameSettings xess2Fg = new GameSettings
	{
		GameSettingId = EFunction.XESS2_FG,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.Xess2Fg,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyXess2Fg(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpXess2Fg()
	};

	public GameSettings xess2Quality = new GameSettings
	{
		GameSettingId = EFunction.XESS2_QUALITY,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.Xess2Quality,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyXess2Quality(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpXess2Quality()
	};

	public GameSettings fsr3 = new GameSettings
	{
		GameSettingId = EFunction.FSR3,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.Fsr3Enable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyFsr3Enable(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpFsr3()
	};

	public GameSettings fsr3Fg = new GameSettings
	{
		GameSettingId = EFunction.FSR3_FG,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.Fsr3Fg,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyFsr3Fg(value, EFFXFIApplyMode.Default),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpFsr3Fg()
	};

	public GameSettings fsr3Quality = new GameSettings
	{
		GameSettingId = EFunction.FSR3_QUALITY,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.Fsr3Quality,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyFsr3Quality(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpFsr3Quality()
	};

	public GameSettings pssr = new GameSettings
	{
		GameSettingId = EFunction.PSSR,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.PssrEnable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyPssrEnable(value, reason),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpPssr()
	};

	public GameSettings metalFxEnable = new GameSettings
	{
		GameSettingId = EFunction.METALFX,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MetalFxEnable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyMetalFxEnable(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpMetalFxEnable()
	};

	public GameSettings irx = new GameSettings
	{
		GameSettingId = EFunction.IRX,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.IrxEnable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyIrxEnable(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpIrx()
	};

	public GameSettings bloom = new GameSettings
	{
		GameSettingId = EFunction.BLOOM,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.BloomEnable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyBloomEnable(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpBloom()
	};

	public GameSettings volumeFog = new GameSettings
	{
		GameSettingId = EFunction.VOLUMEFOG,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.VolumeFog,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyVolumeFog(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVolumeFog()
	};

	public GameSettings volumeLight = new GameSettings
	{
		GameSettingId = EFunction.VOLUMELIGHT,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.VolumeLight,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyVolumeLight(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVolumeLight()
	};

	public GameSettings motionBlur = new GameSettings
	{
		GameSettingId = EFunction.MOTIONBLUR,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MotionBlur,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyMotionBlur(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpMotionBlur()
	};

	public GameSettings pcvSync = new GameSettings
	{
		GameSettingId = EFunction.PCVSYNC,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.PcVsync,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyPcVsync(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpPcVsync()
	};

	public GameSettings mobileResolution = new GameSettings
	{
		GameSettingId = EFunction.MOBILERESOLUTION,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MobileResolution,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyMobileResolution(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpMobileResolution()
	};

	public GameSettings superResolution = new GameSettings
	{
		GameSettingId = EFunction.SUPERRESOLUTION,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.SuperResolution,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => true,
		DumpCallback = () => "[DumpVoicePackManager]this is just a null entry"
	};

	public GameSettings textLanguage = new GameSettings
	{
		GameSettingId = EFunction.TEXTLANGUAGE,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.TextLanguage,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => (reason == EGameSettingsApplyReason.WhenGameStart) ? GameSettingsUtils.ApplyTextLanguageOnGameStart(value) : GameSettingsUtils.ApplyTextLanguage(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpTextLanguage()
	};

	public GameSettings voiceLanguage = new GameSettings
	{
		GameSettingId = EFunction.VOICELANGUAGE,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.VoiceLanguage,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyLanguageAudio(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVoiceLanguage()
	};

	public GameSettings voicePackManager = new GameSettings
	{
		GameSettingId = EFunction.VOICEPACKMANAGER,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[DumpVoicePackManager]this is just a switch entry"
	};

	public GameSettings voiceRoleCustomManager = new GameSettings
	{
		GameSettingId = EFunction.VOICEROLECUSTOM,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[DumpVoicePackManager]this is just a switch entry"
	};

	private readonly GameSettings BlockNonCombatMechaVoice = new GameSettings
	{
		GameSettingId = EFunction.BlockNonCombatMechaVoice,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.BlockNonCombatMechaVoice,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyBlockNonCombatMechaVoice(value),
		DumpCallback = () => $"[BlockNonCombatMechaVoice] {GameSettingsUtils.IsNonCombatMechaVoiceBlocked}"
	};

	public GameSettings adviceSetting = new GameSettings
	{
		GameSettingId = EFunction.ADVICESETTING,
		GetCallbackOrGlobalKey = (Func<int>)(() => AdviceModel.Instance.GetAdviceShowSetting() ? 1 : 0),
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			if (reason == EGameSettingsApplyReason.WhenUi)
			{
				AdviceController.Instance.RequestSetAdviceShowState(value == 1);
			}
			return false;
		},
		DumpCallback = () => "[DumpAdviceSetting]same to getter"
	};

	public GameSettings genderSetting = new GameSettings
	{
		GameSettingId = EFunction.GENDERSETTING,
		GetCallbackOrGlobalKey = (Func<int>)(() =>
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int? curSelectMainRoleId = RoleModel.Instance.GetCurSelectMainRoleId();
			if (!curSelectMainRoleId.HasValue)
			{
				return 0;
			}
			Nullable mainRoleById = RoleConfig.Instance.GetMainRoleById(curSelectMainRoleId.Value);
			if (!mainRoleById.HasValue)
			{
				return 0;
			}
			MainRoleConfig value = mainRoleById.Value;
			return value.Gender;
		}),
		DumpCallback = () => "[DumpGenderSetting]same to getter"
	};

	public GameSettings horizontalViewSensitivity = new GameSettings
	{
		GameSettingId = EFunction.HorizontalViewSensitivity,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.HorizontalViewSensitivity,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			if (Platform.Instance.IsCloudGame())
			{
				GameSettingsUtils.ApplyMobileHorizontalViewSensitivity(value);
			}
			else
			{
				GameSettingsUtils.ApplyHorizontalViewSensitivity(value);
			}
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpHorizontalViewSensitivity()
	};

	public GameSettings verticalViewSensitivity = new GameSettings
	{
		GameSettingId = EFunction.VerticalViewSensitivity,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.VerticalViewSensitivity,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			if (Platform.Instance.IsCloudGame())
			{
				GameSettingsUtils.ApplyMobileVerticalViewSensitivity(value);
			}
			else
			{
				GameSettingsUtils.ApplyVerticalViewSensitivity(value);
			}
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVerticalViewSensitivity()
	};

	public GameSettings aimHorizontalViewSensitivity = new GameSettings
	{
		GameSettingId = EFunction.AimHorizontalViewSensitivity,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.AimHorizontalViewSensitivity,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			if (Platform.Instance.IsCloudGame())
			{
				GameSettingsUtils.ApplyMobileAimHorizontalViewSensitivity(value);
			}
			else
			{
				GameSettingsUtils.ApplyAimHorizontalViewSensitivity(value);
			}
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpAimHorizontalViewSensitivity()
	};

	public GameSettings aimVerticalViewSensitivity = new GameSettings
	{
		GameSettingId = EFunction.AimVerticalViewSensitivity,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.AimVerticalViewSensitivity,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			if (Platform.Instance.IsCloudGame())
			{
				GameSettingsUtils.ApplyMobileAimVerticalViewSensitivity(value);
			}
			else
			{
				GameSettingsUtils.ApplyAimVerticalViewSensitivity(value);
			}
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpAimVerticalViewSensitivity()
	};

	public GameSettings cameraShakeStrength = new GameSettings
	{
		GameSettingId = EFunction.CameraShakeStrength,
		ValueType = EGameSettingsValueType.Float,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.CameraShakeStrength,
		ApplyCallbackFloat = (float value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyCameraShakeStrength(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpCameraShakeStrength()
	};

	public GameSettings mobileHorizontalViewSensitivity = new GameSettings
	{
		GameSettingId = EFunction.MobileHorizontalViewSensitivity,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MobileHorizontalViewSensitivity,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyMobileHorizontalViewSensitivity(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpHorizontalViewSensitivity()
	};

	public GameSettings mobileVerticalViewSensitivity = new GameSettings
	{
		GameSettingId = EFunction.MobileVerticalViewSensitivity,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MobileVerticalViewSensitivity,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyMobileVerticalViewSensitivity(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVerticalViewSensitivity()
	};

	public GameSettings mobileAimHorizontalViewSensitivity = new GameSettings
	{
		GameSettingId = EFunction.MobileAimHorizontalViewSensitivity,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MobileAimHorizontalViewSensitivity,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyMobileAimHorizontalViewSensitivity(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpAimHorizontalViewSensitivity()
	};

	public GameSettings mobileAimVerticalViewSensitivity = new GameSettings
	{
		GameSettingId = EFunction.MobileAimVerticalViewSensitivity,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MobileAimVerticalViewSensitivity,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyMobileAimVerticalViewSensitivity(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpAimVerticalViewSensitivity()
	};

	public GameSettings commonSpringArmLength = new GameSettings
	{
		GameSettingId = EFunction.CommonSpringArmLength,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.CommonSpringArmLength,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyCommonSpringArmLength(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpCommonSpringArmLength()
	};

	public GameSettings fightSpringArmLength = new GameSettings
	{
		GameSettingId = EFunction.FightSpringArmLength,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.FightSpringArmLength,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyFightSpringArmLength(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpFightSpringArmLength()
	};

	public GameSettings resetFocusEnable = new GameSettings
	{
		GameSettingId = EFunction.ResetFocusEnable,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.IsResetFocusEnable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyResetFocusEnable(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpResetFocusEnable()
	};

	public GameSettings isSidestepCameraEnable = new GameSettings
	{
		GameSettingId = EFunction.IsSidestepCameraEnable,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.IsSidestepCameraEnable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyIsSidestepCameraEnable(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpIsSidestepCameraEnable()
	};

	public GameSettings isSoftLockCameraEnable = new GameSettings
	{
		GameSettingId = EFunction.IsSoftLockCameraEnable,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.IsSoftLockCameraEnable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyIsSoftLockCameraEnable(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpIsSoftLockCameraEnable()
	};

	public GameSettings joystickShakeStrength = new GameSettings
	{
		GameSettingId = EFunction.JoystickShakeStrength,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.JoystickShakeStrength,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyJoystickShakeStrength(value),
		DumpCallback = () => "[DumpJoystickShakeStrength]no way to dump"
	};

	public GameSettings joystickShakeType = new GameSettings
	{
		GameSettingId = EFunction.JoystickShakeType,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.JoystickShakeType,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyJoystickShakeType(value),
		DumpCallback = () => "[DumpJoystickShakeType]no way to dump"
	};

	public GameSettings gamepadSpeakerSwitch = new GameSettings
	{
		GameSettingId = EFunction.GamepadSpeakerSwitch,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.GamepadSpeakerSwitch,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyGamepadSpeakerSwitch(value),
		DumpCallback = () => "[DumpGamepadSpeakerSwitch]no way to dump"
	};

	public GameSettings gamepadSpeakerVolume = new GameSettings
	{
		GameSettingId = EFunction.GamepadSpeakerVolume,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.GamepadSpeakerVolume,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyGamepadSpeakerVolume(value),
		DumpCallback = () => "[DumpGamepadSpeakerVolume]no way to dump"
	};

	public GameSettings walkOrRunRate = new GameSettings
	{
		GameSettingId = EFunction.WalkOrRunRate,
		ValueType = EGameSettingsValueType.Float,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.WalkOrRunRate,
		ApplyCallbackFloat = (float value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyWalkOrRunRate(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpWalkOrRunRate()
	};

	public GameSettings joystickMode = new GameSettings
	{
		GameSettingId = EFunction.JoystickMode,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.JoystickMode,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyJoystickMode(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpJoystickMode()
	};

	public GameSettings mobileButtonCustom = new GameSettings
	{
		GameSettingId = EFunction.MobileButtonCustom,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[mobileButtonCustom]this is just a switch entry"
	};

	public GameSettings skillButtonMode = new GameSettings
	{
		GameSettingId = EFunction.SkillButtonMode,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.IsAutoSwitchSkillButtonMode,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyAutoSwitchSkillButtonMode(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpSkillButtonMode()
	};

	public GameSettings cdKey = new GameSettings
	{
		GameSettingId = EFunction.CdKey,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[DumpCdKey]this is just a switch entry"
	};

	public GameSettings resDownLoad = new GameSettings
	{
		GameSettingId = EFunction.ResDownLoad,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[resDownLoad]SubPackageDownLoad"
	};

	public GameSettings resClear = new GameSettings
	{
		GameSettingId = EFunction.ResClear,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[resClear]SubPackageDownLoadClear"
	};

	public GameSettings pushMode = new GameSettings
	{
		GameSettingId = EFunction.PushMode,
		GetCallbackOrGlobalKey = (Func<int>)(() => KuroPushController.Instance.GetPushState() ? 1 : 0),
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			if (reason == EGameSettingsApplyReason.WhenUi)
			{
				GameSettingsUtils.ApplyPushEnableState(value, reason);
				return true;
			}
			return false;
		},
		DumpCallback = () => "[DumpPushMode]same to getter"
	};

	public GameSettings aimAssist = new GameSettings
	{
		GameSettingId = EFunction.AimAssist,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.AimAssistEnable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyAimAssistEnable(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpAimAssist()
	};

	public GameSettings keyboardLockEnemyMode = new GameSettings
	{
		GameSettingId = EFunction.KeyboardLockEnemyMode,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.KeyboardLockEnemyMode,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyKeyboardLockEnemyMode(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpKeyboardLockEnemyMode()
	};

	public GameSettings horizontalViewRevert = new GameSettings
	{
		GameSettingId = EFunction.HorizontalViewRevert,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.HorizontalViewRevert,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			if (Info.Instance.IsInGamepad())
			{
				GameSettingsUtils.ApplyHorizontalViewRevert(value);
			}
			return true;
		},
		DumpCallback = () => "[DumpHorizontalViewRevert]no way to dump"
	};

	public GameSettings verticalViewRevert = new GameSettings
	{
		GameSettingId = EFunction.VerticalViewRevert,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.VerticalViewRevert,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			if (Info.Instance.IsInGamepad())
			{
				GameSettingsUtils.ApplyVerticalViewRevert(value);
			}
			return true;
		},
		DumpCallback = () => "[DumpVerticalViewRevert]no way to dump"
	};

	public GameSettings skillLockEnemyMode = new GameSettings
	{
		GameSettingId = EFunction.SkillLockEnemyMode,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.SkillLockEnemyMode,
		DumpCallback = () => "[DumpSkillLockEnemyMode]same to getter"
	};

	public GameSettings gamepadLockEnemyMode = new GameSettings
	{
		GameSettingId = EFunction.GamepadLockEnemyMode,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.GamepadLockEnemyMode,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyGamepadLockEnemyMode(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpGamepadLockEnemyMode()
	};

	public GameSettings enemyHitDisplayMode = new GameSettings
	{
		GameSettingId = EFunction.EnemyHitDisplayMode,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.EnemyHitDisplayMode,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyEnemyHitDisplayMode(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpEnemyHitDisplayMode()
	};

	public GameSettings mobileGamepadMode = new GameSettings
	{
		GameSettingId = EFunction.MobileGamepadMode,
		GetCallbackOrGlobalKey = (Func<int>)(() => PlatformModel.Instance.IsGamepadAttached() ? 1 : 0),
		DumpCallback = () => "[DumpMobileGamepadMode]same to getter"
	};

	public GameSettings autoAdjustImageQuality = new GameSettings
	{
		GameSettingId = EFunction.AutoAdjustImageQuality,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.AutoAdjustImageQuality,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyAutoAdjustImageQuality(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpAutoAdjustImageQuality()
	};

	public GameSettings showDamage = new GameSettings
	{
		GameSettingId = EFunction.ShowDamage,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.ShowDamage,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyShowDamage(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpShowDamage()
	};

	public GameSettings dynamicBones = new GameSettings
	{
		GameSettingId = EFunction.DynamicBones,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.DynamicBones,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyDynamicBones(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpDynamicBones()
	};

	public GameSettings uiPureMode = new GameSettings
	{
		GameSettingId = EFunction.UIPureMode,
		GetCallbackOrGlobalKey = (Func<int>)(() => (BattleUiModel.Instance.PureModeData != null && BattleUiModel.Instance.PureModeData.IsOpen) ? 1 : 0),
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyUiPureMode(value),
		DumpCallback = () => "[DumpUiPureMode]same to getter"
	};

	public GameSettings flyControlMode = new GameSettings
	{
		GameSettingId = EFunction.FlyControlMode,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.FlyControlMode,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => true,
		DumpCallback = () => "[DumpFlyControlMode]same to getter"
	};

	public GameSettings mechaFlyDefaultControlMode = new GameSettings
	{
		GameSettingId = EFunction.MechaFlyDefaultControlMode,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MechaFlyDefaultControlMode,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => true,
		DumpCallback = () => "[DumpMechaFlyDefaultControlMode]same to getter"
	};

	public GameSettings mechaFlySprintToggle = new GameSettings
	{
		GameSettingId = EFunction.MechaFlySprintToggle,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MechaFlySprintToggle,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => true,
		DumpCallback = () => "[DumpMechaFlySprintToggle]same to getter"
	};

	public GameSettings mechaFlyVerticalInputRevert = new GameSettings
	{
		GameSettingId = EFunction.MechaFlyVerticalInputRevert,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MechaFlyVerticalInputRevert,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => true,
		DumpCallback = () => "[DumpMechaFlyVerticalInputRevert]same to getter"
	};

	public GameSettings dolbyAtmos = new GameSettings
	{
		GameSettingId = EFunction.DOLBYATOMS,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.DolbyAtmos,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyDolbyAtmos(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVolume("volume_dolby_atmos")
	};

	public GameSettings flowAdaptation = new GameSettings
	{
		GameSettingId = EFunction.FlowAdaptation,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.FlowAdaptation,
		DumpCallback = () => "[DumpFlowAdaptation]same to getter"
	};

	public GameSettings rayTracing = new GameSettings
	{
		GameSettingId = EFunction.RayTracing,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.RayTracing,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyRayTracing(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpRayTracing(),
		HandleDoneCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			EventSystem.Instance.Emit(EEventName.SetRayTracingWithValue, value);
		}
	};

	public GameSettings rayTracedReflection = new GameSettings
	{
		GameSettingId = EFunction.RayTracedReflection,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.RayTracedReflection,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyRayTracedReflection(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpRayTracedReflection()
	};

	public GameSettings rayTracedGI = new GameSettings
	{
		GameSettingId = EFunction.RayTracedGI,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.RayTracedGI,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyRayTracedGI(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpRayTracedGI()
	};

	public GameSettings rayTracedShadow = new GameSettings
	{
		GameSettingId = EFunction.RayTracedShadow,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.RayTracedShadow,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyRayTracedShadow(value),
		DumpCallback = () => "[DumpRayTracedShadow]not implemented"
	};

	public GameSettings teammateFx = new GameSettings
	{
		GameSettingId = EFunction.TeammateFx,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.TeammateFx,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			EffectEnvironment.Instance.DisableOtherEffect = value == 0;
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpTeammateFx()
	};

	public GameSettings saturation = new GameSettings
	{
		GameSettingId = EFunction.Saturation,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.SaturationNew,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplySaturationClient(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpSaturation()
	};

	public GameSettings contrast = new GameSettings
	{
		GameSettingId = EFunction.Contrast,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.ContrastNew,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyContrastClient(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpContrast()
	};

	public GameSettings filter = new GameSettings
	{
		GameSettingId = EFunction.Filter,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpFilter()
	};

	public GameSettings skinDamageMode = new GameSettings
	{
		GameSettingId = EFunction.SkinDamageMode,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.SkinDamageMode,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplySkinDamageMode(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpSkinDamageMode()
	};

	public GameSettings playStationOnly = new GameSettings
	{
		GameSettingId = EFunction.PlayStationOnly,
		GetCallbackOrGlobalKey = (Func<int>)(() => KuroSdkModel.Instance.PlayStationPlayOnlyState ? 1 : 0),
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			if (reason == EGameSettingsApplyReason.WhenUi)
			{
				KuroSdkController.Instance.RequestChangeServerPlayStationPlayOnlyState(value == 1);
			}
			return false;
		},
		DumpCallback = () => "[DumpPlayStationOnly]same to getter"
	};

	public GameSettings adrenoFME = new GameSettings
	{
		GameSettingId = EFunction.AdrenoFME,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.AfmeSince2Dot3,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyAFMEOption(value);
			return true;
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpAdrenoFME()
	};

	public GameSettings userCenterDomestic = new GameSettings
	{
		GameSettingId = EFunction.UserCenterDomestic,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[DumpUserCenterDomestic]this is just a switch entry"
	};

	public GameSettings userCenterOverseas = new GameSettings
	{
		GameSettingId = EFunction.UserCenterOverseas,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[userCenterOverseas]this is just a switch entry"
	};

	public GameSettings privacyPolicyDomestic = new GameSettings
	{
		GameSettingId = EFunction.PrivacyPolicyDomestic,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[privacyPolicyDomestic]this is just a switch entry"
	};

	public GameSettings privacyPolicyOverSeas = new GameSettings
	{
		GameSettingId = EFunction.PrivacyPolicyOverSeas,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[privacyPolicyOverSeas]this is just a switch entry"
	};

	public GameSettings termsOfUseDomestic = new GameSettings
	{
		GameSettingId = EFunction.TermsOfUseDomestic,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[termsOfUseDomestic]this is just a switch entry"
	};

	public GameSettings termsOfUseOverSeas = new GameSettings
	{
		GameSettingId = EFunction.TermsOfUseOverSeas,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[termsOfUseOverSeas]this is just a switch entry"
	};

	public GameSettings childrenPrivacy = new GameSettings
	{
		GameSettingId = EFunction.ChildrenPrivacy,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[childrenPrivacy]this is just a switch entry"
	};

	public GameSettings thirdPartyInfo = new GameSettings
	{
		GameSettingId = EFunction.ThirdPartyInfo,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[thirdPartyInfo]this is just a switch entry"
	};

	public GameSettings privacyPolicySetting = new GameSettings
	{
		GameSettingId = EFunction.PrivacyPolicySetting,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[privacyPolicySetting]this is just a switch entry"
	};

	public GameSettings licenseSetting = new GameSettings
	{
		GameSettingId = EFunction.License,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[license]this is just a switch entry"
	};

	public GameSettings logUploadSetting = new GameSettings
	{
		GameSettingId = EFunction.LogUpload,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[logUpload]this is just a switch entry"
	};

	public GameSettings basicGraphicSetting = new GameSettings
	{
		GameSettingId = EFunction.BasicGraphicSetting,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[basicGraphicSetting]this is just a switch entry"
	};

	public GameSettings autoRun = new GameSettings
	{
		GameSettingId = EFunction.AutoRun,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.AutoRun,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyAutoRun(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpAutoRun()
	};

	public GameSettings autoSprint = new GameSettings
	{
		GameSettingId = EFunction.AutoSprint,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.AutoSprint,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyAutoSprint(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpAutoSprint()
	};

	public GameSettings vulkan = new GameSettings
	{
		GameSettingId = EFunction.Vulkan,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.Vulkan,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyVulkan(value),
		HandleDoneCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			if (reason == EGameSettingsApplyReason.WhenUi || reason == EGameSettingsApplyReason.WhenGameStart)
			{
				LocalStorage.SetGlobal(ELocalStorageGlobalKey.VulkanChangeFlag, value: true);
			}
		},
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVulkan()
	};

	public GameSettings showOtherName = new GameSettings
	{
		GameSettingId = EFunction.ShowOtherName,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.ShowOtherName,
		HandleDoneCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			EventSystem.Instance.Emit(EEventName.RefreshPlayerInfoVisible);
		},
		DumpCallback = () => "[DumpAdviceSetting]same to getter"
	};

	public GameSettings waterInteract = new GameSettings
	{
		GameSettingId = EFunction.WaterInteract,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.WaterInteract,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyWaterInteract(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpWaterInteract()
	};

	public GameSettings vegetationDither = new GameSettings
	{
		GameSettingId = EFunction.VegetationDither,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.VegetationDither,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyVegetationDither(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVegetationDither()
	};

	public GameSettings vegetationDensity = new GameSettings
	{
		GameSettingId = EFunction.VegetationDensity,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.VegetationDensity,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyVegetationDensity(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpVegetationDensity()
	};

	public GameSettings versionCheck = new GameSettings
	{
		GameSettingId = EFunction.VersionCheck,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => ""
	};

	public GameSettings imageDisplayMode = new GameSettings
	{
		GameSettingId = EFunction.ImageDisplayMode,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.ImageDisplayMode,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyImageDisplayMode(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpImageDisplayMode()
	};

	public GameSettings eyeProtection = new GameSettings
	{
		GameSettingId = EFunction.EyeProtection,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.EyeProtection,
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpEyeProtection()
	};

	public GameSettings eyeProtectionMode = new GameSettings
	{
		GameSettingId = EFunction.EyeProtectionMode,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.EyeProtectionMode,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyEyeProtectionMode(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpEyeProtectionMode()
	};

	public GameSettings eyeProtectionTemp = new GameSettings
	{
		GameSettingId = EFunction.EyeProtectionTemp,
		ValueType = EGameSettingsValueType.Float,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.EyeProtectionTemp,
		ApplyCallbackFloat = (float value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyEyeProtectionTemp(value, GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.EyeProtectionMode)),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpEyeProtectionTemp()
	};

	public GameSettings eyeProtectionStrength = new GameSettings
	{
		GameSettingId = EFunction.EyeProtectionStrength,
		ValueType = EGameSettingsValueType.Float,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.EyeProtectionStrength,
		ApplyCallbackFloat = (float value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyEyeProtectionStrength(value, GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.EyeProtectionMode)),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpEyeProtectionStrength()
	};

	public GameSettings eyeProtectionBrightness = new GameSettings
	{
		GameSettingId = EFunction.EyeProtectionBrightness,
		ValueType = EGameSettingsValueType.Float,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.EyeProtectionBrightness,
		ApplyCallbackFloat = (float value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyEyeProtectionBrightness(value, GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.EyeProtectionMode)),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpEyeProtectionBrightness()
	};

	public GameSettings eyeProtectionTexture = new GameSettings
	{
		GameSettingId = EFunction.EyeProtectionTexture,
		ValueType = EGameSettingsValueType.Float,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.EyeProtectionTexture,
		ApplyCallbackFloat = (float value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyEyeProtectionTexture(value, GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.EyeProtectionMode)),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpEyeProtectionTexture()
	};

	public GameSettings autoExposure = new GameSettings
	{
		GameSettingId = EFunction.AutoExposure,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.AutoExposure,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyAutoExposure(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpAutoExposure()
	};

	public GameSettings harmonySuperResolution = new GameSettings
	{
		GameSettingId = EFunction.HarmonySuperResolution,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.HarmonySuperResolution,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyHarmonySuperResolution(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpHarmonySuperResolution()
	};

	public GameSettings harmonyRayTracingBoost = new GameSettings
	{
		GameSettingId = EFunction.HarmonyRayTracingBoost,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.HarmonyRayTracingBoost,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyHarmonyRayTracingBoost(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpHarmonyRayTracingBoost()
	};

	public GameSettings harmonyRayTracingBoostAdvanced = new GameSettings
	{
		GameSettingId = EFunction.HarmonyRayTracingBoostAdvanced,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.HarmonyRayTracingBoostAdvanced,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => GameSettingsUtils.ApplyHarmonyRayTracingBoost(value),
		DumpCallback = () => GameSettingsDumpUtils.Instance.DumpHarmonyRayTracingBoost()
	};

	public GameSettings adjustiveGamePadTrigger = new GameSettings
	{
		GameSettingId = EFunction.AdjustiveGamePadTrigger,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.AdjustiveGamePadTrigger,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyAdjustiveGamePadTrigger(value);
			return true;
		},
		DumpCallback = () => "[AdjustiveGamePadTrigger]same to getter"
	};

	public GameSettings gamepadLeftStickDeadZone = new GameSettings
	{
		GameSettingId = EFunction.GamepadLeftStickDeadZone,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.GamepadLeftStickDeadZone,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyGamepadLeftStickDeadZone(value);
			return true;
		},
		DumpCallback = () => "[GamepadLeftStickDeadZone]same to getter"
	};

	public GameSettings gamepadRightStickDeadZone = new GameSettings
	{
		GameSettingId = EFunction.GamepadRightStickDeadZone,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.GamepadRightStickDeadZone,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyGamepadRightStickDeadZone(value);
			return true;
		},
		DumpCallback = () => "[GamepadRightStickDeadZone]same to getter"
	};

	public GameSettings gamepadLeftTriggerDeadZone = new GameSettings
	{
		GameSettingId = EFunction.GamepadLeftTriggerDeadZone,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.GamepadLeftTriggerDeadZone,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyGamepadLeftTriggerDeadZone(value);
			return true;
		},
		DumpCallback = () => "[GamepadLeftTriggerDeadZone]same to getter"
	};

	public GameSettings gamepadRightTriggerDeadZone = new GameSettings
	{
		GameSettingId = EFunction.GamepadRightTriggerDeadZone,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.GamepadRightTriggerDeadZone,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyGamepadRightTriggerDeadZone(value);
			return true;
		},
		DumpCallback = () => "[GamepadRightTriggerDeadZone]same to getter"
	};

	public GameSettings motorAccleratePressType = new GameSettings
	{
		GameSettingId = EFunction.MotorAutoLongPressSpeedUp,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MotorAutoLongPressSpeedUp,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyMotorAutoLongPressSpeedUp(value);
			return true;
		},
		DumpCallback = () => "[MotorAutoLongPressSpeedUp]same to getter"
	};

	public GameSettings motorAutoAcceleratorSettingEnable = new GameSettings
	{
		GameSettingId = EFunction.MotorAutoAcceleratorSettingEnable,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MotorAutoAcceleratorSettingEnable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyMotorAutoAcceleratorSettingEnable(value);
			return true;
		},
		DumpCallback = () => "[MotorAutoAcceleratorSettingEnable]same to getter"
	};

	public GameSettings motorDriftAcceleratorSettingEnable = new GameSettings
	{
		GameSettingId = EFunction.MotorDriftAcceleratorSettingEnable,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MotorDriftAcceleratorSettingEnable,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyMotorDriftAcceleratorSettingEnable(value);
			return true;
		},
		DumpCallback = () => "[MotorDriftAcceleratorSettingEnable]same to getter"
	};

	public GameSettings motorDriftModel = new GameSettings
	{
		GameSettingId = EFunction.MotorDriftModel,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MotorDriftModel,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => true,
		DumpCallback = () => "[MotorDriftAcceleratorSettingEnable]same to getter"
	};

	public GameSettings motorHudVisible = new GameSettings
	{
		GameSettingId = EFunction.MotorHudVisible,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MotorHudVisible,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyMotorHudVisible(value);
			return true;
		},
		DumpCallback = () => "[MotorHudVisible]same to getter"
	};

	public GameSettings subTitleOption = new GameSettings
	{
		GameSettingId = EFunction.SubTitleOption,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.SubTitleOption,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => true,
		DumpCallback = () => "[SubTitleOption]same to getter"
	};

	public GameSettings motorTouchFixedPosition = new GameSettings
	{
		GameSettingId = EFunction.MotorIsDynamicJoystick,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MotorIsDynamicJoystick,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyMotorIsDynamicJoystick(value);
			return true;
		},
		DumpCallback = () => "[MotorIsDynamicJoystick]same to getter"
	};

	public GameSettings motorMobileButtonCustom = new GameSettings
	{
		GameSettingId = EFunction.MotorMobileButtonCustom,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[motorMobileButtonCustom]this is just a switch entry"
	};

	public GameSettings mechaMobileButtonCustom = new GameSettings
	{
		GameSettingId = EFunction.MechaMobileButtonCustom,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => "[mechaMobileButtonCustom]this is just a switch entry"
	};

	public GameSettings motorMobileButtonLayout = new GameSettings
	{
		GameSettingId = EFunction.MotorMobileButtonLayout,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MotorMobileButtonLayout,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			bool value2 = value == 0;
			BattleUiModel.Instance.JoystickData.RefreshMotorMobileButtonLayout(value2);
			return true;
		},
		DumpCallback = () => "[MotorMobileButtonLayout]same to getter"
	};

	public GameSettings deviceInfo = new GameSettings
	{
		GameSettingId = EFunction.DeviceInfo,
		GetCallbackOrGlobalKey = (Func<int>)(() => 0),
		DumpCallback = () => ""
	};

	public GameSettings uiBrightness = new GameSettings
	{
		GameSettingId = EFunction.UiBrightness,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.UiBrightness,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyUiBrightness(value);
			return true;
		},
		DumpCallback = () => "[UiBrightness]same to getter"
	};

	public GameSettings peakBrightness = new GameSettings
	{
		GameSettingId = EFunction.PeakBrightness,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.PeakBrightness,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyPeakBrightness(value);
			return true;
		},
		DumpCallback = () => "[PeakBrightness]same to getter"
	};

	public GameSettings motorFlyControlMode = new GameSettings
	{
		GameSettingId = EFunction.MotorFlyControlMode,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.MotorFlyControlMode,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) => true,
		DumpCallback = () => "[MotorFlyControlMode]same to getter"
	};

	public GameSettings anisoLevel = new GameSettings
	{
		GameSettingId = EFunction.AnisoLevel,
		GetCallbackOrGlobalKey = ELocalStorageGlobalKey.AnisoLevel,
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			GameSettingsUtils.ApplyAnisoLevel(value);
			return true;
		},
		DumpCallback = () => "[anisoLevel]Anisotropic Level"
	};

	public GameSettings xboxOnly = new GameSettings
	{
		GameSettingId = EFunction.XboxOnly,
		GetCallbackOrGlobalKey = (Func<int>)(() => KuroSdkModel.Instance.XboxPlayOnlyState ? 1 : 0),
		ApplyCallback = (int value, EGameSettingsApplyReason reason) =>
		{
			if (reason == EGameSettingsApplyReason.WhenUi)
			{
				KuroSdkController.Instance.RequestChangeServerXboxPlayOnlyState(value == 1);
			}
			return false;
		},
		DumpCallback = () => "[DumpXboxOnly]same to getter"
	};

	public static Dictionary<EFunction, IGameSettings>? function2GameSettings;

	static GameSettingsDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		gameSettingsInitSourceTypePriority = new EGameSettingsInitSourceType[15]
		{
			EGameSettingsInitSourceType.CloudOverride,
			EGameSettingsInitSourceType.RecommendQualityOverride,
			EGameSettingsInitSourceType.LoginOverride,
			EGameSettingsInitSourceType.LowMemoryOverride,
			EGameSettingsInitSourceType.InitOverride,
			EGameSettingsInitSourceType.LocalStorage,
			EGameSettingsInitSourceType.From1Dot3,
			EGameSettingsInitSourceType.From1Dot2,
			EGameSettingsInitSourceType.From1Dot1,
			EGameSettingsInitSourceType.From1Dot0,
			EGameSettingsInitSourceType.RenderFeatureDefaultConfigOverride,
			EGameSettingsInitSourceType.RenderFeatureDefaultConfig,
			EGameSettingsInitSourceType.CustomOverrideDefault,
			EGameSettingsInitSourceType.UserSettingIni,
			EGameSettingsInitSourceType.GameSettingDefaultConfig
		};
		GameSettingsDefine gameSettingsDefine = new GameSettingsDefine();
		function2GameSettings = new Dictionary<EFunction, IGameSettings>
		{
			{
				EFunction.MASTERVOLUMEFUNCTION,
				gameSettingsDefine.masterVolume
			},
			{
				EFunction.VOICEVOLUMEFUNCTION,
				gameSettingsDefine.voiceVolume
			},
			{
				EFunction.MUSICVOLUMEFUNCTION,
				gameSettingsDefine.musicVolume
			},
			{
				EFunction.SFXVOLUMEFUNCTION,
				gameSettingsDefine.sfxVolume
			},
			{
				EFunction.UIVOLUMEFUNCTION,
				gameSettingsDefine.uiVolume
			},
			{
				EFunction.AMBVOLUMEFUNCTION,
				gameSettingsDefine.ambVolume
			},
			{
				EFunction.BackendVolume,
				gameSettingsDefine.backendVolume
			},
			{
				EFunction.IMAGEQUALITY,
				gameSettingsDefine.imageQuality
			},
			{
				EFunction.DISPLAYMODE,
				gameSettingsDefine.displayMode
			},
			{
				EFunction.RESOURCESTANDARD,
				gameSettingsDefine.resourceStandard
			},
			{
				EFunction.RESOLUTION,
				gameSettingsDefine.resolution
			},
			{
				EFunction.BRIGHTNESS,
				gameSettingsDefine.brightness
			},
			{
				EFunction.HIGHESTFPS,
				gameSettingsDefine.highestFps
			},
			{
				EFunction.SHADOWQUALITY,
				gameSettingsDefine.shadowQuality
			},
			{
				EFunction.NIAGARAQUALITY,
				gameSettingsDefine.niagaraQuality
			},
			{
				EFunction.IMAGEDETAIL,
				gameSettingsDefine.imageDetail
			},
			{
				EFunction.ANTIALISING,
				gameSettingsDefine.antiAliasing
			},
			{
				EFunction.SCENEAO,
				gameSettingsDefine.sceneAo
			},
			{
				EFunction.NPCDENSITY,
				gameSettingsDefine.npcDensity
			},
			{
				EFunction.NVIDIADLSS,
				gameSettingsDefine.nvidiaDlss
			},
			{
				EFunction.NVIDIADLSSFG,
				gameSettingsDefine.nvidiaDlssFg
			},
			{
				EFunction.NVIDIADLSSQUALITY,
				gameSettingsDefine.nvidiaDlssQuality
			},
			{
				EFunction.NVIDIADLSSSHARPNESS,
				gameSettingsDefine.nvidiaDlssSharpness
			},
			{
				EFunction.NVIDIAREFLEX,
				gameSettingsDefine.nvidiaReflex
			},
			{
				EFunction.HDR,
				gameSettingsDefine.hdr
			},
			{
				EFunction.FSR,
				gameSettingsDefine.fsr
			},
			{
				EFunction.XESS,
				gameSettingsDefine.xess
			},
			{
				EFunction.XESS_QUALITY,
				gameSettingsDefine.xessQuality
			},
			{
				EFunction.XESS2,
				gameSettingsDefine.xess2
			},
			{
				EFunction.XESS2_FG,
				gameSettingsDefine.xess2Fg
			},
			{
				EFunction.XESS2_QUALITY,
				gameSettingsDefine.xess2Quality
			},
			{
				EFunction.FSR3,
				gameSettingsDefine.fsr3
			},
			{
				EFunction.FSR3_FG,
				gameSettingsDefine.fsr3Fg
			},
			{
				EFunction.FSR3_QUALITY,
				gameSettingsDefine.fsr3Quality
			},
			{
				EFunction.PSSR,
				gameSettingsDefine.pssr
			},
			{
				EFunction.METALFX,
				gameSettingsDefine.metalFxEnable
			},
			{
				EFunction.IRX,
				gameSettingsDefine.irx
			},
			{
				EFunction.BLOOM,
				gameSettingsDefine.bloom
			},
			{
				EFunction.VOLUMEFOG,
				gameSettingsDefine.volumeFog
			},
			{
				EFunction.VOLUMELIGHT,
				gameSettingsDefine.volumeLight
			},
			{
				EFunction.MOTIONBLUR,
				gameSettingsDefine.motionBlur
			},
			{
				EFunction.PCVSYNC,
				gameSettingsDefine.pcvSync
			},
			{
				EFunction.MOBILERESOLUTION,
				gameSettingsDefine.mobileResolution
			},
			{
				EFunction.SUPERRESOLUTION,
				gameSettingsDefine.superResolution
			},
			{
				EFunction.TEXTLANGUAGE,
				gameSettingsDefine.textLanguage
			},
			{
				EFunction.VOICELANGUAGE,
				gameSettingsDefine.voiceLanguage
			},
			{
				EFunction.VOICEPACKMANAGER,
				gameSettingsDefine.voicePackManager
			},
			{
				EFunction.VOICEROLECUSTOM,
				gameSettingsDefine.voiceRoleCustomManager
			},
			{
				EFunction.BlockNonCombatMechaVoice,
				gameSettingsDefine.BlockNonCombatMechaVoice
			},
			{
				EFunction.ADVICESETTING,
				gameSettingsDefine.adviceSetting
			},
			{
				EFunction.GENDERSETTING,
				gameSettingsDefine.genderSetting
			},
			{
				EFunction.HorizontalViewSensitivity,
				gameSettingsDefine.horizontalViewSensitivity
			},
			{
				EFunction.VerticalViewSensitivity,
				gameSettingsDefine.verticalViewSensitivity
			},
			{
				EFunction.AimHorizontalViewSensitivity,
				gameSettingsDefine.aimHorizontalViewSensitivity
			},
			{
				EFunction.AimVerticalViewSensitivity,
				gameSettingsDefine.aimVerticalViewSensitivity
			},
			{
				EFunction.CameraShakeStrength,
				gameSettingsDefine.cameraShakeStrength
			},
			{
				EFunction.MobileHorizontalViewSensitivity,
				gameSettingsDefine.mobileHorizontalViewSensitivity
			},
			{
				EFunction.MobileVerticalViewSensitivity,
				gameSettingsDefine.mobileVerticalViewSensitivity
			},
			{
				EFunction.MobileAimHorizontalViewSensitivity,
				gameSettingsDefine.mobileAimHorizontalViewSensitivity
			},
			{
				EFunction.MobileAimVerticalViewSensitivity,
				gameSettingsDefine.mobileAimVerticalViewSensitivity
			},
			{
				EFunction.CommonSpringArmLength,
				gameSettingsDefine.commonSpringArmLength
			},
			{
				EFunction.FightSpringArmLength,
				gameSettingsDefine.fightSpringArmLength
			},
			{
				EFunction.ResetFocusEnable,
				gameSettingsDefine.resetFocusEnable
			},
			{
				EFunction.IsSidestepCameraEnable,
				gameSettingsDefine.isSidestepCameraEnable
			},
			{
				EFunction.IsSoftLockCameraEnable,
				gameSettingsDefine.isSoftLockCameraEnable
			},
			{
				EFunction.JoystickShakeStrength,
				gameSettingsDefine.joystickShakeStrength
			},
			{
				EFunction.JoystickShakeType,
				gameSettingsDefine.joystickShakeType
			},
			{
				EFunction.GamepadSpeakerSwitch,
				gameSettingsDefine.gamepadSpeakerSwitch
			},
			{
				EFunction.GamepadSpeakerVolume,
				gameSettingsDefine.gamepadSpeakerVolume
			},
			{
				EFunction.WalkOrRunRate,
				gameSettingsDefine.walkOrRunRate
			},
			{
				EFunction.LogUpload,
				gameSettingsDefine.logUploadSetting
			},
			{
				EFunction.JoystickMode,
				gameSettingsDefine.joystickMode
			},
			{
				EFunction.MobileButtonCustom,
				gameSettingsDefine.mobileButtonCustom
			},
			{
				EFunction.SkillButtonMode,
				gameSettingsDefine.skillButtonMode
			},
			{
				EFunction.CdKey,
				gameSettingsDefine.cdKey
			},
			{
				EFunction.UserCenterDomestic,
				gameSettingsDefine.userCenterDomestic
			},
			{
				EFunction.TermsOfUseDomestic,
				gameSettingsDefine.termsOfUseDomestic
			},
			{
				EFunction.PrivacyPolicyDomestic,
				gameSettingsDefine.privacyPolicyDomestic
			},
			{
				EFunction.ChildrenPrivacy,
				gameSettingsDefine.childrenPrivacy
			},
			{
				EFunction.ThirdPartyInfo,
				gameSettingsDefine.thirdPartyInfo
			},
			{
				EFunction.TermsOfUseOverSeas,
				gameSettingsDefine.termsOfUseOverSeas
			},
			{
				EFunction.PrivacyPolicyOverSeas,
				gameSettingsDefine.privacyPolicyOverSeas
			},
			{
				EFunction.PrivacyPolicySetting,
				gameSettingsDefine.privacyPolicySetting
			},
			{
				EFunction.License,
				gameSettingsDefine.licenseSetting
			},
			{
				EFunction.UserCenterOverseas,
				gameSettingsDefine.userCenterOverseas
			},
			{
				EFunction.PushMode,
				gameSettingsDefine.pushMode
			},
			{
				EFunction.AimAssist,
				gameSettingsDefine.aimAssist
			},
			{
				EFunction.KeyboardLockEnemyMode,
				gameSettingsDefine.keyboardLockEnemyMode
			},
			{
				EFunction.HorizontalViewRevert,
				gameSettingsDefine.horizontalViewRevert
			},
			{
				EFunction.VerticalViewRevert,
				gameSettingsDefine.verticalViewRevert
			},
			{
				EFunction.SkillLockEnemyMode,
				gameSettingsDefine.skillLockEnemyMode
			},
			{
				EFunction.GamepadLockEnemyMode,
				gameSettingsDefine.gamepadLockEnemyMode
			},
			{
				EFunction.EnemyHitDisplayMode,
				gameSettingsDefine.enemyHitDisplayMode
			},
			{
				EFunction.PlayStationOnly,
				gameSettingsDefine.playStationOnly
			},
			{
				EFunction.MobileGamepadMode,
				gameSettingsDefine.mobileGamepadMode
			},
			{
				EFunction.AutoAdjustImageQuality,
				gameSettingsDefine.autoAdjustImageQuality
			},
			{
				EFunction.ShowDamage,
				gameSettingsDefine.showDamage
			},
			{
				EFunction.DynamicBones,
				gameSettingsDefine.dynamicBones
			},
			{
				EFunction.UIPureMode,
				gameSettingsDefine.uiPureMode
			},
			{
				EFunction.FlyControlMode,
				gameSettingsDefine.flyControlMode
			},
			{
				EFunction.MechaFlyDefaultControlMode,
				gameSettingsDefine.mechaFlyDefaultControlMode
			},
			{
				EFunction.MechaFlySprintToggle,
				gameSettingsDefine.mechaFlySprintToggle
			},
			{
				EFunction.MechaFlyVerticalInputRevert,
				gameSettingsDefine.mechaFlyVerticalInputRevert
			},
			{
				EFunction.DOLBYATOMS,
				gameSettingsDefine.dolbyAtmos
			},
			{
				EFunction.FlowAdaptation,
				gameSettingsDefine.flowAdaptation
			},
			{
				EFunction.RayTracing,
				gameSettingsDefine.rayTracing
			},
			{
				EFunction.RayTracedReflection,
				gameSettingsDefine.rayTracedReflection
			},
			{
				EFunction.RayTracedGI,
				gameSettingsDefine.rayTracedGI
			},
			{
				EFunction.RayTracedShadow,
				gameSettingsDefine.rayTracedShadow
			},
			{
				EFunction.TeammateFx,
				gameSettingsDefine.teammateFx
			},
			{
				EFunction.Saturation,
				gameSettingsDefine.saturation
			},
			{
				EFunction.Contrast,
				gameSettingsDefine.contrast
			},
			{
				EFunction.Filter,
				gameSettingsDefine.filter
			},
			{
				EFunction.SkinDamageMode,
				gameSettingsDefine.skinDamageMode
			},
			{
				EFunction.AdrenoFME,
				gameSettingsDefine.adrenoFME
			},
			{
				EFunction.BasicGraphicSetting,
				gameSettingsDefine.basicGraphicSetting
			},
			{
				EFunction.Vulkan,
				gameSettingsDefine.vulkan
			},
			{
				EFunction.ResDownLoad,
				gameSettingsDefine.resDownLoad
			},
			{
				EFunction.ResClear,
				gameSettingsDefine.resClear
			},
			{
				EFunction.AutoRun,
				gameSettingsDefine.autoRun
			},
			{
				EFunction.AutoSprint,
				gameSettingsDefine.autoSprint
			},
			{
				EFunction.ShowOtherName,
				gameSettingsDefine.showOtherName
			},
			{
				EFunction.WaterInteract,
				gameSettingsDefine.waterInteract
			},
			{
				EFunction.VegetationDither,
				gameSettingsDefine.vegetationDither
			},
			{
				EFunction.VegetationDensity,
				gameSettingsDefine.vegetationDensity
			},
			{
				EFunction.ImageDisplayMode,
				gameSettingsDefine.imageDisplayMode
			},
			{
				EFunction.EyeProtection,
				gameSettingsDefine.eyeProtection
			},
			{
				EFunction.EyeProtectionMode,
				gameSettingsDefine.eyeProtectionMode
			},
			{
				EFunction.EyeProtectionTemp,
				gameSettingsDefine.eyeProtectionTemp
			},
			{
				EFunction.EyeProtectionStrength,
				gameSettingsDefine.eyeProtectionStrength
			},
			{
				EFunction.EyeProtectionBrightness,
				gameSettingsDefine.eyeProtectionBrightness
			},
			{
				EFunction.EyeProtectionTexture,
				gameSettingsDefine.eyeProtectionTexture
			},
			{
				EFunction.VersionCheck,
				gameSettingsDefine.versionCheck
			},
			{
				EFunction.AutoExposure,
				gameSettingsDefine.autoExposure
			},
			{
				EFunction.HarmonySuperResolution,
				gameSettingsDefine.harmonySuperResolution
			},
			{
				EFunction.HarmonyRayTracingBoost,
				gameSettingsDefine.harmonyRayTracingBoost
			},
			{
				EFunction.HarmonyRayTracingBoostAdvanced,
				gameSettingsDefine.harmonyRayTracingBoostAdvanced
			},
			{
				EFunction.AdjustiveGamePadTrigger,
				gameSettingsDefine.adjustiveGamePadTrigger
			},
			{
				EFunction.GamepadLeftStickDeadZone,
				gameSettingsDefine.gamepadLeftStickDeadZone
			},
			{
				EFunction.GamepadRightStickDeadZone,
				gameSettingsDefine.gamepadRightStickDeadZone
			},
			{
				EFunction.GamepadLeftTriggerDeadZone,
				gameSettingsDefine.gamepadLeftTriggerDeadZone
			},
			{
				EFunction.GamepadRightTriggerDeadZone,
				gameSettingsDefine.gamepadRightTriggerDeadZone
			},
			{
				EFunction.MotorAutoLongPressSpeedUp,
				gameSettingsDefine.motorAccleratePressType
			},
			{
				EFunction.MotorAutoAcceleratorSettingEnable,
				gameSettingsDefine.motorAutoAcceleratorSettingEnable
			},
			{
				EFunction.MotorDriftAcceleratorSettingEnable,
				gameSettingsDefine.motorDriftAcceleratorSettingEnable
			},
			{
				EFunction.MotorDriftModel,
				gameSettingsDefine.motorDriftModel
			},
			{
				EFunction.MotorHudVisible,
				gameSettingsDefine.motorHudVisible
			},
			{
				EFunction.SubTitleOption,
				gameSettingsDefine.subTitleOption
			},
			{
				EFunction.MotorIsDynamicJoystick,
				gameSettingsDefine.motorTouchFixedPosition
			},
			{
				EFunction.MotorMobileButtonCustom,
				gameSettingsDefine.motorMobileButtonCustom
			},
			{
				EFunction.MechaMobileButtonCustom,
				gameSettingsDefine.mechaMobileButtonCustom
			},
			{
				EFunction.MotorMobileButtonLayout,
				gameSettingsDefine.motorMobileButtonLayout
			},
			{
				EFunction.DeviceInfo,
				gameSettingsDefine.deviceInfo
			},
			{
				EFunction.UiBrightness,
				gameSettingsDefine.uiBrightness
			},
			{
				EFunction.PeakBrightness,
				gameSettingsDefine.peakBrightness
			},
			{
				EFunction.LOADINGRANGESCALELEVEL,
				gameSettingsDefine.loadingRangeScaleLevel
			},
			{
				EFunction.MotorFlyControlMode,
				gameSettingsDefine.motorFlyControlMode
			},
			{
				EFunction.AnisoLevel,
				gameSettingsDefine.anisoLevel
			},
			{
				EFunction.XboxOnly,
				gameSettingsDefine.xboxOnly
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		gameSettingsInitSourceTypePriority = null;
		function2GameSettings = null;
	}
}
