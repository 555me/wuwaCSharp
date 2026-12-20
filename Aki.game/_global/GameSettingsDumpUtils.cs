using System;
using System.Collections.Generic;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Render;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Util;
using UnrealEngine;

public class GameSettingsDumpUtils : Singleton
{
	private static GameSettingsDumpUtils? _instance;

	public static GameSettingsDumpUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameSettingsDumpUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private static string DumpConsoleVarNumber(string command)
	{
		float consoleVariableFloatValue = UKismetSystemLibrary.GetConsoleVariableFloatValue(command);
		return $"{command}: {consoleVariableFloatValue}\n";
	}

	public string DumpVolume(string volumeTag)
	{
		float value = 0f;
		AudioController.Instance.GetRTPCValue(ref value, volumeTag, (UAkRtpc)null, (AActor)null, 0);
		return $"{volumeTag}: {value}\n";
	}

	public string DumpImageQuality()
	{
		return DumpConsoleVarNumber("sg.KuroRenderQuality") + DumpConsoleVarNumber("r.Kuro.GlobalLightQuality");
	}

	public string DumpDisplayMode()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		TEnumAsByte<EWindowMode> fullscreenMode = UGameUserSettings.GetGameUserSettings().GetFullscreenMode();
		return $"GetFullscreenMode: {fullscreenMode}";
	}

	public string DumpResourceStandard()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		ETier localResourceQualityTier = HotFixManager.LocalResourceQualityTier;
		string localResourceQualityTierLabel = HotFixManager.GetLocalResourceQualityTierLabel();
		return $"ResourceStandard tier: {localResourceQualityTier}, label: {localResourceQualityTierLabel ?? "none"}";
	}

	public string DumpResolution()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		FIntPoint screenResolution = UGameUserSettings.GetGameUserSettings().GetScreenResolution();
		return $"GetScreenResolution: {screenResolution.X}, {screenResolution.Y}";
	}

	public string DumpBrightness()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Concat("" + DumpConsoleVarNumber("r.TonemapperGamma"), DumpConsoleVarNumber("r.LUT.Regenerate"));
		float scalarParameterValue = UKismetMaterialLibrary.GetScalarParameterValue((UObject)(object)GlobalData.World, RenderDataManager.Instance.GetUiShowBrightnessMaterialParameterCollection(), RenderConfig.UIShowBrightness);
		return text + $"GetScalarParameterValue_UIShowBrightness: {scalarParameterValue}\n";
	}

	public string DumpHighestFps()
	{
		float frameRateLimit = UGameUserSettings.GetGameUserSettings().GetFrameRateLimit();
		return $"GetFrameRateLimit: {frameRateLimit}";
	}

	public string DumpShadowQuality()
	{
		return DumpConsoleVarNumber("sg.ShadowQuality");
	}

	public string DumpNiagaraQuality()
	{
		return DumpConsoleVarNumber("fx.Niagara.QualityLevel") + DumpConsoleVarNumber("r.DisableDistortion");
	}

	public string DumpImageDetail()
	{
		return string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("" + DumpConsoleVarNumber("r.Kuro.ToonOutlineDrawDistancePc"), DumpConsoleVarNumber("r.Streaming.ForceKuroRuntimeLODBias")), DumpConsoleVarNumber("r.Kuro.ToonOutlineDrawDistanceMobile")), DumpConsoleVarNumber("foliage.DensityType")), DumpConsoleVarNumber("r.Mobile.SceneObjMobileSSR")), DumpConsoleVarNumber("r.Mobile.TreeRimLight")), DumpConsoleVarNumber("r.Kuro.AutoExposure")), DumpConsoleVarNumber("r.Streaming.ForceKuroRuntimeLODBias"));
	}

	public string DumpAntiAliasing()
	{
		return DumpConsoleVarNumber("r.DefaultFeature.AntiAliasing");
	}

	public string DumpSceneAo()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		string text = string.Concat("" + DumpConsoleVarNumber("r.AmbientOcclusionLevels"), DumpConsoleVarNumber("r.Mobile.SSAO"));
		float scalarParameterValue = UKismetMaterialLibrary.GetScalarParameterValue((UObject)(object)GlobalData.World, RenderDataManager.Instance.GetGlobalShaderParameters(), new FName("EnableMobileScreenAO"));
		string text2 = text + $"GetScalarParameterValue_EnableMobileScreenAO: {scalarParameterValue}\n";
		scalarParameterValue = UKismetMaterialLibrary.GetScalarParameterValue((UObject)(object)GlobalData.World, RenderDataManager.Instance.GetGlobalShaderParameters(), RenderConfig.GlobalGrassAO);
		return text2 + $"GetScalarParameterValue_GlobalGrassAO: {scalarParameterValue}\n";
	}

	public string DumpNpcDensity()
	{
		return $"CreatureController.CurrentCreatureDensityLevelExternal: {CreatureController.Instance.CurrentCreatureDensityLevelExternal}\n";
	}

	public string DumpNvidiaDlss()
	{
		return string.Concat(string.Concat(string.Concat(string.Concat("" + DumpConsoleVarNumber("r.NGX.DLSS.Enable"), DumpConsoleVarNumber("r.TemporalAASamples")), DumpConsoleVarNumber("r.TemporalAAFilterSize")), DumpConsoleVarNumber("r.FidelityFX.FSR.SecondaryUpscale")), $"GameSettingsDeviceRender.IsEnableDLSSG: {GameSettingsDeviceRender.Instance.IsEnableDLSSG()}");
	}

	public string DumpNvidiaDlssFg()
	{
		return $"GameSettingsDeviceRender.IsEnableDLSSG: {GameSettingsDeviceRender.Instance.IsEnableDLSSG()}";
	}

	public string DumpNvidiaDlssQuality()
	{
		return string.Concat("" + DumpConsoleVarNumber("r.NGX.DLSS.Quality.Auto"), DumpConsoleVarNumber("r.NGX.DLSS.Quality"));
	}

	public string DumpNvidiaDlssSharpness()
	{
		if (!GameSettingsDeviceRender.IsDlssBlueprintModuleLoaded())
		{
			return "[DumpNvidiaDlssSharpness] DLSS plugin not loaded";
		}
		return $"SetDLSSSharpness: {UDLSSLibrary.GetDLSSSharpness()}";
	}

	public string DumpNvidiaReflex()
	{
		return "[DumpNvidiaReflex]can not get setting value in engine";
	}

	public string DumpHdr()
	{
		return "" + DumpConsoleVarNumber("r.HDR.EnableHDROutput");
	}

	public string DumpFsr()
	{
		return string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat("" + DumpConsoleVarNumber("r.TemporalAASamples"), DumpConsoleVarNumber("r.FidelityFX.FSR.PrimaryUpscale")), DumpConsoleVarNumber("r.ScreenPercentage")), DumpConsoleVarNumber("r.MipMapLODBias")), DumpConsoleVarNumber("r.TemporalAACurrentFrameWeight")), DumpConsoleVarNumber("r.TemporalAA.ClampTolerant")), DumpConsoleVarNumber("r.TemporalAA.SharpenLimitDepth")), DumpConsoleVarNumber("r.NGX.DLSS.Enable"));
	}

	public string DumpXess()
	{
		return DumpConsoleVarNumber("r.XeSS.Enabled");
	}

	public string DumpXessQuality()
	{
		return DumpConsoleVarNumber("r.XeSS.Enabled");
	}

	public string DumpXess2()
	{
		return DumpConsoleVarNumber("r.XeSS.Enabled");
	}

	public string DumpXess2Fg()
	{
		return DumpConsoleVarNumber("r.XeFG.Enabled");
	}

	public string DumpXess2Quality()
	{
		return DumpConsoleVarNumber("r.XeSS.Quality");
	}

	public string DumpFsr3()
	{
		return DumpConsoleVarNumber("r.FidelityFX.FSR3.Enabled");
	}

	public string DumpFsr3Fg()
	{
		return DumpConsoleVarNumber("r.FidelityFX.FI.Enabled");
	}

	public string DumpFsr3Quality()
	{
		return DumpConsoleVarNumber("r.FidelityFX.FSR3.QualityMode");
	}

	public string DumpPssr()
	{
		return DumpConsoleVarNumber("r.SIE.PSSR.Enable");
	}

	public string DumpMetalFxEnable()
	{
		return DumpConsoleVarNumber("r.MetalFxUpscale") + DumpConsoleVarNumber("r.TemporalAA.SharpenLimitDepth");
	}

	public string DumpIrx()
	{
		return "[DumpIrx]can not get setting value in engine";
	}

	public string DumpBloom()
	{
		return DumpConsoleVarNumber("r.Kuro.KuroBloomEnable");
	}

	public string DumpVolumeFog()
	{
		return DumpConsoleVarNumber("r.volumetricfog");
	}

	public string DumpVolumeLight()
	{
		return DumpConsoleVarNumber("r.lightShaftQuality") + DumpConsoleVarNumber("r.MobileLightShaft");
	}

	public string DumpMotionBlur()
	{
		return DumpConsoleVarNumber("r.MotionBlur.Amount");
	}

	public string DumpPcVsync()
	{
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		return $"IsVSyncEnabled: {gameUserSettings.IsVSyncEnabled()}";
	}

	public string DumpMobileResolution()
	{
		return string.Concat(string.Concat("" + DumpConsoleVarNumber("r.TemporalAA.SharpenLimitDepth"), DumpConsoleVarNumber("r.TemporalAA.Sharpness")), DumpConsoleVarNumber("r.ScreenPercentage"));
	}

	public string DumpTextLanguage()
	{
		return "LanguageSystem.PackageLanguage: " + LanguageSystem.Instance.PackageLanguage;
	}

	public string DumpVoiceLanguage()
	{
		return "LanguageSystem.PackageAudio: " + LanguageSystem.Instance.PackageAudio;
	}

	public string DumpHorizontalViewSensitivity()
	{
		return $"CameraBaseYawSensitivity: {CameraModel.Instance.MainModel.CameraBaseYawSensitivity}";
	}

	public string DumpVerticalViewSensitivity()
	{
		return $"CameraBasePitchSensitivity: {CameraModel.Instance.MainModel.CameraBasePitchSensitivity}";
	}

	public string DumpAimHorizontalViewSensitivity()
	{
		return $"CameraAimingYawSensitivity: {CameraModel.Instance.MainModel.CameraAimingYawSensitivity}";
	}

	public string DumpAimVerticalViewSensitivity()
	{
		return $"CameraAimingPitchSensitivity: {CameraModel.Instance.MainModel.CameraAimingPitchSensitivity}";
	}

	public string DumpCameraShakeStrength()
	{
		return $"ShakeModify: {CameraModel.Instance.MainModel.ShakeModify}";
	}

	public string DumpCommonSpringArmLength()
	{
		return $"CameraSettingNormalAdditionArmLength: {CameraModel.Instance.MainModel.CameraSettingNormalAdditionArmLength}";
	}

	public string DumpFightSpringArmLength()
	{
		return $"CameraSettingFightAdditionArmLength: {CameraModel.Instance.MainModel.CameraSettingFightAdditionArmLength}";
	}

	public string DumpResetFocusEnable()
	{
		return $"IsEnableResetFocus: {CameraModel.Instance.MainModel.IsEnableResetFocus}";
	}

	public string DumpIsSidestepCameraEnable()
	{
		return $"IsEnableSidestepCamera: {CameraModel.Instance.MainModel.IsEnableSidestepCamera}";
	}

	public string DumpIsSoftLockCameraEnable()
	{
		return $"IsEnableSoftLockCameraExternal: {CameraModel.Instance.MainModel.IsEnableSoftLockCameraExternal}";
	}

	public string DumpWalkOrRunRate()
	{
		return $"GetWalkOrRunRate: {RoleGaitStatic.GetWalkOrRunRate()}";
	}

	public string DumpJoystickMode()
	{
		return $"GetIsDynamicJoystick: {BattleUiModel.Instance.GetIsDynamicJoystick()}";
	}

	public string DumpSkillButtonMode()
	{
		return $"GetIsAutoSwitchSkillButtonMode: {BattleUiModel.Instance.GetIsAutoSwitchSkillButtonMode()}";
	}

	public string DumpAimAssist()
	{
		return $"GetAimAssistEnable: {CameraModel.Instance.MainModel.GetAimAssistEnable()}";
	}

	public string DumpKeyboardLockEnemyMode()
	{
		return $"DumpKeyboardLockEnemyMode: {FormationDataModel.Instance.KeyboardLockEnemyMode}";
	}

	public string DumpGamepadLockEnemyMode()
	{
		return $"DumpGamepadLockEnemyMode: {FormationDataModel.Instance.GamepadLockEnemyMode}";
	}

	public string DumpEnemyHitDisplayMode()
	{
		return $"OpenHitMaterial: {BulletModel.Instance.OpenHitMaterial}";
	}

	public string DumpAutoAdjustImageQuality()
	{
		return DumpConsoleVarNumber("r.Kuro.AutoCoolUIEnable");
	}

	public string DumpShowDamage()
	{
		return $"GetDamageViewVisible: {DamageUiManager.Instance.GetDamageViewVisible()}";
	}

	public string DumpDynamicBones()
	{
		return $"KuroLodMask: {CreatureModel.Instance.KuroLodMask}";
	}

	public string DumpRayTracing()
	{
		return DumpConsoleVarNumber("sg.RayTracingQuality");
	}

	public string DumpRayTracedReflection()
	{
		return DumpConsoleVarNumber("r.Lumen.Reflections.Allow");
	}

	public string DumpRayTracedGI()
	{
		return DumpConsoleVarNumber("r.Lumen.DiffuseIndirect.Allow");
	}

	public string DumpTeammateFx()
	{
		return $"EffectEnvironment.DisableOtherEffect: {EffectEnvironment.Instance.DisableOtherEffect}";
	}

	public string DumpSaturation()
	{
		return DumpConsoleVarNumber("r.Client.Saturation");
	}

	public string DumpContrast()
	{
		return DumpConsoleVarNumber("r.Client.Contrast");
	}

	public string DumpFilter()
	{
		int global = LocalStorage.GetGlobal(ELocalStorageGlobalKey.FilterSettingId, 0);
		Dictionary<int, float[]> global2 = LocalStorage.GetGlobal<Dictionary<int, float[]>>(ELocalStorageGlobalKey.FilterSettingValues);
		if (global2 == null || !global2.TryGetValue(global, out var value) || value == null)
		{
			return "滤镜数据不完整，或者尚未初始化";
		}
		return $"滤镜数据：Id：{global}, x: {value[0]}, y: {value[1]}, intensity: {value[2]}";
	}

	public string DumpImageDisplayMode()
	{
		return DumpConsoleVarNumber("r.Kuro.ImageDisplayMode");
	}

	public string DumpEyeProtection()
	{
		return "";
	}

	public string DumpEyeProtectionMode()
	{
		return DumpConsoleVarNumber("r.Kuro.EyeProtectionMode");
	}

	public string DumpEyeProtectionTemp()
	{
		return DumpConsoleVarNumber("r.Kuro.EyeProtectionTemp");
	}

	public string DumpEyeProtectionStrength()
	{
		return DumpConsoleVarNumber("r.Kuro.EyeProtectionStrength");
	}

	public string DumpEyeProtectionBrightness()
	{
		return DumpConsoleVarNumber("r.Kuro.EyeProtectionBrightness");
	}

	public string DumpEyeProtectionTexture()
	{
		return DumpConsoleVarNumber("r.Kuro.EyeProtectionTexture");
	}

	public string DumpSkinDamageMode()
	{
		return $"CharacterSkinDamageComponent.EnableSkinDamage: {CharacterSkinDamageComponent.EnableSkinDamage}";
	}

	public string DumpAdrenoFME()
	{
		return DumpConsoleVarNumber("r.FEstimation.Option");
	}

	public string DumpAutoRun()
	{
		return $"AutoMovingSettingEnable: {BattleUiModel.Instance?.FormationData?.AutoMovingSettingEnable}";
	}

	public string DumpAutoSprint()
	{
		return $"AutoSprintSettingEnable: {BattleUiModel.Instance?.FormationData?.AutoSprintSettingEnable}";
	}

	public string DumpVulkan()
	{
		return string.Concat(string.Concat(string.Concat("" + DumpConsoleVarNumber("r.Android.VulkanSetting"), DumpConsoleVarNumber("r.Android.DefaultVulkanSetting")), DumpConsoleVarNumber("r.Android.DisableVulkanSupport")), DumpConsoleVarNumber("r.Mobile.FlushSceneColorRendering"));
	}

	public string DumpWaterInteract()
	{
		return $"SceneBattleInteractModel.Open: {SceneBattleInteractModel.Instance.Open}";
	}

	public string DumpVegetationDither()
	{
		return "";
	}

	public string DumpVegetationDensity()
	{
		return "";
	}

	public string DumpAutoExposure()
	{
		return DumpConsoleVarNumber("r.Kuro.AutoExposurePlayerCustom");
	}

	public string DumpLoadingRangeScaleLevel()
	{
		return DumpConsoleVarNumber("r.Kuro.Foliage.GrassCullDistanceMax") + "; " + DumpConsoleVarNumber("r.Kuro.Foliage.Grass3_0CullDistanceMax") + "; " + DumpConsoleVarNumber("r.Kuro.Foliage.FarCullDistanceMin") + "; " + DumpConsoleVarNumber("r.Kuro.Foliage.FarCullDistanceMax") + "; " + DumpConsoleVarNumber("r.Kuro.Foliage.MobileGrassCullDistanceMax") + "; " + DumpConsoleVarNumber("r.Kuro.Foliage.MobileGrass3_0CullDistanceMax") + "; " + DumpConsoleVarNumber("r.Kuro.Foliage.MobileFarCullDistanceMin") + "; " + DumpConsoleVarNumber("r.Kuro.Foliage.MobileFarCullDistanceMax") + "; " + DumpConsoleVarNumber("wp.Runtime.LoadingRangeScale") + "; " + DumpConsoleVarNumber("wp.Runtime.PlannedLoadingRangeScale") + "; " + DumpConsoleVarNumber("foliage.LODDistanceScale");
	}

	public string DumpHarmonySuperResolution()
	{
		return DumpConsoleVarNumber("r.Kuro.HarmonySuperResolution");
	}

	public string DumpHarmonyRayTracingBoost()
	{
		return DumpConsoleVarNumber("r.Kuro.HarmonyRayTracingBoost");
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		GameSettingsDumpUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static GameSettingsDumpUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
