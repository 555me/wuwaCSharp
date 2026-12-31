using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Util;
using UnrealEngine;

public class GameSettingsManager : Singleton
{
	private readonly Dictionary<EFunction, GameSettingsInitValueSource> ValidInitValueSourceCache = new Dictionary<EFunction, GameSettingsInitValueSource>();

	public bool IsGameSettingsAppliedOnOpenLoading;

	private Dictionary<EFunction, MenuConfig>? ValidApplyConfigMapInternal;

	private static GameSettingsManager? _instance;

	public Dictionary<EFunction, MenuConfig> ValidApplyConfigMap
	{
		get
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			if (ValidApplyConfigMapInternal == null)
			{
				ValidApplyConfigMapInternal = new Dictionary<EFunction, MenuConfig>();
				IReadOnlyList<MenuConfig> menuBaseConfig = MenuBaseConfig.Instance.GetMenuBaseConfig();
				if (menuBaseConfig == null)
				{
					return ValidApplyConfigMapInternal;
				}
				foreach (MenuConfig item in menuBaseConfig)
				{
					MenuConfig current = item;
					if (CheckConfigValidByCheckList(current).Item1)
					{
						if (!IsButtonSetting(current) && !Enum.IsDefined(typeof(EFunction), current.FunctionId))
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("cfg id", current.Id);
							buffer[1] = ("cfg FunctionId", current.FunctionId);
							instance.Error((ELogModule)250, (ELogAuthor)65, "存在未注册在EFunction中的功能（非按键），视作该功能不存在", (ReadOnlySpan<(string, object)>)buffer);
						}
						else if (ValidApplyConfigMapInternal.ContainsKey((EFunction)current.FunctionId))
						{
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
							buffer2[0] = ("出现冲突的functionId", current.FunctionId);
							ref(string, object) reference = ref buffer2[1];
							MenuConfig val = ValidApplyConfigMapInternal[(EFunction)current.FunctionId];
							reference = ("已保存的设置id", val.Id);
							buffer2[2] = ("发生冲突的设置id", current.Id);
							instance2.Error((ELogModule)250, (ELogAuthor)65, "可应用的选项出现冲突，请认真检查配置【CheckList】", (ReadOnlySpan<(string, object)>)buffer2);
						}
						else
						{
							ValidApplyConfigMapInternal[(EFunction)current.FunctionId] = current;
						}
					}
				}
			}
			return ValidApplyConfigMapInternal;
		}
	}

	public static GameSettingsManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameSettingsManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public (bool, string) CheckConfigValidByCheckList(MenuConfig cfg)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		var (flag, text) = CheckPlatform(cfg);
		if (!flag)
		{
			return (false, "CheckPlatform:" + text);
		}
		var (flag2, text2) = CheckDeviceVendor(cfg.FunctionId);
		if (!flag2)
		{
			return (false, "CheckDeviceVendor:" + text2);
		}
		var (flag3, text3) = CheckDeviceExtraConditions(cfg);
		if (!flag3)
		{
			return (false, "CheckDeviceExtra:" + text3);
		}
		return (true, "NONE");
	}

	public bool CanUnlockImageQualityForTesting()
	{
		return false;
	}

	public bool IsImageQualityUnlockedForTesting()
	{
		return false;
	}

	public bool IsShowMobileVeryHighOption()
	{
		if (GameSettingsDeviceRender.Instance.DeviceType != EGameDeviceType.ANDROID_VERY_HIGH)
		{
			return GameSettingsDeviceRender.Instance.DeviceType == EGameDeviceType.IOS_VERY_HIGH;
		}
		return true;
	}

	public bool IsShowPcVeryHighOption()
	{
		if (GameSettingsDeviceRender.Instance.IsNvidiaLaptopGPU())
		{
			if (GameSettingsDeviceRender.Instance.DeviceType == EGameDeviceType.PC_HIGH)
			{
				return true;
			}
		}
		else if (GameSettingsDeviceRender.Instance.DeviceType == EGameDeviceType.PC_VERY_HIGH)
		{
			return true;
		}
		return false;
	}

	public bool IsShowVeryHighOption()
	{
		if (Info.Instance.IsPcPlatform())
		{
			return IsShowPcVeryHighOption();
		}
		if (Info.Instance.IsMobilePlatform())
		{
			return IsShowMobileVeryHighOption();
		}
		return false;
	}

	public bool IsShowPcHighestOption()
	{
		if (!GameSettingsDeviceRender.Instance.IsFrameRate120DeviceForAllDevice())
		{
			return false;
		}
		if (GameSettingsDeviceRender.Instance.IsNvidiaLaptopGPU())
		{
			if (GameSettingsDeviceRender.Instance.DeviceType == EGameDeviceType.PC_VERY_HIGH)
			{
				return true;
			}
		}
		else if (GameSettingsDeviceRender.Instance.DeviceType == EGameDeviceType.PC_HIGHEST)
		{
			return true;
		}
		if (GameSettingsDeviceRender.Instance.IsNvidia5060AndAbove())
		{
			return true;
		}
		return false;
	}

	public bool IsPcHighestDevice()
	{
		if (GameSettingsDeviceRender.Instance.DeviceType == EGameDeviceType.PC_HIGHEST)
		{
			return GameSettingsDeviceRender.Instance.IsFrameRate120DeviceForAllDevice();
		}
		return false;
	}

	private ETier GetResourceQualityTierForSettings()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return HotFixManager.LocalResourceQualityTier;
	}

	public EGameQualitySettingLevel? GetMaxQualityLevelByResourceTier()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		if (IsImageQualityUnlockedForTesting() || !HotFixManager.IsTierEnabled())
		{
			return null;
		}
		ETier resourceQualityTierForSettings = GetResourceQualityTierForSettings();
		if (Info.Instance.IsPcPlatform())
		{
			return (resourceQualityTierForSettings - 1) switch
			{
				0 => (EGameQualitySettingLevel?)EGameQualitySettingLevel.Middle, 
				1 => EGameQualitySettingLevel.VeryHigh, 
				2 => EGameQualitySettingLevel.Highest, 
				_ => null, 
			};
		}
		if (Info.Instance.IsMobilePlatform())
		{
			if ((int)resourceQualityTierForSettings != 1)
			{
				if ((int)resourceQualityTierForSettings == 2)
				{
					return EGameQualitySettingLevel.VeryHigh;
				}
				return null;
			}
			return EGameQualitySettingLevel.Middle;
		}
		return null;
	}

	public EGameQualitySettingLevel ClampQualityByResourceTier(EGameQualitySettingLevel quality)
	{
		EGameQualitySettingLevel? maxQualityLevelByResourceTier = GetMaxQualityLevelByResourceTier();
		if (!maxQualityLevelByResourceTier.HasValue || quality <= maxQualityLevelByResourceTier.Value)
		{
			return quality;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("quality", quality);
		buffer[1] = ("cap", maxQualityLevelByResourceTier.Value);
		instance.Info((ELogModule)250, (ELogAuthor)5, "[画质预设刷新] 推荐画质超过资源档位上限，夹降", (ReadOnlySpan<(string, object)>)buffer);
		return maxQualityLevelByResourceTier.Value;
	}

	public int? GetMaxImageDetailByResourceTier()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Invalid comparison between Unknown and I4
		if (IsImageQualityUnlockedForTesting() || !HotFixManager.IsTierEnabled())
		{
			return null;
		}
		ETier resourceQualityTierForSettings = GetResourceQualityTierForSettings();
		if (Info.Instance.IsPcPlatform())
		{
			return (resourceQualityTierForSettings - 1) switch
			{
				0 => (int?)1, 
				1 => 2, 
				2 => null, 
				_ => null, 
			};
		}
		if (Info.Instance.IsMobilePlatform())
		{
			if ((int)resourceQualityTierForSettings != 1)
			{
				if ((int)resourceQualityTierForSettings == 2)
				{
					return null;
				}
				return null;
			}
			return 1;
		}
		return null;
	}

	private void ClampImageDetailByResourceTier(EGameSettingsInitSourceType sourceType)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		int? maxImageDetailByResourceTier = GetMaxImageDetailByResourceTier();
		if (!maxImageDetailByResourceTier.HasValue)
		{
			return;
		}
		GameSettingsInitValueSource valueOrDefault = ValidInitValueSourceCache.GetValueOrDefault(EFunction.IMAGEDETAIL);
		if (valueOrDefault == null)
		{
			return;
		}
		Nullable cachedValueBySourceType = valueOrDefault.GetCachedValueBySourceType(sourceType);
		if (cachedValueBySourceType.HasValue)
		{
			int num = OneOfToInt(cachedValueBySourceType.Value);
			if (num > maxImageDetailByResourceTier.Value)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("cached", num);
				buffer[1] = ("cap", maxImageDetailByResourceTier.Value);
				instance.Info((ELogModule)250, (ELogAuthor)5, "[画面细节] 推荐画质联动的画面细节超过资源档位上限，夹降", (ReadOnlySpan<(string, object)>)buffer);
				valueOrDefault.RefreshCacheValue(OneOf<int, float, double>.op_Implicit(maxImageDetailByResourceTier.Value), sourceType);
			}
		}
	}

	private (bool, string) CheckDeviceExtraConditions(MenuConfig cfg)
	{
		return cfg.Device switch
		{
			"isShowHighest" => (IsShowPcHighestOption(), "isShowHighest"), 
			"isShowVeryHigh" => (!IsShowPcHighestOption() && IsShowVeryHighOption(), "isShowVeryHigh"), 
			"isBelowVeryHigh" => (!IsShowPcHighestOption() && !IsShowVeryHighOption(), "isBelowVeryHigh"), 
			"isNotAndroidVeryHigh" => (!Info.Instance.IsAndroidPlatform() || !GameSettingsDeviceRender.Instance.IsAndroidHighestResolutionDevice(), "isNotAndroidVeryHigh"), 
			"isAndroidVeryHigh" => (Info.Instance.IsAndroidPlatform() && GameSettingsDeviceRender.Instance.IsAndroidHighestResolutionDevice(), "isAndroidVeryHigh"), 
			"isLowMemory" => (UKuroStaticLibrary.IsLowMemoryDevice(), "isLowMemory"), 
			"isNotLowMemory" => (!UKuroStaticLibrary.IsLowMemoryDevice(), "isNotLowMemory"), 
			"isNot120Frame" => (!GameSettingsDeviceRender.Instance.IsFrameRate120DeviceForAllDevice(), "isNot120Frame"), 
			"is120Frame" => (GameSettingsDeviceRender.Instance.IsFrameRate120DeviceForAllDevice(), "is120Frame"), 
			"isCloudGame" => (Platform.Instance.IsCloudGame(), "isCloudGame"), 
			"isNotCloudGame" => (!Platform.Instance.IsCloudGame(), "isNotCloudGame"), 
			"isNotColudGameNotOpenHarmony" => (!Platform.Instance.IsCloudGame() && !Platform.Instance.IsOpenHarmonyPlatform(), "isNotColudGameAndOpenHarmony"), 
			"isOpenHarmony" => (Platform.Instance.IsOpenHarmonyPlatform(), "isOpenHarmony"), 
			"isNotOpenHarmony" => (!Platform.Instance.IsOpenHarmonyPlatform(), "isNotOpenHarmony"), 
			"isAutoAdjustImageQuality" => (Platform.Instance.IsPcPlatform() || Platform.Instance.IsAndroidPlatform() || Platform.Instance.IsOpenHarmonyPlatform(), "isAutoAdjustImageQuality"), 
			"isMac" => (Info.Instance.IsMacPlatform(), "isMac"), 
			"isNotMac" => (!Info.Instance.IsMacPlatform(), "isNotMac"), 
			"isNotMobile" => (!Info.Instance.IsMobilePlatform(), "isNotMobile"), 
			"isMetalSupport" => (GameSettingsDeviceRender.Instance.IsMetalFxDevice(), "isMetalSupport"), 
			"isRedMagicLow" => (GameSettingsDeviceRender.Instance.IsRedMagicLow(), "isRedMagicLow"), 
			"isRedMagicHigh" => (GameSettingsDeviceRender.Instance.IsRedMagicHigh(), "isRedMagicHigh"), 
			"isNotRedMagic" => (!GameSettingsDeviceRender.Instance.IsRedMagic(), "isNotRedMagic"), 
			"isNotGrayscale" => (ResourceDiffUpdaterManager.Instance.IsGrayBoxHit(), "isNotGrayscale"), 
			"isNotClearPack" => (VideoResUpdate.Instance.IsVideoClearGrayBoxHit(), "isNotClearPack"), 
			"is50Series" => (GameSettingsDeviceRender.Instance.IsRTX50(), "is50Series"), 
			"isNot50Series" => (!GameSettingsDeviceRender.Instance.IsRTX50(), "isNot50Series"), 
			"isWindows" => (Info.Instance.IsWindowsPlatform() && !Platform.Instance.IsCloudGame(), "isWindows"), 
			"isNotWindows" => (!Info.Instance.IsWindowsPlatform() || Platform.Instance.IsCloudGame(), "isNotWindows"), 
			"isEnergySavingFrameGen" => (GameSettingsDeviceRender.Instance.IsEnergySavingFrameInterpolationSupported(), "isEnergySavingFrameGen"), 
			"isNotEnergySavingFrameGen" => (!GameSettingsDeviceRender.Instance.IsEnergySavingFrameInterpolationSupported(), "isNotEnergySavingFrameGen"), 
			"isNotIOS" => (!Info.Instance.IsIosPlatform(), "isNotIOS"), 
			"WindowsAndMobile" => ((Info.Instance.IsWindowsPlatform() && !Platform.Instance.IsCloudGame()) || Info.Instance.IsMobilePlatform(), "WindowsAndMobile"), 
			"isSubPackageHigh" => (HotFixManager.IsTierEnabled() && HotFixManager.IsMobileHighEndDevice(), "isSubPackageHigh"), 
			"HarmonyOSSuperResolution" => (OpenHarmonySdkController.GetOrCreateInstance().CanUse() && GameSettingsDeviceRender.Instance.IsMaleoonSuperResolutionSupported(), "HarmonyOSSuperResolution"), 
			"HarmonyOSRayTracingNormal" => (OpenHarmonySdkController.GetOrCreateInstance().CanUse() && GameSettingsDeviceRender.Instance.IsMaleoonRayTracingNormalSupported(), "HarmonyOSRayTracingNormal"), 
			"HarmonyOSRayTracingSuper" => (OpenHarmonySdkController.GetOrCreateInstance().CanUse() && GameSettingsDeviceRender.Instance.IsMaleoonRayTracingSuperSupported(), "HarmonyOSRayTracingSuper"), 
			_ => (true, "DEFAULT"), 
		};
	}

	private (bool, string) CheckDeviceVendor(int functionId)
	{
		bool item = GameSettingsDeviceRender.Instance.IsDlssGpuDevice() && GameSettingsDeviceRender.Instance.IsDlssSupported();
		bool flag = GameSettingsDeviceRender.Instance.IsFsrDevice();
		bool item2 = GameSettingsDeviceRender.Instance.IsPWSDKDevice();
		bool flag2 = GameSettingsDeviceRender.Instance.IsDlss3GpuDevice() && GameSettingsDeviceRender.Instance.IsDlssSupported();
		bool item3 = GameSettingsDeviceRender.Instance.IsVulkanDevice();
		bool flag3 = GameSettingsDeviceRender.Instance.GetD3D12Type() > 0;
		bool item4 = false;
		bool flag4 = GameSettingsDeviceRender.Instance.IsXess2Supported();
		bool flag5 = GameSettingsDeviceRender.Instance.IsXeFGSupported();
		bool flag6 = UKuroFFXFSR3BlueprintLibrary.IsGlobalSwitchOn();
		bool flag7 = GameSettingsDeviceRender.Instance.IsFsr3Supported();
		bool flag8 = GameSettingsDeviceRender.Instance.IsFFXFISupported();
		bool flag9 = GameSettingsDeviceRender.Instance.IsFsr3FallbackToFsr();
		bool flag10 = GameSettingsDeviceRender.Instance.IsShowRayTracingSetting();
		bool flag11 = GetCurrentValueSafely(EFunction.RayTracing) > 0;
		bool item5 = UKuroRenderingRuntimeBPPluginBPLibrary.GetLumenGISupported() & flag10 & flag11;
		bool item6 = UKuroRenderingRuntimeBPPluginBPLibrary.GetLumenReflectionsSupported() & flag10 & flag11;
		bool item7 = UKuroRenderingRuntimeBPPluginBPLibrary.GetRayTracingShadowsSupported() & flag10 & flag11;
		bool item8 = UKismetRenderingLibrary.IsSupportedAFME();
		switch ((EFunction)functionId)
		{
		case EFunction.NVIDIADLSS:
			return (item, "EFunction.NVIDIADLSS");
		case EFunction.NVIDIADLSSFG:
			return (flag2 & flag3, "EFunction.NVIDIADLSSFG");
		case EFunction.NVIDIADLSSQUALITY:
			return (item, "EFunction.NVIDIADLSSQUALITY");
		case EFunction.NVIDIADLSSSHARPNESS:
			return (item, "EFunction.NVIDIADLSSSHARPNESS");
		case EFunction.NVIDIAREFLEX:
			return (item, "EFunction.NVIDIAREFLEX");
		case EFunction.FSR:
			return (flag | flag9, "EFunction.FSR");
		case EFunction.IRX:
			return (item2, "EFunction.IRX");
		case EFunction.METALFX:
			return (GameSettingsDeviceRender.Instance.IsMetalFxDevice(), "EFunction.METALFX");
		case EFunction.XESS:
			return (item4, "EFunction.XESS");
		case EFunction.XESS_QUALITY:
			return (item4, "EFunction.XESS_QUALITY");
		case EFunction.XESS2:
		case EFunction.XESS2_QUALITY:
			return (flag4, "EFunction.XESS2");
		case EFunction.XESS2_FG:
			return (flag4 & flag5, "EFunction.XESS2_FG");
		case EFunction.FSR3:
		case EFunction.FSR3_QUALITY:
			return (flag7 & flag3 & flag6, "EFunction.FSR3");
		case EFunction.FSR3_FG:
			return (flag8 & flag3 & flag6, "EFunction.FSR3_FG");
		case EFunction.SCENEAO:
			return (!Info.Instance.IsMobilePlatform() || GameSettingsDeviceRender.Instance.IsAndroidPlatformAOValid() || GameSettingsDeviceRender.Instance.IsIOSPlatformAOValid() || GameSettingsDeviceRender.Instance.IsOpenHarmonyPlatformAOValid(), "EFunction.SCENEAO");
		case EFunction.VOLUMEFOG:
			return (!Info.Instance.IsMacPlatform(), "EFunction.VOLUMEFOG");
		case EFunction.DOLBYATOMS:
			return (UKuroAudioStatics.IsDolbyAtmosGameSupported(), "EFunction.DOLBYATOMS");
		case EFunction.RayTracing:
			return (flag10, "EFunction.RayTracing");
		case EFunction.RayTracedGI:
			return (item5, "EFunction.RayTracedGI");
		case EFunction.RayTracedReflection:
			return (item6, "EFunction.RayTracedReflection");
		case EFunction.RayTracedShadow:
			return (item7, "EFunction.RayTracedShadow");
		case EFunction.AdrenoFME:
			return (item8, "EFunction.AdrenoFME");
		case EFunction.Vulkan:
			return (item3, "EFunction.Vulkan");
		default:
			return (true, "DEFAULT");
		}
	}

	private bool CheckConsoleHide(MenuConfig config)
	{
		if (config.FunctionId != 10)
		{
			return true;
		}
		if (config.Ps5Hide == 1 && Info.Instance.IsPs5Platform() && config.SpecifyHideConsolesLength <= 0)
		{
			return false;
		}
		if (config.XboxHide == 1 && Info.Instance.IsXSXPlatform() && config.SpecifyHideConsolesLength <= 0)
		{
			return false;
		}
		return true;
	}

	private (bool, string) CheckPlatform(MenuConfig menuCfg)
	{
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		return (EMenuConfigPlatform)menuCfg.Platform switch
		{
			EMenuConfigPlatform.PC_OR_PS => (Info.Instance.IsPcOrGamepadPlatform() && !Platform.Instance.IsCloudGame(), "EMenuConfigPlatform.PC_OR_PS"), 
			EMenuConfigPlatform.PC_OR_PS_EXCLUDE_XBOX_AND_MAC => (Info.Instance.IsPcOrGamepadPlatform() && !Platform.Instance.IsCloudGame() && !Info.Instance.IsMacPlatform() && (!Info.Instance.IsXboxPlatform() || Info.Instance.IsWinGDKPlatform()), "EMenuConfigPlatform.PC_OR_PS_EXCLUDE_XBOX_AND_MAC"), 
			EMenuConfigPlatform.MOBILE => (Info.Instance.IsMobilePlatform() || Info.Instance.IsOpenHarmonyPlatform() || Platform.Instance.IsCloudGame(), "EMenuConfigPlatform.MOBILE"), 
			EMenuConfigPlatform.ANDROID => (Info.Instance.IsAndroidPlatform() || Info.Instance.IsOpenHarmonyPlatform(), "EMenuConfigPlatform.ANDROID"), 
			EMenuConfigPlatform.IOS => (Info.Instance.IsIosPlatform(), "EMenuConfigPlatform.IOS"), 
			EMenuConfigPlatform.PlayStation => (Info.Instance.IsPs5Platform(), "EMenuConfigPlatform.PlayStation"), 
			EMenuConfigPlatform.PC_ONLY => (Info.Instance.IsPcPlatform(), "EMenuConfigPlatform.PC_ONLY"), 
			EMenuConfigPlatform.WinGDK_ONLY => (Info.Instance.IsWinGDKPlatform(), "EMenuConfigPlatform.WinGDK_ONLY"), 
			EMenuConfigPlatform.XBOX_ONLY => (Info.Instance.IsXboxPlatform(), "EMenuConfigPlatform.XBOX_ONLY"), 
			EMenuConfigPlatform.NORMAL => (CheckConsoleHide(menuCfg), "EMenuConfigPlatform.NORMAL"), 
			EMenuConfigPlatform.NONE => (true, "EMenuConfigPlatform.NONE"), 
			_ => (false, "DEFAULT"), 
		};
	}

	public bool IsButtonSetting(MenuConfig menuCfg)
	{
		if (menuCfg.Platform == 99)
		{
			return false;
		}
		if (menuCfg.MainType == 3 && menuCfg.Platform != 2 && menuCfg.FunctionId != 129)
		{
			return menuCfg.FunctionId != 134;
		}
		return false;
	}

	private void AssignCacheValueByDeviceRenderFeature(DeviceRenderFeature targetCfg, EGameSettingsInitSourceType sourceType)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		ValidInitValueSourceCache.GetValueOrDefault(EFunction.IMAGEQUALITY)?.CacheValue(OneOf<int, float, double>.op_Implicit(targetCfg.QualityType), sourceType);
		EFunction key;
		foreach (KeyValuePair<EFunction, int> item in GameSettingsDeviceRender.Instance.GetOtherChangedValue(targetCfg))
		{
			item.Deconstruct(out key, out var value);
			EFunction eFunction = key;
			int num = value;
			switch (eFunction)
			{
			case EFunction.SUPERRESOLUTION:
				if (Info.Instance.IsWindowsPlatform())
				{
					EFunction superResolutionId = EFunction.SUPERRESOLUTION;
					EFunction qualityId = EFunction.SUPERRESOLUTION;
					int qualityValue = num;
					(superResolutionId, qualityId, qualityValue) = GameSettingsDeviceRender.Instance.MapSuperResolutionRecommendValue(superResolutionId, qualityId, qualityValue);
					ValidInitValueSourceCache.GetValueOrDefault(superResolutionId)?.CacheValue(OneOf<int, float, double>.op_Implicit(1), sourceType);
					ValidInitValueSourceCache.GetValueOrDefault(qualityId)?.CacheValue(OneOf<int, float, double>.op_Implicit(qualityValue), sourceType);
				}
				break;
			default:
				ValidInitValueSourceCache.GetValueOrDefault(eFunction)?.CacheValue(OneOf<int, float, double>.op_Implicit(num), sourceType);
				break;
			case EFunction.RayTracing:
				break;
			}
		}
		foreach (KeyValuePair<EFunction, float> item2 in GameSettingsDeviceRender.Instance.GetOtherChangedFloatValue(targetCfg))
		{
			item2.Deconstruct(out key, out var value2);
			EFunction key2 = key;
			float num2 = value2;
			ValidInitValueSourceCache.GetValueOrDefault(key2)?.CacheValue(OneOf<int, float, double>.op_Implicit(num2), sourceType);
		}
	}

	private void AssignCacheValueByTransferViewSensitivity(EFunction functionId)
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		int? global = LocalStorage.GetGlobal<int?>((ELocalStorageGlobalKey)GameSettingsDefine.function2GameSettings.GetValueOrDefault(functionId).GetCallbackOrGlobalKey);
		if (global.HasValue && global < 50)
		{
			int num = (int)Math.Floor(22.22 + 0.555 * (double)global.Value);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("functionId", (int)functionId);
			buffer[1] = ("value", global);
			buffer[2] = ("newValue", num);
			instance.Info((ELogModule)129, (ELogAuthor)65, "[ViewSensitivity]转化视角灵敏度", (ReadOnlySpan<(string, object)>)buffer);
			ValidInitValueSourceCache.GetValueOrDefault(functionId)?.CacheValue(OneOf<int, float, double>.op_Implicit(num), EGameSettingsInitSourceType.InitOverride);
		}
	}

	private void AssignCacheValueByPlayerMenuInfo(Dictionary<int, double> data, EFunction functionId, EGameSettingsInitSourceType reason)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (data.TryGetValue((int)functionId, out var value))
		{
			if (IsFloatSetting(functionId))
			{
				ValidInitValueSourceCache.GetValueOrDefault(functionId)?.CacheValue(OneOf<int, float, double>.op_Implicit((float)value), reason);
			}
			else
			{
				ValidInitValueSourceCache.GetValueOrDefault(functionId)?.CacheValue(OneOf<int, float, double>.op_Implicit((int)value), reason);
			}
		}
	}

	private void CacheInitDataFromOverride()
	{
		CacheOverrideForViewSensitivity();
		CacheOverrideForDisplayMode();
		CacheOverrideForCloudGame();
		CacheOverrideForDlssQuality();
		CacheOverrideForDlssFrameGenerate();
		CacheOverrideForResetBrightness();
		CacheOverrideForNpcDensity();
		CacheOverrideForHdr();
		CacheOverrideForMotorRoundJoyStick();
		CacheOverrideForMobileShadowQuality();
		CacheOverrideForMobileNiagaraQuality();
		CacheOverrideForVulkanRefresh();
		CacheOverrideForResourceTierQualityCap();
		CacheOverrideForImageDetailByResourceTier();
		CacheOverrideForRecommendImageQualityRelated();
	}

	private void CacheOverrideForResourceTierQualityCap()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		EGameQualitySettingLevel? maxQualityLevelByResourceTier = GetMaxQualityLevelByResourceTier();
		if (!maxQualityLevelByResourceTier.HasValue)
		{
			return;
		}
		int? global = LocalStorage.GetGlobal<int?>(ELocalStorageGlobalKey.ImageQuality);
		int? num;
		if (!global.HasValue)
		{
			Nullable defaultDeviceRenderFeature = GameSettingsDeviceRender.Instance.GetDefaultDeviceRenderFeature();
			if (!defaultDeviceRenderFeature.HasValue)
			{
				num = null;
			}
			else
			{
				DeviceRenderFeature valueOrDefault = defaultDeviceRenderFeature.GetValueOrDefault();
				num = valueOrDefault.QualityType;
			}
		}
		else
		{
			num = global;
		}
		int? num2 = num;
		if (num2.HasValue && num2.Value > (int)maxQualityLevelByResourceTier.Value)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("cachedQuality", num2.Value);
			buffer[1] = ("cap", (int)maxQualityLevelByResourceTier.Value);
			instance.Info((ELogModule)250, (ELogAuthor)5, "[画质预设刷新] 画质超过资源档位上限，夹降", (ReadOnlySpan<(string, object)>)buffer);
			Nullable deviceRenderFeature = GameSettingsDeviceRender.Instance.GetDeviceRenderFeature(maxQualityLevelByResourceTier.Value);
			if (!deviceRenderFeature.HasValue)
			{
				Log.Instance.Error((ELogModule)250, (ELogAuthor)5, "[画质预设刷新] 档位上限画质对应的渲染Feature不存在", new ReadOnlySpan<(string, object)>(("cap", (object)(int)maxQualityLevelByResourceTier.Value)));
			}
			else
			{
				Instance.AssignCacheValueByDeviceRenderFeature(deviceRenderFeature.Value, EGameSettingsInitSourceType.InitOverride);
			}
		}
	}

	private void CacheOverrideForImageDetailByResourceTier()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		int? maxImageDetailByResourceTier = GetMaxImageDetailByResourceTier();
		if (!maxImageDetailByResourceTier.HasValue)
		{
			return;
		}
		GameSettingsInitValueSource valueOrDefault = ValidInitValueSourceCache.GetValueOrDefault(EFunction.IMAGEDETAIL);
		if (valueOrDefault == null)
		{
			return;
		}
		int? global = LocalStorage.GetGlobal<int?>(ELocalStorageGlobalKey.ImageDetail);
		int? num;
		if (!global.HasValue)
		{
			Nullable defaultDeviceRenderFeature = GameSettingsDeviceRender.Instance.GetDefaultDeviceRenderFeature();
			if (!defaultDeviceRenderFeature.HasValue)
			{
				num = null;
			}
			else
			{
				DeviceRenderFeature valueOrDefault2 = defaultDeviceRenderFeature.GetValueOrDefault();
				num = valueOrDefault2.ImageDetail;
			}
		}
		else
		{
			num = global;
		}
		int? num2 = num;
		if (num2.HasValue && num2.Value > maxImageDetailByResourceTier.Value)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("cached", num2.Value);
			buffer[1] = ("cap", maxImageDetailByResourceTier.Value);
			instance.Info((ELogModule)250, (ELogAuthor)5, "[画面细节] 超过资源档位上限，夹降", (ReadOnlySpan<(string, object)>)buffer);
			valueOrDefault.CacheValue(OneOf<int, float, double>.op_Implicit(maxImageDetailByResourceTier.Value), EGameSettingsInitSourceType.InitOverride);
		}
	}

	private void CacheOverrideForViewSensitivity()
	{
		if (!LocalStorage.GetGlobal(ELocalStorageGlobalKey.IsConvertAllViewSensitivity, defaultValue: false))
		{
			if (Info.Instance.IsPcPlatform())
			{
				Log.Instance.Info((ELogModule)129, (ELogAuthor)65, " [ViewSensitivity]转化Pc视角灵敏度", default(ReadOnlySpan<(string, object)>));
				AssignCacheValueByTransferViewSensitivity(EFunction.HorizontalViewSensitivity);
				AssignCacheValueByTransferViewSensitivity(EFunction.VerticalViewSensitivity);
				AssignCacheValueByTransferViewSensitivity(EFunction.AimHorizontalViewSensitivity);
				AssignCacheValueByTransferViewSensitivity(EFunction.AimVerticalViewSensitivity);
			}
			if (Info.Instance.IsMobilePlatform())
			{
				Log.Instance.Info((ELogModule)129, (ELogAuthor)65, "[ViewSensitivity]转化Mobile视角灵敏度", default(ReadOnlySpan<(string, object)>));
				AssignCacheValueByTransferViewSensitivity(EFunction.MobileHorizontalViewSensitivity);
				AssignCacheValueByTransferViewSensitivity(EFunction.MobileVerticalViewSensitivity);
				AssignCacheValueByTransferViewSensitivity(EFunction.MobileAimHorizontalViewSensitivity);
				AssignCacheValueByTransferViewSensitivity(EFunction.MobileAimVerticalViewSensitivity);
			}
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.IsConvertAllViewSensitivity, value: true);
		}
	}

	private void CacheOverrideForDisplayMode()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (UKismetSystemLibrary.GetCommandLine().Contains("-windowed"))
		{
			ValidInitValueSourceCache.GetValueOrDefault(EFunction.DISPLAYMODE)?.CacheValue(OneOf<int, float, double>.op_Implicit(1), EGameSettingsInitSourceType.InitOverride);
		}
	}

	private void CacheOverrideForCloudGame()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (!Platform.Instance.IsCloudGame())
		{
			return;
		}
		Nullable defaultDeviceRenderFeature = GameSettingsDeviceRender.Instance.GetDefaultDeviceRenderFeature();
		if (!defaultDeviceRenderFeature.HasValue)
		{
			Log.Instance.Error((ELogModule)250, (ELogAuthor)65, "云游戏时不能获得渲染Feature预设值", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			AssignCacheValueByDeviceRenderFeature(defaultDeviceRenderFeature.Value, EGameSettingsInitSourceType.CloudOverride);
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Enable 1", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.NGX.DLSS.Quality -1", (APlayerController)null);
		if (CloudGameManagerLauncher.Instance.IsPreLaunch)
		{
			if (CloudGameManager.Instance.ScreenWidth != 0)
			{
				UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
				gameUserSettings.SetScreenResolution(new FIntPoint(CloudGameManager.Instance.ScreenWidth, CloudGameManager.Instance.ScreenHeight));
				gameUserSettings.ApplySettings(true);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CloudGameManager.ScreenWidth", CloudGameManager.Instance.ScreenWidth);
			buffer[1] = ("CloudGameManager.ScreenHeight", CloudGameManager.Instance.ScreenHeight);
			instance.Info((ELogModule)228, (ELogAuthor)16, "初始化游戏设置 - 云游戏预启动分辨率设置", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void ApplyCloudGameResolution()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (CloudGameManagerLauncher.Instance.IsPreLaunch)
		{
			if (CloudGameManager.Instance.ScreenWidth != 0)
			{
				UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
				gameUserSettings.SetScreenResolution(new FIntPoint(CloudGameManager.Instance.ScreenWidth, CloudGameManager.Instance.ScreenHeight));
				gameUserSettings.ApplySettings(true);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CloudGameManager.ScreenWidth", CloudGameManager.Instance.ScreenWidth);
			buffer[1] = ("CloudGameManager.ScreenHeight", CloudGameManager.Instance.ScreenHeight);
			instance.Info((ELogModule)228, (ELogAuthor)16, "初始化游戏设置 - 云游戏预启动分辨率设置", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void CacheOverrideForDlssQuality()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<EFunction, MenuConfig>((IReadOnlyDictionary<EFunction, MenuConfig>)ValidApplyConfigMap, EFunction.NVIDIADLSSQUALITY);
		GameSettingsInitValueSource valueOrDefault = ValidInitValueSourceCache.GetValueOrDefault(EFunction.NVIDIADLSSQUALITY);
		if (valueOrNull.HasValue && valueOrDefault != null)
		{
			MenuConfig value = valueOrNull.Value;
			int optionsDefault = value.OptionsDefault;
			if (!LocalStorage.GetGlobal(ELocalStorageGlobalKey.HasRefreshNvidiaDlssQuality, defaultValue: false))
			{
				valueOrDefault.CacheValue(OneOf<int, float, double>.op_Implicit(optionsDefault), EGameSettingsInitSourceType.InitOverride);
				LocalStorage.SetGlobal(ELocalStorageGlobalKey.HasRefreshNvidiaDlssQuality, value: true);
			}
		}
	}

	private void CacheOverrideForDlssFrameGenerate()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<EFunction, MenuConfig>((IReadOnlyDictionary<EFunction, MenuConfig>)ValidApplyConfigMap, EFunction.NVIDIADLSSFG);
		GameSettingsInitValueSource valueOrDefault = ValidInitValueSourceCache.GetValueOrDefault(EFunction.NVIDIADLSSFG);
		if (valueOrNull.HasValue && valueOrDefault != null)
		{
			MenuConfig value = valueOrNull.Value;
			int optionsDefault = value.OptionsDefault;
			if (GameSettingsDeviceRender.Instance.IsDlss3HardwareSchedulingDisabled())
			{
				valueOrDefault.CacheValue(OneOf<int, float, double>.op_Implicit(optionsDefault), EGameSettingsInitSourceType.InitOverride);
			}
			else if (GetCurrentValue(EFunction.NVIDIADLSS, isLog: false) == 0)
			{
				valueOrDefault.CacheValue(OneOf<int, float, double>.op_Implicit(0), EGameSettingsInitSourceType.InitOverride);
			}
		}
	}

	private void CacheOverrideForRecommendImageQuality()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (RecommendQualityModel.Instance.IsNeedApply)
		{
			GameSettingsInitValueSource? valueOrDefault = ValidInitValueSourceCache.GetValueOrDefault(EFunction.IMAGEQUALITY);
			EGameQualitySettingLevel eGameQualitySettingLevel = ClampQualityByResourceTier(RecommendQualityModel.Instance.NeedApplyQuality);
			valueOrDefault?.CacheValue(OneOf<int, float, double>.op_Implicit((int)eGameQualitySettingLevel), EGameSettingsInitSourceType.RecommendQualityOverride);
			Nullable deviceRenderFeature = GameSettingsDeviceRender.Instance.GetDeviceRenderFeature(eGameQualitySettingLevel);
			if (deviceRenderFeature.HasValue)
			{
				AssignCacheValueByDeviceRenderFeature(deviceRenderFeature.Value, EGameSettingsInitSourceType.RecommendQualityOverride);
				ClampImageDetailByResourceTier(EGameSettingsInitSourceType.RecommendQualityOverride);
			}
			RecommendQualityModel.Instance.IsNeedApply = false;
		}
	}

	public static void CacheOverrideForRecommendImageQualityRelated()
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		bool? flag = LocalStorage.GetGlobal<bool?>(ELocalStorageGlobalKey.IsUsingQualityPreset);
		if (flag == false)
		{
			Log.Instance.Info((ELogModule)250, (ELogAuthor)96, "[画质预设刷新] 本地保存了不使用画质预设", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int? cachedQuality = LocalStorage.GetGlobal<int?>(ELocalStorageGlobalKey.ImageQuality);
		if (!cachedQuality.HasValue)
		{
			return;
		}
		bool isConsoleQualityMigration = false;
		if ((Info.Instance.IsPs5Platform() || Info.Instance.IsXSXPlatform()) && !Instance.IsLocalStorageValueValid(EFunction.IMAGEQUALITY, cachedQuality.Value))
		{
			Nullable defaultDeviceRenderFeature = GameSettingsDeviceRender.Instance.GetDefaultDeviceRenderFeature();
			int? num;
			if (!defaultDeviceRenderFeature.HasValue)
			{
				num = null;
			}
			else
			{
				DeviceRenderFeature valueOrDefault = defaultDeviceRenderFeature.GetValueOrDefault();
				num = valueOrDefault.QualityType;
			}
			int? num2 = num;
			if (!num2.HasValue || !Instance.IsLocalStorageValueValid(EFunction.IMAGEQUALITY, num2.Value))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("cachedQuality", cachedQuality.Value);
				buffer[1] = ("defaultQuality", num2 ?? (-1));
				instance.Error((ELogModule)250, (ELogAuthor)96, "[画质预设刷新] 主机老存档画质非法且机型默认画质不可用", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("cachedQuality", cachedQuality.Value);
			buffer2[1] = ("defaultQuality", num2.Value);
			instance2.Info((ELogModule)250, (ELogAuthor)96, "[画质预设刷新] 主机老存档画质非法，按机型默认画质处理", (ReadOnlySpan<(string, object)>)buffer2);
			cachedQuality = num2;
			isConsoleQualityMigration = true;
		}
		if (!flag.HasValue)
		{
			bool flag2 = Instance.CheckIsMatchQualityRecommend((EGameQualitySettingLevel)cachedQuality.Value, (EFunction functionId) =>
			{
				if (isConsoleQualityMigration && IsHiddenOnCurrentConsole(functionId))
				{
					return (int?)null;
				}
				if (GameSettingsDefine.function2GameSettings.GetValueOrDefault(functionId).GetCallbackOrGlobalKey is ELocalStorageGlobalKey key)
				{
					return LocalStorage.GetGlobal<int?>(key);
				}
				Log.Instance.Error((ELogModule)250, (ELogAuthor)96, "[画质预设刷新] 画质预设判断逻辑不适用当前配置", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)functionId)));
				return (int?)null;
			}) && Instance.CheckIsMatchFloatRenderRecommend((EGameQualitySettingLevel)cachedQuality.Value, (EFunction functionId) =>
			{
				float? global = LocalStorage.GetGlobal<float?>((ELocalStorageGlobalKey)GameSettingsDefine.function2GameSettings.GetValueOrDefault(functionId).GetCallbackOrGlobalKey);
				return (!global.HasValue && functionId == EFunction.LOADINGRANGESCALELEVEL) ? GameSettingsDeviceRender.Instance.GetRenderDistanceRecommendation(cachedQuality.Value) : global;
			});
			Log.Instance.Info((ELogModule)250, (ELogAuthor)96, "[画质预设刷新] 本地未保存是否使用画质预设，比较本地画质与推荐画质是否匹配", new ReadOnlySpan<(string, object)>(("isMatchRecommendQuality", (object)flag2)));
			SetIsUsingQualityPreset(flag2);
			flag = flag2;
		}
		if (flag != false)
		{
			Log.Instance.Info((ELogModule)250, (ELogAuthor)96, "[画质预设刷新] 应用推荐画质", default(ReadOnlySpan<(string, object)>));
			EGameQualitySettingLevel eGameQualitySettingLevel = Instance.ClampQualityByResourceTier((EGameQualitySettingLevel)cachedQuality.Value);
			Nullable deviceRenderFeature = GameSettingsDeviceRender.Instance.GetDeviceRenderFeature(eGameQualitySettingLevel);
			if (!deviceRenderFeature.HasValue)
			{
				Log.Instance.Error((ELogModule)250, (ELogAuthor)96, "[画质预设刷新] 推荐画质对应的渲染Feature不存在", new ReadOnlySpan<(string, object)>(("cachedQuality", (object)(int)eGameQualitySettingLevel)));
				return;
			}
			Instance.AssignCacheValueByDeviceRenderFeature(deviceRenderFeature.Value, EGameSettingsInitSourceType.InitOverride);
			Instance.ClampImageDetailByResourceTier(EGameSettingsInitSourceType.InitOverride);
		}
	}

	private static bool IsHiddenOnCurrentConsole(EFunction functionId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<EFunction, MenuConfig>((IReadOnlyDictionary<EFunction, MenuConfig>)Instance.ValidApplyConfigMap, functionId);
		if (!valueOrNull.HasValue)
		{
			return false;
		}
		MenuConfig value = valueOrNull.Value;
		if ((!Info.Instance.IsPs5Platform() || value.Ps5Hide != 1) && (!Info.Instance.IsXSXPlatform() || value.XboxHide != 1))
		{
			return false;
		}
		if (value.SpecifyHideConsolesLength <= 0)
		{
			return true;
		}
		string consoleModelName = UKuroStaticLibrary.GetConsoleModelName();
		foreach (string item in value.SpecifyHideConsolesIter())
		{
			if (item == consoleModelName)
			{
				return true;
			}
		}
		return false;
	}

	public static void SetIsUsingQualityPreset(bool isUsingQualityPreset)
	{
		Log.Instance.Info((ELogModule)250, (ELogAuthor)96, "[画质预设刷新] 设置是否使用画质预设", new ReadOnlySpan<(string, object)>(("isUsingQualityPreset", (object)isUsingQualityPreset)));
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.IsUsingQualityPreset, isUsingQualityPreset);
	}

	private bool IsVulkanCanaryTestDevice()
	{
		return false;
	}

	private void CacheOverrideForVulkan()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GameSettingsInitValueSource valueOrDefault = ValidInitValueSourceCache.GetValueOrDefault(EFunction.Vulkan);
		if (valueOrDefault != null)
		{
			int? currentValue = GetCurrentValue(EFunction.Vulkan, isLog: false);
			if (currentValue.HasValue)
			{
				valueOrDefault.CacheValue(OneOf<int, float, double>.op_Implicit(currentValue.Value), EGameSettingsInitSourceType.InitOverride);
			}
		}
	}

	private void CacheOverrideForResetBrightness()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<EFunction, MenuConfig>((IReadOnlyDictionary<EFunction, MenuConfig>)ValidApplyConfigMap, EFunction.BRIGHTNESS);
		GameSettingsInitValueSource valueOrDefault = ValidInitValueSourceCache.GetValueOrDefault(EFunction.BRIGHTNESS);
		if (valueOrNull.HasValue && valueOrDefault != null)
		{
			MenuConfig value = valueOrNull.Value;
			int optionsDefault = value.OptionsDefault;
			if (!LocalStorage.GetGlobal(ELocalStorageGlobalKey.HasResetBrightness, defaultValue: false))
			{
				valueOrDefault.CacheValue(OneOf<int, float, double>.op_Implicit(optionsDefault), EGameSettingsInitSourceType.InitOverride);
				LocalStorage.SetGlobal(ELocalStorageGlobalKey.HasResetBrightness, value: true);
			}
		}
	}

	private void CacheOverrideForNpcDensity()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (UKuroStaticLibrary.IsLowMemoryDevice())
		{
			ValidInitValueSourceCache.GetValueOrDefault(EFunction.NPCDENSITY)?.CacheValue(OneOf<int, float, double>.op_Implicit(0), EGameSettingsInitSourceType.LowMemoryOverride);
		}
	}

	private void CacheOverrideForHdr()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!UKuroGISystem.CheckWindowsSupportHDR())
		{
			ValidInitValueSourceCache.GetValueOrDefault(EFunction.HDR)?.CacheValue(OneOf<int, float, double>.op_Implicit(0), EGameSettingsInitSourceType.InitOverride);
		}
	}

	private void CacheOverrideForMotorRoundJoyStick()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		GameSettingsInitValueSource valueOrDefault = ValidInitValueSourceCache.GetValueOrDefault(EFunction.MotorIsDynamicJoystick);
		GameSettingsInitValueSource valueOrDefault2 = ValidInitValueSourceCache.GetValueOrDefault(EFunction.MotorMobileButtonLayout);
		GameSettingsInitValueSource valueOrDefault3 = ValidInitValueSourceCache.GetValueOrDefault(EFunction.JoystickMode);
		if (valueOrDefault != null && valueOrDefault2 != null && valueOrDefault3 != null && LocalStorage.GetGlobal(ELocalStorageGlobalKey.MotorMobileButtonLayout, 0) != 1)
		{
			int? global = LocalStorage.GetGlobal<int?>(ELocalStorageGlobalKey.JoystickMode);
			if (global.HasValue)
			{
				valueOrDefault.CacheValue(OneOf<int, float, double>.op_Implicit(global.Value), EGameSettingsInitSourceType.InitOverride);
			}
		}
	}

	private void CacheOverrideForMobileShadowQuality()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsMobilePlatform())
		{
			return;
		}
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<EFunction, MenuConfig>((IReadOnlyDictionary<EFunction, MenuConfig>)ValidApplyConfigMap, EFunction.SHADOWQUALITY);
		GameSettingsInitValueSource valueOrDefault = ValidInitValueSourceCache.GetValueOrDefault(EFunction.SHADOWQUALITY);
		if (!valueOrNull.HasValue || valueOrDefault == null)
		{
			return;
		}
		MenuConfig value = valueOrNull.Value;
		if (LocalStorage.GetGlobal(ELocalStorageGlobalKey.HasResetMobileShadowQuality, defaultValue: false))
		{
			return;
		}
		int[] optionsValueArray = value.GetOptionsValueArray();
		bool flag = false;
		bool flag2 = false;
		if (optionsValueArray != null)
		{
			for (int i = 0; i < optionsValueArray.Length; i++)
			{
				if (optionsValueArray[i] == 2)
				{
					flag = true;
				}
				if (optionsValueArray[i] == 3)
				{
					flag2 = true;
				}
			}
		}
		if (!flag || !flag2)
		{
			Log.Instance.Error((ELogModule)250, (ELogAuthor)96, "移动端阴影质量重置逻辑不适用当前配置", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (LocalStorage.GetGlobal<int?>(ELocalStorageGlobalKey.ShadowQuality) == 3)
		{
			valueOrDefault.CacheValue(OneOf<int, float, double>.op_Implicit(2), EGameSettingsInitSourceType.InitOverride);
		}
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.HasResetMobileShadowQuality, value: true);
	}

	private void CacheOverrideForMobileNiagaraQuality()
	{
		if (Info.Instance.IsMobilePlatform() && !Platform.Instance.IsCloudGame() && ValidInitValueSourceCache.ContainsKey(EFunction.NIAGARAQUALITY) && !LocalStorage.GetGlobal(ELocalStorageGlobalKey.HasResetMobileNiagaraQuality, defaultValue: false))
		{
			if (LocalStorage.GetGlobal<int?>(ELocalStorageGlobalKey.NiagaraQuality) == 2)
			{
				ForceSaveValue(EFunction.NIAGARAQUALITY, 1);
			}
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.HasResetMobileNiagaraQuality, value: true);
		}
	}

	private void CacheOverrideForVulkanRefresh()
	{
		if (!Platform.Instance.IsAndroidPlatform() || !ValidInitValueSourceCache.ContainsKey(EFunction.Vulkan))
		{
			return;
		}
		int num = UKismetSystemLibrary.GetConsoleVariableIntValue("r.Kuro.VulkanSettingRefreshRevision");
		int num2 = ((UKismetSystemLibrary.GetConsoleVariableIntValue("r.Android.DefaultVulkanSetting") > 0) ? 1 : 0);
		string item = "ini";
		Dictionary<string, VulkanSettingConfig> dictionary = BaseConfigController.Instance.GetCdnReturnConfigInfo()?.VulkanSettings;
		string deviceProfileProfileName = UKuroRenderingRuntimeBPPluginBPLibrary.GetDeviceProfileProfileName();
		bool flag;
		bool flag2;
		if (dictionary != null && dictionary.TryGetValue(deviceProfileProfileName, out var value))
		{
			flag = value != null;
			if (flag)
			{
				int? defaultValue = value.DefaultValue;
				if (defaultValue.HasValue)
				{
					int valueOrDefault = defaultValue.GetValueOrDefault();
					if ((uint)valueOrDefault <= 1u)
					{
						flag2 = true;
						goto IL_00a4;
					}
				}
				flag2 = false;
				goto IL_00a4;
			}
			goto IL_00a8;
		}
		goto IL_01a4;
		IL_00a4:
		flag = flag2;
		goto IL_00a8;
		IL_00a8:
		if (flag)
		{
			int? defaultValue = value.Revision;
			if (defaultValue.HasValue && defaultValue.GetValueOrDefault() > 0)
			{
				if (value.Revision.Value > num)
				{
					num = value.Revision.Value;
					num2 = value.DefaultValue.Value;
					item = "server";
				}
				goto IL_01a4;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("profileName", deviceProfileProfileName);
		buffer[1] = ("defaultValue", value?.DefaultValue);
		buffer[2] = ("revision", value?.Revision);
		instance.Warn((ELogModule)250, (ELogAuthor)65, "Vulkan服务器配置无效，使用INI配置", (ReadOnlySpan<(string, object)>)buffer);
		goto IL_01a4;
		IL_01a4:
		int valueOrDefault2 = LocalStorage.GetGlobal<int?>(ELocalStorageGlobalKey.VulkanRefreshRevision).GetValueOrDefault();
		if (valueOrDefault2 < num)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("source", item);
			buffer2[1] = ("profileName", deviceProfileProfileName);
			buffer2[2] = ("revision", valueOrDefault2);
			buffer2[3] = ("targetRevision", num);
			buffer2[4] = ("defaultValue", num2);
			instance2.Info((ELogModule)250, (ELogAuthor)65, "Vulkan设置按版本号刷新为默认值", (ReadOnlySpan<(string, object)>)buffer2);
			ForceSaveValue(EFunction.Vulkan, num2);
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.VulkanRefreshRevision, num);
		}
	}

	private void CacheInitDataFromRenderFeatureOverride()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (GameSettingsDeviceRender.Instance.GetDefaultDeviceRenderFeature().HasValue)
		{
			ValidInitValueSourceCache.GetValueOrDefault(EFunction.RayTracing)?.CacheValue(OneOf<int, float, double>.op_Implicit(0), EGameSettingsInitSourceType.RenderFeatureDefaultConfigOverride);
		}
	}

	private bool IsLocalStorageValueValid(EFunction functionId, double value)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<EFunction, MenuConfig>((IReadOnlyDictionary<EFunction, MenuConfig>)ValidApplyConfigMap, functionId);
		if (valueOrNull.HasValue)
		{
			MenuConfig value2 = valueOrNull.Value;
			if (value2.SetType == 2)
			{
				value2 = valueOrNull.Value;
				int[] optionsValueArray = value2.GetOptionsValueArray();
				if (optionsValueArray == null)
				{
					return false;
				}
				for (int i = 0; i < optionsValueArray.Length; i++)
				{
					if ((double)optionsValueArray[i] == value)
					{
						return true;
					}
				}
				return false;
			}
		}
		return true;
	}

	private void CacheInitDataFromLocalStorage()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (eFunction2, gameSettingsInitValueSource2) in ValidInitValueSourceCache)
		{
			object getCallbackOrGlobalKey = GameSettingsDefine.function2GameSettings.GetValueOrDefault(eFunction2).GetCallbackOrGlobalKey;
			if (!(getCallbackOrGlobalKey is ELocalStorageGlobalKey))
			{
				continue;
			}
			if (IsFloatSetting(eFunction2))
			{
				float? global = LocalStorage.GetGlobal<float?>((ELocalStorageGlobalKey)getCallbackOrGlobalKey);
				if (global.HasValue && IsLocalStorageValueValid(eFunction2, global.Value))
				{
					gameSettingsInitValueSource2.CacheValue(OneOf<int, float, double>.op_Implicit(global.Value), EGameSettingsInitSourceType.LocalStorage);
				}
			}
			else
			{
				int? global2 = LocalStorage.GetGlobal<int?>((ELocalStorageGlobalKey)getCallbackOrGlobalKey);
				if (global2.HasValue && IsLocalStorageValueValid(eFunction2, global2.Value))
				{
					gameSettingsInitValueSource2.CacheValue(OneOf<int, float, double>.op_Implicit(global2.Value), EGameSettingsInitSourceType.LocalStorage);
				}
			}
		}
	}

	public void RefreshLoginOverrideCache()
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<EFunction, GameSettingsInitValueSource> item in ValidInitValueSourceCache)
		{
			EFunction key = item.Key;
			GameSettingsInitValueSource value = item.Value;
			object getCallbackOrGlobalKey = GameSettingsDefine.function2GameSettings.GetValueOrDefault(key).GetCallbackOrGlobalKey;
			if (!(getCallbackOrGlobalKey is ELocalStorageGlobalKey))
			{
				continue;
			}
			if (IsFloatSetting(key))
			{
				float? global = LocalStorage.GetGlobal<float?>((ELocalStorageGlobalKey)getCallbackOrGlobalKey);
				if (global.HasValue && IsLocalStorageValueValid(key, global.Value))
				{
					value.RefreshCacheValue(OneOf<int, float, double>.op_Implicit(global.Value), EGameSettingsInitSourceType.LoginOverride);
				}
			}
			else
			{
				int? global2 = LocalStorage.GetGlobal<int?>((ELocalStorageGlobalKey)getCallbackOrGlobalKey);
				if (global2.HasValue && IsLocalStorageValueValid(key, global2.Value))
				{
					value.RefreshCacheValue(OneOf<int, float, double>.op_Implicit(global2.Value), EGameSettingsInitSourceType.LoginOverride);
				}
			}
		}
		Log.Instance.Info((ELogModule)250, (ELogAuthor)96, "已刷新LoginOverride", default(ReadOnlySpan<(string, object)>));
	}

	public void OverrideLoginCacheValue(EFunction id, int value)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (ValidInitValueSourceCache.TryGetValue(id, out GameSettingsInitValueSource value2))
		{
			value2.RefreshCacheValue(OneOf<int, float, double>.op_Implicit(value), EGameSettingsInitSourceType.LoginOverride);
		}
	}

	public void OverrideLoginCacheValue(EFunction id, float value)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (ValidInitValueSourceCache.TryGetValue(id, out GameSettingsInitValueSource value2))
		{
			value2.RefreshCacheValue(OneOf<int, float, double>.op_Implicit(value), EGameSettingsInitSourceType.LoginOverride);
		}
	}

	public static bool HasImageQualityOrSubSettingLoginOverride()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		GameSettingsInitValueSource? valueOrDefault = Instance.ValidInitValueSourceCache.GetValueOrDefault(EFunction.IMAGEQUALITY);
		if (valueOrDefault != null && valueOrDefault.HasCachedSource(EGameSettingsInitSourceType.LoginOverride))
		{
			return true;
		}
		EGameQualitySettingLevel? recommendQualityLv = GameSettingsDeviceRender.Instance.GetRecommendQualityLv();
		if (!recommendQualityLv.HasValue)
		{
			return false;
		}
		Nullable deviceRenderFeature = GameSettingsDeviceRender.Instance.GetDeviceRenderFeature(recommendQualityLv.Value);
		if (!deviceRenderFeature.HasValue)
		{
			return false;
		}
		EFunction key;
		foreach (KeyValuePair<EFunction, int> item in GameSettingsDeviceRender.Instance.GetOtherChangedValue(deviceRenderFeature.Value))
		{
			item.Deconstruct(out key, out var _);
			EFunction key2 = key;
			GameSettingsInitValueSource? valueOrDefault2 = Instance.ValidInitValueSourceCache.GetValueOrDefault(key2);
			if (valueOrDefault2 != null && valueOrDefault2.HasCachedSource(EGameSettingsInitSourceType.LoginOverride))
			{
				return true;
			}
		}
		foreach (KeyValuePair<EFunction, float> item2 in GameSettingsDeviceRender.Instance.GetOtherChangedFloatValue(deviceRenderFeature.Value))
		{
			item2.Deconstruct(out key, out var _);
			EFunction key3 = key;
			GameSettingsInitValueSource? valueOrDefault3 = Instance.ValidInitValueSourceCache.GetValueOrDefault(key3);
			if (valueOrDefault3 != null && valueOrDefault3.HasCachedSource(EGameSettingsInitSourceType.LoginOverride))
			{
				return true;
			}
		}
		return false;
	}

	private void CacheInitDataFrom1Dot3()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		int? global = LocalStorage.GetGlobal<int?>(ELocalStorageGlobalKey.TextLanguage);
		if (global.HasValue)
		{
			ValidInitValueSourceCache.GetValueOrDefault(EFunction.TEXTLANGUAGE)?.CacheValue(OneOf<int, float, double>.op_Implicit(global.Value), EGameSettingsInitSourceType.From1Dot3);
		}
		global = LocalStorage.GetGlobal<int?>(ELocalStorageGlobalKey.VoiceLanguage);
		if (global.HasValue)
		{
			ValidInitValueSourceCache.GetValueOrDefault(EFunction.VOICELANGUAGE)?.CacheValue(OneOf<int, float, double>.op_Implicit(global.Value), EGameSettingsInitSourceType.From1Dot3);
		}
	}

	private void CacheInitDataFrom1Dot2()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, double> dictionary = LauncherGameSettingLib.Instance.LoadPlayMenuInfo();
		if (dictionary != null)
		{
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.MASTERVOLUMEFUNCTION, EGameSettingsInitSourceType.From1Dot2);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.VOICEVOLUMEFUNCTION, EGameSettingsInitSourceType.From1Dot2);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.MUSICVOLUMEFUNCTION, EGameSettingsInitSourceType.From1Dot2);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.SFXVOLUMEFUNCTION, EGameSettingsInitSourceType.From1Dot2);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.AMBVOLUMEFUNCTION, EGameSettingsInitSourceType.From1Dot2);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.UIVOLUMEFUNCTION, EGameSettingsInitSourceType.From1Dot2);
			int? currentValue = GetCurrentValue(EFunction.HIGHESTFPS);
			if (currentValue.HasValue && currentValue > 10)
			{
				ValidInitValueSourceCache.GetValueOrDefault(EFunction.HIGHESTFPS)?.CacheValue(OneOf<int, float, double>.op_Implicit(GameSettingsDeviceRender.Instance.GetFrameIndexByList(currentValue.Value)), EGameSettingsInitSourceType.From1Dot2);
			}
		}
	}

	private void CacheInitDataFrom1Dot1()
	{
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EFunction, double?> dictionary = new Dictionary<EFunction, double?>();
		GameQualityData global = LocalStorage.GetGlobal<GameQualityData>(ELocalStorageGlobalKey.GameQualitySetting);
		double? value;
		if (global != null)
		{
			int? keyQualityLevel = global.KeyQualityLevel;
			double? value2;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value2 = value;
			}
			else
			{
				value2 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.IMAGEQUALITY] = value2;
			keyQualityLevel = global.KeyPcWindowMode;
			double? value3;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value3 = value;
			}
			else
			{
				value3 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.DISPLAYMODE] = value3;
			keyQualityLevel = global.KeyBrightness;
			double? value4;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value4 = value;
			}
			else
			{
				value4 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.BRIGHTNESS] = value4;
			keyQualityLevel = global.KeyFsrEnable;
			double? value5;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value5 = value;
			}
			else
			{
				value5 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.FSR] = value5;
			dictionary[EFunction.XESS] = global.KeyXessEnable ?? 1;
			dictionary[EFunction.XESS_QUALITY] = global.KeyXessQuality ?? 2;
			keyQualityLevel = global.KeyMetalFxEnable;
			double? value6;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value6 = value;
			}
			else
			{
				value6 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.METALFX] = value6;
			dictionary[EFunction.IRX] = global.KeyIrxEnable ?? 1;
			keyQualityLevel = global.HorizontalViewSensitivity;
			double? value7;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value7 = value;
			}
			else
			{
				value7 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.HorizontalViewSensitivity] = value7;
			keyQualityLevel = global.VerticalViewSensitivity;
			double? value8;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value8 = value;
			}
			else
			{
				value8 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.VerticalViewSensitivity] = value8;
			keyQualityLevel = global.AimHorizontalViewSensitivity;
			double? value9;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value9 = value;
			}
			else
			{
				value9 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.AimHorizontalViewSensitivity] = value9;
			keyQualityLevel = global.AimVerticalViewSensitivity;
			double? value10;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value10 = value;
			}
			else
			{
				value10 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.AimVerticalViewSensitivity] = value10;
			keyQualityLevel = global.MobileHorizontalViewSensitivity;
			double? value11;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value11 = value;
			}
			else
			{
				value11 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.MobileHorizontalViewSensitivity] = value11;
			keyQualityLevel = global.MobileVerticalViewSensitivity;
			double? value12;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value12 = value;
			}
			else
			{
				value12 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.MobileVerticalViewSensitivity] = value12;
			keyQualityLevel = global.MobileAimHorizontalViewSensitivity;
			double? value13;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value13 = value;
			}
			else
			{
				value13 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.MobileAimHorizontalViewSensitivity] = value13;
			keyQualityLevel = global.MobileAimVerticalViewSensitivity;
			double? value14;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value14 = value;
			}
			else
			{
				value14 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.MobileAimVerticalViewSensitivity] = value14;
			keyQualityLevel = global.CommonSpringArmLength;
			double? value15;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value15 = value;
			}
			else
			{
				value15 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.CommonSpringArmLength] = value15;
			keyQualityLevel = global.FightSpringArmLength;
			double? value16;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value16 = value;
			}
			else
			{
				value16 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.FightSpringArmLength] = value16;
			keyQualityLevel = global.IsResetFocusEnable;
			double? value17;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value17 = value;
			}
			else
			{
				value17 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.ResetFocusEnable] = value17;
			keyQualityLevel = global.IsSidestepCameraEnable;
			double? value18;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value18 = value;
			}
			else
			{
				value18 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.IsSidestepCameraEnable] = value18;
			keyQualityLevel = global.IsSoftLockCameraEnable;
			double? value19;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value19 = value;
			}
			else
			{
				value19 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.IsSoftLockCameraEnable] = value19;
			keyQualityLevel = global.JoystickShakeStrength;
			double? value20;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value20 = value;
			}
			else
			{
				value20 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.JoystickShakeStrength] = value20;
			keyQualityLevel = global.JoystickShakeType;
			double? value21;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value21 = value;
			}
			else
			{
				value21 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.JoystickShakeType] = value21;
			keyQualityLevel = global.JoystickMode;
			double? value22;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value22 = value;
			}
			else
			{
				value22 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.JoystickMode] = value22;
			keyQualityLevel = global.IsAutoSwitchSkillButtonMode;
			double? value23;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value23 = value;
			}
			else
			{
				value23 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.SkillButtonMode] = value23;
			keyQualityLevel = global.AimAssistEnable;
			double? value24;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value24 = value;
			}
			else
			{
				value24 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.AimAssist] = value24;
			keyQualityLevel = global.HorizontalViewRevert;
			double? value25;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value25 = value;
			}
			else
			{
				value25 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.HorizontalViewRevert] = value25;
			keyQualityLevel = global.VerticalViewRevert;
			double? value26;
			if (!keyQualityLevel.HasValue)
			{
				value = null;
				value26 = value;
			}
			else
			{
				value26 = keyQualityLevel.GetValueOrDefault();
			}
			dictionary[EFunction.VerticalViewRevert] = value26;
			if (global.WalkOrRunRate.HasValue)
			{
				ValidInitValueSourceCache.GetValueOrDefault(EFunction.WalkOrRunRate)?.CacheValue(OneOf<int, float, double>.op_Implicit(global.WalkOrRunRate.Value), EGameSettingsInitSourceType.From1Dot1);
			}
			float? global2 = LocalStorage.GetGlobal<float?>(ELocalStorageGlobalKey.CameraShakeStrength);
			double? value27;
			if (!global2.HasValue)
			{
				value = null;
				value27 = value;
			}
			else
			{
				value27 = global2.GetValueOrDefault();
			}
			dictionary[EFunction.CameraShakeStrength] = value27;
		}
		Dictionary<int, double> global3 = LocalStorage.GetGlobal<Dictionary<int, double>>(ELocalStorageGlobalKey.MenuData);
		if (global3 != null)
		{
			dictionary[EFunction.CameraShakeStrength] = DictionaryExtension.GetValueOrNull<int, double>((IReadOnlyDictionary<int, double>)global3, 93);
			dictionary[EFunction.MASTERVOLUMEFUNCTION] = DictionaryExtension.GetValueOrNull<int, double>((IReadOnlyDictionary<int, double>)global3, 1);
			dictionary[EFunction.VOICEVOLUMEFUNCTION] = DictionaryExtension.GetValueOrNull<int, double>((IReadOnlyDictionary<int, double>)global3, 2);
			dictionary[EFunction.MUSICVOLUMEFUNCTION] = DictionaryExtension.GetValueOrNull<int, double>((IReadOnlyDictionary<int, double>)global3, 3);
			dictionary[EFunction.SFXVOLUMEFUNCTION] = DictionaryExtension.GetValueOrNull<int, double>((IReadOnlyDictionary<int, double>)global3, 4);
			dictionary[EFunction.AMBVOLUMEFUNCTION] = DictionaryExtension.GetValueOrNull<int, double>((IReadOnlyDictionary<int, double>)global3, 69);
			dictionary[EFunction.UIVOLUMEFUNCTION] = DictionaryExtension.GetValueOrNull<int, double>((IReadOnlyDictionary<int, double>)global3, 70);
			dictionary[EFunction.RESOLUTION] = DictionaryExtension.GetValueOrNull<int, double>((IReadOnlyDictionary<int, double>)global3, 6);
			dictionary[EFunction.TEXTLANGUAGE] = DictionaryExtension.GetValueOrNull<int, double>((IReadOnlyDictionary<int, double>)global3, 51);
			dictionary[EFunction.VOICELANGUAGE] = DictionaryExtension.GetValueOrNull<int, double>((IReadOnlyDictionary<int, double>)global3, 52);
			dictionary[EFunction.ADVICESETTING] = DictionaryExtension.GetValueOrNull<int, double>((IReadOnlyDictionary<int, double>)global3, 59);
			dictionary[EFunction.GENDERSETTING] = DictionaryExtension.GetValueOrNull<int, double>((IReadOnlyDictionary<int, double>)global3, 88);
		}
		foreach (KeyValuePair<EFunction, double?> item in dictionary)
		{
			item.Deconstruct(out var key, out value);
			EFunction key2 = key;
			double? num = value;
			if (num.HasValue)
			{
				ValidInitValueSourceCache.GetValueOrDefault(key2)?.CacheValue(OneOf<int, float, double>.op_Implicit(num.Value), EGameSettingsInitSourceType.From1Dot1);
			}
		}
	}

	private void CacheInitDataFrom1Dot0()
	{
		Dictionary<int, double> dictionary = LauncherGameSettingLib.Instance.LoadPlayMenuInfo();
		if (dictionary != null)
		{
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.CameraShakeStrength, EGameSettingsInitSourceType.From1Dot0);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.MASTERVOLUMEFUNCTION, EGameSettingsInitSourceType.From1Dot0);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.VOICEVOLUMEFUNCTION, EGameSettingsInitSourceType.From1Dot0);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.MUSICVOLUMEFUNCTION, EGameSettingsInitSourceType.From1Dot0);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.SFXVOLUMEFUNCTION, EGameSettingsInitSourceType.From1Dot0);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.AMBVOLUMEFUNCTION, EGameSettingsInitSourceType.From1Dot0);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.UIVOLUMEFUNCTION, EGameSettingsInitSourceType.From1Dot0);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.RESOLUTION, EGameSettingsInitSourceType.From1Dot0);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.TEXTLANGUAGE, EGameSettingsInitSourceType.From1Dot0);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.VOICELANGUAGE, EGameSettingsInitSourceType.From1Dot0);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.ADVICESETTING, EGameSettingsInitSourceType.From1Dot0);
			AssignCacheValueByPlayerMenuInfo(dictionary, EFunction.GENDERSETTING, EGameSettingsInitSourceType.From1Dot0);
		}
	}

	private void CacheInitDataFromRenderFeatureDefault()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Nullable defaultDeviceRenderFeature = GameSettingsDeviceRender.Instance.GetDefaultDeviceRenderFeature();
		if (!defaultDeviceRenderFeature.HasValue)
		{
			Log.Instance.Error((ELogModule)250, (ELogAuthor)65, "当前机型没有设置默认画质", new ReadOnlySpan<(string, object)>(("当前机型", (object)GameSettingsDeviceRender.Instance.DeviceType)));
		}
		else
		{
			AssignCacheValueByDeviceRenderFeature(defaultDeviceRenderFeature.Value, EGameSettingsInitSourceType.RenderFeatureDefaultConfig);
		}
	}

	private void CacheInitDataFromCustomOverrideDefault()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		ValidInitValueSourceCache.GetValueOrDefault(EFunction.KeyboardLockEnemyMode)?.CacheValue(OneOf<int, float, double>.op_Implicit(1), EGameSettingsInitSourceType.CustomOverrideDefault);
		ValidInitValueSourceCache.GetValueOrDefault(EFunction.GamepadLockEnemyMode)?.CacheValue(OneOf<int, float, double>.op_Implicit(1), EGameSettingsInitSourceType.CustomOverrideDefault);
		int num = 0;
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<EFunction, MenuConfig>((IReadOnlyDictionary<EFunction, MenuConfig>)ValidApplyConfigMap, EFunction.VegetationDither);
		if (valueOrNull.HasValue)
		{
			MenuConfig value = valueOrNull.Value;
			num = value.OptionsDefault;
		}
		ValidInitValueSourceCache.GetValueOrDefault(EFunction.VegetationDither)?.CacheValue(OneOf<int, float, double>.op_Implicit((!GameSettingsDeviceRender.Instance.ShouldOverrideVegetationDitherDefaultValue()) ? num : 0), EGameSettingsInitSourceType.CustomOverrideDefault);
	}

	private void CacheInitDataFromUserSettingIni()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected I4, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected I4, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		int num = ((gameUserSettings == null) ? 2 : GameSettingsDeviceRender.Instance.GetResolutionIndexByList(gameUserSettings.GetScreenResolution()));
		ValidInitValueSourceCache.GetValueOrDefault(EFunction.RESOLUTION)?.CacheValue(OneOf<int, float, double>.op_Implicit(num), EGameSettingsInitSourceType.UserSettingIni);
		Nullable val = ((gameUserSettings != null) ? new Nullable(gameUserSettings.GetFullscreenMode()) : ((Nullable)null));
		if (val.HasValue)
		{
			EWindowMode val2 = TEnumAsByte<EWindowMode>.op_Implicit(val.Value);
			switch ((int)val2)
			{
			case 0:
				ValidInitValueSourceCache.GetValueOrDefault(EFunction.DISPLAYMODE)?.CacheValue(OneOf<int, float, double>.op_Implicit(0), EGameSettingsInitSourceType.UserSettingIni);
				break;
			case 1:
				ValidInitValueSourceCache.GetValueOrDefault(EFunction.DISPLAYMODE)?.CacheValue(OneOf<int, float, double>.op_Implicit(0), EGameSettingsInitSourceType.UserSettingIni);
				break;
			case 2:
				ValidInitValueSourceCache.GetValueOrDefault(EFunction.DISPLAYMODE)?.CacheValue(OneOf<int, float, double>.op_Implicit(1), EGameSettingsInitSourceType.UserSettingIni);
				break;
			}
		}
		LanguageSystem.Instance.FirstTimeSetLanguage((UObject)(object)GlobalData.World);
		int languageIdByCode = GetLanguageIdByCode(LanguageSystem.Instance.PackageLanguage);
		ESpeechType speechTypeByLanguageType = GetSpeechTypeByLanguageType(languageIdByCode);
		ValidInitValueSourceCache.GetValueOrDefault(EFunction.TEXTLANGUAGE)?.CacheValue(OneOf<int, float, double>.op_Implicit(languageIdByCode), EGameSettingsInitSourceType.UserSettingIni);
		ValidInitValueSourceCache.GetValueOrDefault(EFunction.VOICELANGUAGE)?.CacheValue(OneOf<int, float, double>.op_Implicit((int)speechTypeByLanguageType), EGameSettingsInitSourceType.UserSettingIni);
		int consoleVariableIntValue = UKismetSystemLibrary.GetConsoleVariableIntValue("r.Android.VulkanSetting");
		ValidInitValueSourceCache.GetValueOrDefault(EFunction.Vulkan)?.CacheValue(OneOf<int, float, double>.op_Implicit((((consoleVariableIntValue >= 0) ? consoleVariableIntValue : UKismetSystemLibrary.GetConsoleVariableIntValue("r.Android.DefaultVulkanSetting")) > 0) ? 1 : 0), EGameSettingsInitSourceType.UserSettingIni);
	}

	private void CacheInitDataFromConfigDefault()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<EFunction, MenuConfig> item in ValidApplyConfigMap)
		{
			var (key, val2) = item;
			Nullable val3 = null;
			switch ((ESetType)val2.SetType)
			{
			case ESetType.SLIDER:
				val3 = OneOf<int, float, double>.op_Implicit(val2.SliderDefault);
				break;
			case ESetType.OPTIONS:
				val3 = OneOf<int, float, double>.op_Implicit(val2.OptionsDefault);
				break;
			case ESetType.BUTTON:
				val3 = OneOf<int, float, double>.op_Implicit(val2.OptionsDefault);
				break;
			case ESetType.DROPDOWN:
				val3 = OneOf<int, float, double>.op_Implicit(val2.OptionsDefault);
				break;
			}
			if (val3.HasValue)
			{
				ValidInitValueSourceCache.GetValueOrDefault(key)?.CacheValue(val3.Value, EGameSettingsInitSourceType.GameSettingDefaultConfig);
			}
		}
	}

	private void CacheOverrideForLoadingRangeScale()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (!ValidInitValueSourceCache.TryGetValue(EFunction.LOADINGRANGESCALELEVEL, out GameSettingsInitValueSource value))
		{
			return;
		}
		Nullable initValue = GetInitValue(EFunction.IMAGEQUALITY, isLog: false);
		if (initValue.HasValue)
		{
			float? renderDistanceRecommendation = GameSettingsDeviceRender.Instance.GetRenderDistanceRecommendation(OneOfToInt(initValue.Value));
			if (renderDistanceRecommendation.HasValue)
			{
				value.RefreshCacheValue(OneOf<int, float, double>.op_Implicit(renderDistanceRecommendation.Value), EGameSettingsInitSourceType.RenderFeatureDefaultConfigOverride);
			}
		}
	}

	private int GetLanguageIdByCode(string code)
	{
		LanguageDefine languageDefineByCode = LanguageSystem.Instance.GetLanguageDefineByCode(code);
		if (languageDefineByCode == null)
		{
			Log.Instance.Warn((ELogModule)129, (ELogAuthor)10, "LanguageSystem 未定义此语种", new ReadOnlySpan<(string, object)>(("非法值", (object)code)));
			return GetLanguageIdByCode("en");
		}
		return languageDefineByCode.LanguageType;
	}

	private ESpeechType GetSpeechTypeByLanguageType(int languageType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return LanguageSystem.Instance.GetSpeechTypeByLanguageType((ELanguageType)languageType);
	}

	public bool IsValid(EFunction id, bool allowRebuild = true)
	{
		if (!allowRebuild && ValidApplyConfigMapInternal == null)
		{
			return false;
		}
		return ValidApplyConfigMap.ContainsKey(id);
	}

	public void Initialize()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		ValidInitValueSourceCache.Clear();
		foreach (var (eFunction2, menuCfg) in ValidApplyConfigMap)
		{
			if (!IsButtonSetting(menuCfg))
			{
				ValidInitValueSourceCache[eFunction2] = new GameSettingsInitValueSource(eFunction2);
			}
		}
		CacheInitDataFromOverride();
		CacheInitDataFromLocalStorage();
		CacheInitDataFrom1Dot3();
		CacheInitDataFrom1Dot2();
		CacheInitDataFrom1Dot1();
		CacheInitDataFrom1Dot0();
		CacheInitDataFromRenderFeatureOverride();
		CacheInitDataFromRenderFeatureDefault();
		CacheInitDataFromCustomOverrideDefault();
		CacheInitDataFromUserSettingIni();
		CacheInitDataFromConfigDefault();
		CacheOverrideForLoadingRangeScale();
		if (IsValid(EFunction.DISPLAYMODE) && IsValid(EFunction.RESOLUTION))
		{
			Nullable initValue = GetInitValue(EFunction.DISPLAYMODE, isLog: false);
			if (initValue.HasValue)
			{
				ApplyValue(EFunction.DISPLAYMODE, (int)initValue.Value, EGameSettingsApplyReason.WhenGameStart);
			}
			Nullable initValue2 = GetInitValue(EFunction.RESOLUTION);
			if (initValue2.HasValue && initValue.HasValue && (int)initValue.Value == 1)
			{
				ApplyValue(EFunction.RESOLUTION, (int)initValue2.Value, EGameSettingsApplyReason.WhenGameStart);
			}
		}
		Nullable initValue3 = GetInitValue(EFunction.TEXTLANGUAGE);
		if (IsValid(EFunction.TEXTLANGUAGE) && initValue3.HasValue)
		{
			ApplyValue(EFunction.TEXTLANGUAGE, (int)initValue3.Value, EGameSettingsApplyReason.WhenGameStart);
		}
		Nullable initValue4 = GetInitValue(EFunction.VOICELANGUAGE);
		if (IsValid(EFunction.VOICELANGUAGE) && initValue4.HasValue)
		{
			ApplyValue(EFunction.VOICELANGUAGE, (int)initValue4.Value, EGameSettingsApplyReason.WhenGameStart);
		}
		if (IsValid(EFunction.Vulkan) && !LocalStorage.GetGlobal(ELocalStorageGlobalKey.VulkanChangeFlag, defaultValue: false) && IsVulkanCanaryTestDevice())
		{
			Log.Instance.Info((ELogModule)250, (ELogAuthor)65, "通过灰度测试的设备，强制开启Vulkan", default(ReadOnlySpan<(string, object)>));
			ForceSaveValue(EFunction.Vulkan, 1);
			ForceApplyValue(EFunction.Vulkan, 1, EGameSettingsApplyReason.WhenGameStart);
		}
		if (Info.Instance.IsPcPlatform() && !GameSettingsDeviceRender.Instance.IsShowRayTracingSetting())
		{
			Log.Instance.Info((ELogModule)250, (ELogAuthor)65, "不满足光追条件，强制关闭光追", default(ReadOnlySpan<(string, object)>));
			ForceSaveValue(EFunction.RayTracing, 0);
			ForceSaveValue(EFunction.RayTracedReflection, 0);
			ForceSaveValue(EFunction.RayTracedGI, 0);
			ForceSaveValue(EFunction.RayTracedShadow, 0);
			ForceApplyValue(EFunction.RayTracing, 0, EGameSettingsApplyReason.WhenGameStart);
			ForceApplyValue(EFunction.RayTracedReflection, 0, EGameSettingsApplyReason.WhenGameStart);
			ForceApplyValue(EFunction.RayTracedGI, 0, EGameSettingsApplyReason.WhenGameStart);
			ForceApplyValue(EFunction.RayTracedShadow, 0, EGameSettingsApplyReason.WhenGameStart);
		}
	}

	public void HandleInitDataOnOpenLoading()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		CacheOverrideForRecommendImageQuality();
		CacheOverrideForVulkan();
		CacheOverrideForLoadingRangeScale();
		EFunction key;
		GameSettingsInitValueSource value;
		foreach (KeyValuePair<EFunction, GameSettingsInitValueSource> item in ValidInitValueSourceCache)
		{
			item.Deconstruct(out key, out value);
			EFunction id = key;
			Nullable initValue = GetInitValue(id);
			if (initValue.HasValue)
			{
				if (IsFloatSetting(id))
				{
					SaveValueFloat(id, OneOfToFloat(initValue.Value));
				}
				else
				{
					SaveValue(id, OneOfToInt(initValue.Value));
				}
			}
		}
		foreach (KeyValuePair<EFunction, GameSettingsInitValueSource> item2 in ValidInitValueSourceCache)
		{
			item2.Deconstruct(out key, out value);
			EFunction eFunction = key;
			if (eFunction == EFunction.LOADINGRANGESCALELEVEL)
			{
				continue;
			}
			Nullable initValue2 = GetInitValue(eFunction);
			if (initValue2.HasValue)
			{
				if (IsFloatSetting(eFunction))
				{
					HandleValueChangeFloat(eFunction, OneOfToFloat(initValue2.Value), EGameSettingsApplyReason.WhenLoading);
				}
				else
				{
					HandleValueChange(eFunction, OneOfToInt(initValue2.Value), EGameSettingsApplyReason.WhenLoading);
				}
			}
		}
		if (ValidInitValueSourceCache.ContainsKey(EFunction.LOADINGRANGESCALELEVEL))
		{
			Nullable initValue3 = GetInitValue(EFunction.LOADINGRANGESCALELEVEL);
			if (initValue3.HasValue)
			{
				HandleValueChangeFloat(EFunction.LOADINGRANGESCALELEVEL, OneOfToFloat(initValue3.Value), EGameSettingsApplyReason.WhenLoading);
			}
		}
		InitializeQualityPresetStateIfMissing();
	}

	private static int OneOfToInt(OneOf<int, float, double> value)
	{
		if (value.IsT1)
		{
			return value.AsT1;
		}
		if (value.IsT2)
		{
			return (int)value.AsT2;
		}
		if (value.IsT3)
		{
			return (int)value.AsT3;
		}
		return 0;
	}

	private static float OneOfToFloat(OneOf<int, float, double> value)
	{
		if (value.IsT1)
		{
			return value.AsT1;
		}
		if (value.IsT2)
		{
			return value.AsT2;
		}
		if (value.IsT3)
		{
			return (float)value.AsT3;
		}
		return 0f;
	}

	public bool IsFloatSetting(EFunction id)
	{
		IGameSettings? valueOrDefault = GameSettingsDefine.function2GameSettings.GetValueOrDefault(id);
		if (valueOrDefault == null)
		{
			return false;
		}
		return valueOrDefault.ValueType == EGameSettingsValueType.Float;
	}

	public void Clear()
	{
		ValidApplyConfigMapInternal = null;
	}

	public int? GetCurrentValue(EFunction id, bool isLog = true, bool allowRebuild = true)
	{
		if (!IsValid(id, allowRebuild))
		{
			Log.Instance.Warn((ELogModule)250, (ELogAuthor)65, "在【GetCurrent】一个不符合条件的值", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return null;
		}
		IGameSettings valueOrDefault = GameSettingsDefine.function2GameSettings.GetValueOrDefault(id);
		if (valueOrDefault == null)
		{
			Log.Instance.Error((ELogModule)250, (ELogAuthor)65, "【GetCurrent】当前选项未能获取IGameSettings句柄", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return null;
		}
		object getCallbackOrGlobalKey = valueOrDefault.GetCallbackOrGlobalKey;
		if (getCallbackOrGlobalKey is Func<int> func)
		{
			return func();
		}
		int? global = LocalStorage.GetGlobal<int?>((ELocalStorageGlobalKey)getCallbackOrGlobalKey);
		if (!global.HasValue)
		{
			return null;
		}
		return global.Value;
	}

	private void InitializeQualityPresetStateIfMissing()
	{
		if (LocalStorage.GetGlobal<bool?>(ELocalStorageGlobalKey.IsUsingQualityPreset).HasValue)
		{
			return;
		}
		int? currentValue = GetCurrentValue(EFunction.IMAGEQUALITY, isLog: false);
		if (!currentValue.HasValue)
		{
			return;
		}
		EGameQualitySettingLevel value = (EGameQualitySettingLevel)currentValue.Value;
		if (GameSettingsDeviceRender.Instance.GetDeviceRenderFeature(value).HasValue && (!ValidApplyConfigMap.ContainsKey(EFunction.LOADINGRANGESCALELEVEL) || GameSettingsDeviceRender.Instance.GetRenderDistanceRecommendation(currentValue.Value).HasValue))
		{
			SetIsUsingQualityPreset(CheckIsMatchQualityRecommend(value, (EFunction functionId) => GetCurrentValue(functionId, isLog: false)) && CheckIsMatchFloatRenderRecommend(value, (EFunction functionId) => GetCurrentValueFloat(functionId, isLog: false)));
		}
	}

	public int GetCurrentValueSafely(EFunction id, int defaultValue = 0, bool allowRebuild = true)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		int? currentValue = GetCurrentValue(id, isLog: false, allowRebuild);
		if (currentValue.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("functionId", (int)id);
			buffer[1] = ("value", currentValue);
			instance.Info((ELogModule)250, (ELogAuthor)65, "【GetCurrentValueSafely】使用【Current】", (ReadOnlySpan<(string, object)>)buffer);
			return currentValue.Value;
		}
		currentValue = GetInitValue(id, isLog: false)?.Match<int>((Func<int, int>)((int i) => i), (Func<float, int>)((float f) => (int)f), (Func<double, int>)((double d) => (int)d));
		if (currentValue.HasValue)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("functionId", (int)id);
			buffer2[1] = ("value", currentValue);
			instance2.Info((ELogModule)250, (ELogAuthor)65, "【GetCurrentValueSafely】使用【Init】", (ReadOnlySpan<(string, object)>)buffer2);
			return currentValue.Value;
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("functionId", (int)id);
		buffer3[1] = ("defaultValue", defaultValue);
		instance3.Warn((ELogModule)250, (ELogAuthor)65, "【GetCurrentValueSafely】当前选项不能正确获取数据来源, 使用【缺省值】", (ReadOnlySpan<(string, object)>)buffer3);
		return defaultValue;
	}

	public Nullable GetInitValue(EFunction id, bool isLog = true)
	{
		if (!ValidInitValueSourceCache.TryGetValue(id, out GameSettingsInitValueSource value))
		{
			if (isLog)
			{
				Log.Instance.Error((ELogModule)250, (ELogAuthor)65, "【GetInitValue】当前选项不能正确获取数据来源", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			}
			return null;
		}
		return value.ValidInitValue;
	}

	private bool ApplyValue(EFunction id, int value, EGameSettingsApplyReason reason)
	{
		if (!IsValid(id))
		{
			Log.Instance.Warn((ELogModule)250, (ELogAuthor)65, "在【应用】一个不符合条件的值", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return false;
		}
		Func<int, EGameSettingsApplyReason, bool> applyCallback = GameSettingsDefine.function2GameSettings.GetValueOrDefault(id).ApplyCallback;
		if (applyCallback == null)
		{
			Log.Instance.Info((ELogModule)250, (ELogAuthor)65, "[ApplyValue]该设置项不必应用", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return true;
		}
		return applyCallback(value, reason);
	}

	private bool ForceApplyValue(EFunction id, int value, EGameSettingsApplyReason reason)
	{
		Func<int, EGameSettingsApplyReason, bool> applyCallback = GameSettingsDefine.function2GameSettings.GetValueOrDefault(id).ApplyCallback;
		if (applyCallback == null)
		{
			Log.Instance.Info((ELogModule)250, (ELogAuthor)65, "[ForceApplyValue]该设置项不必应用", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return true;
		}
		return applyCallback(value, reason);
	}

	private bool SaveValue(EFunction id, int value)
	{
		if (!IsValid(id))
		{
			Log.Instance.Warn((ELogModule)250, (ELogAuthor)65, "在【Save】一个不符合条件的值", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return false;
		}
		object getCallbackOrGlobalKey = GameSettingsDefine.function2GameSettings.GetValueOrDefault(id).GetCallbackOrGlobalKey;
		if (getCallbackOrGlobalKey is Func<int>)
		{
			Log.Instance.Warn((ELogModule)250, (ELogAuthor)65, "getter不必【Save】LocalStorage", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return false;
		}
		LocalStorage.SetGlobal((ELocalStorageGlobalKey)getCallbackOrGlobalKey, value);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("functionId", (int)id);
		buffer[1] = ("value", value);
		instance.Info((ELogModule)250, (ELogAuthor)65, "设置项【Save】成功", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	public bool ForceSaveValue(EFunction id, int value)
	{
		object getCallbackOrGlobalKey = GameSettingsDefine.function2GameSettings.GetValueOrDefault(id).GetCallbackOrGlobalKey;
		if (getCallbackOrGlobalKey is Func<int>)
		{
			Log.Instance.Warn((ELogModule)250, (ELogAuthor)65, "getter不必【Force Save】LocalStorage", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return false;
		}
		LocalStorage.SetGlobal((ELocalStorageGlobalKey)getCallbackOrGlobalKey, value);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("functionId", (int)id);
		buffer[1] = ("value", value);
		instance.Info((ELogModule)250, (ELogAuthor)65, "设置项【Force Save】成功", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	private void EnsureLanguagePairSaved(EFunction id)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		EFunction eFunction = EFunction.TEXTLANGUAGE;
		switch (id)
		{
		case EFunction.TEXTLANGUAGE:
			eFunction = EFunction.VOICELANGUAGE;
			break;
		default:
			return;
		case EFunction.VOICELANGUAGE:
			break;
		}
		if (IsValid(eFunction) && !GetCurrentValue(eFunction, isLog: false).HasValue)
		{
			Nullable initValue = GetInitValue(eFunction, isLog: false);
			if (!initValue.HasValue)
			{
				Log.Instance.Warn((ELogModule)250, (ELogAuthor)96, "登录界面态：配对语言项无法取得初始值", new ReadOnlySpan<(string, object)>(("pairedFunctionId", (object)(int)eFunction)));
				return;
			}
			int num = OneOfToInt(initValue.Value);
			SaveValue(eFunction, num);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("functionId", (int)id);
			buffer[1] = ("pairedFunctionId", (int)eFunction);
			buffer[2] = ("pairedValue", num);
			instance.Info((ELogModule)250, (ELogAuthor)96, "登录界面态：补齐配对语言项落盘", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void HandleValueChange(EFunction id, int value, EGameSettingsApplyReason reason)
	{
		if (IsFloatSetting(id))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("functionId", (int)id);
			buffer[1] = ("value", value);
			instance.Error((ELogModule)250, (ELogAuthor)96, "小数设置项不能通过整数接口修改", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			HandleValueChangeCore(id, value, reason);
		}
	}

	public void HandleNumericValueChange(EFunction id, float value, EGameSettingsApplyReason reason)
	{
		if (IsFloatSetting(id))
		{
			HandleValueChangeFloat(id, value, reason);
		}
		else
		{
			HandleValueChange(id, (int)value, reason);
		}
	}

	private void HandleValueChangeCore(EFunction id, int value, EGameSettingsApplyReason reason)
	{
		bool flag = reason == EGameSettingsApplyReason.WhenUi && !IsGameSettingsAppliedOnOpenLoading;
		if (flag)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("functionId", (int)id);
			buffer[1] = ("value", value);
			instance.Info((ELogModule)250, (ELogAuthor)96, "【HandleValueChange】登录界面态：覆盖 InitValueSourceCache", (ReadOnlySpan<(string, object)>)buffer);
			OverrideLoginCacheValue(id, value);
		}
		if (ApplyValue(id, value, reason))
		{
			SaveValue(id, value);
			if (flag)
			{
				EnsureLanguagePairSaved(id);
			}
			EventSystem.Instance.Emit(EEventName.RefreshMenuSetting, id);
			GameSettingsDefine.function2GameSettings.GetValueOrDefault(id).HandleDoneCallback?.Invoke(value, reason);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("functionId", (int)id);
			buffer2[1] = ("value", value);
			buffer2[2] = ("reason", reason);
			instance2.Info((ELogModule)250, (ELogAuthor)65, "设置项【Handle】成功", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			Log.Instance.Warn((ELogModule)250, (ELogAuthor)65, "【HandleValueChange】设置项应用失败", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
		}
	}

	public float? GetCurrentValueFloat(EFunction id, bool isLog = true, bool allowRebuild = true)
	{
		if (!IsValid(id, allowRebuild))
		{
			Log.Instance.Warn((ELogModule)250, (ELogAuthor)65, "在【GetCurrent】一个不符合条件的值", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return null;
		}
		IGameSettings valueOrDefault = GameSettingsDefine.function2GameSettings.GetValueOrDefault(id);
		if (valueOrDefault == null)
		{
			Log.Instance.Error((ELogModule)250, (ELogAuthor)65, "【GetCurrent】当前选项未能获取IGameSettings句柄", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return null;
		}
		object getCallbackOrGlobalKey = valueOrDefault.GetCallbackOrGlobalKey;
		if (getCallbackOrGlobalKey is Func<float> func)
		{
			return func();
		}
		if (getCallbackOrGlobalKey is Func<int> func2)
		{
			return func2();
		}
		float? global = LocalStorage.GetGlobal<float?>((ELocalStorageGlobalKey)getCallbackOrGlobalKey);
		if (!global.HasValue)
		{
			if (isLog)
			{
				Log.Instance.Error((ELogModule)250, (ELogAuthor)65, "【GetCurrent】当前选项未被保存在LocalStorage中", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			}
			return null;
		}
		return global.Value;
	}

	public float GetCurrentValueSafelyFloat(EFunction id, float defaultValue = 0f, bool allowRebuild = true)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		float? currentValueFloat = GetCurrentValueFloat(id, isLog: false, allowRebuild);
		if (currentValueFloat.HasValue)
		{
			return currentValueFloat.Value;
		}
		float? num = GetInitValue(id, isLog: false)?.Match<float>((Func<int, float>)((int i) => i), (Func<float, float>)((float f) => f), (Func<double, float>)((double d) => (float)d));
		if (num.HasValue)
		{
			return num.Value;
		}
		return defaultValue;
	}

	private bool ApplyValueFloat(EFunction id, float value, EGameSettingsApplyReason reason)
	{
		if (!IsValid(id))
		{
			Log.Instance.Warn((ELogModule)250, (ELogAuthor)65, "在【应用】一个不符合条件的值", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return false;
		}
		Func<float, EGameSettingsApplyReason, bool> applyCallbackFloat = GameSettingsDefine.function2GameSettings.GetValueOrDefault(id).ApplyCallbackFloat;
		if (applyCallbackFloat == null)
		{
			Log.Instance.Info((ELogModule)250, (ELogAuthor)65, "[ApplyValue]该设置项不必应用", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return true;
		}
		return applyCallbackFloat(value, reason);
	}

	private bool SaveValueFloat(EFunction id, float value)
	{
		if (!IsValid(id))
		{
			Log.Instance.Warn((ELogModule)250, (ELogAuthor)65, "在【Save】一个不符合条件的值", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return false;
		}
		object getCallbackOrGlobalKey = GameSettingsDefine.function2GameSettings.GetValueOrDefault(id).GetCallbackOrGlobalKey;
		if (getCallbackOrGlobalKey is Delegate)
		{
			Log.Instance.Warn((ELogModule)250, (ELogAuthor)65, "getter不必【Save】LocalStorage", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
			return false;
		}
		if (id == EFunction.LOADINGRANGESCALELEVEL)
		{
			value = GameSettingsDeviceRender.NormalizeRenderDistanceValue(value);
		}
		LocalStorage.SetGlobal((ELocalStorageGlobalKey)getCallbackOrGlobalKey, value);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("functionId", (int)id);
		buffer[1] = ("value", value);
		instance.Info((ELogModule)250, (ELogAuthor)65, "设置项【Save】成功", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	public void HandleValueChangeFloat(EFunction id, float value, EGameSettingsApplyReason reason)
	{
		if (!IsFloatSetting(id))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("functionId", (int)id);
			buffer[1] = ("value", value);
			instance.Error((ELogModule)250, (ELogAuthor)96, "整数设置项不能通过小数接口修改", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			if (id == EFunction.LOADINGRANGESCALELEVEL && IsValid(id))
			{
				value = GameSettingsDeviceRender.NormalizeRenderDistanceValue(value);
			}
			HandleValueChangeFloatCore(id, value, reason);
		}
	}

	private void HandleValueChangeFloatCore(EFunction id, float value, EGameSettingsApplyReason reason)
	{
		if (reason == EGameSettingsApplyReason.WhenUi && !IsGameSettingsAppliedOnOpenLoading)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("functionId", (int)id);
			buffer[1] = ("value", value);
			instance.Info((ELogModule)250, (ELogAuthor)96, "【HandleValueChange】登录界面态：覆盖 InitValueSourceCache", (ReadOnlySpan<(string, object)>)buffer);
			OverrideLoginCacheValue(id, value);
		}
		if (ApplyValueFloat(id, value, reason))
		{
			SaveValueFloat(id, value);
			EventSystem.Instance.Emit(EEventName.RefreshMenuSetting, id);
			GameSettingsDefine.function2GameSettings.GetValueOrDefault(id).HandleDoneCallbackFloat?.Invoke(value, reason);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("functionId", (int)id);
			buffer2[1] = ("value", value);
			buffer2[2] = ("reason", reason);
			instance2.Info((ELogModule)250, (ELogAuthor)65, "设置项【Handle】成功", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			Log.Instance.Warn((ELogModule)250, (ELogAuthor)65, "【HandleValueChange】设置项应用失败", new ReadOnlySpan<(string, object)>(("functionId", (object)(int)id)));
		}
	}

	public bool ReApply(EFunction id, EGameSettingsApplyReason reason = EGameSettingsApplyReason.AnyTime, bool isLog = true)
	{
		if (IsFloatSetting(id))
		{
			float currentValueSafelyFloat = GetCurrentValueSafelyFloat(id);
			return ApplyValueFloat(id, currentValueSafelyFloat, reason);
		}
		int currentValueSafely = GetCurrentValueSafely(id);
		return ApplyValue(id, currentValueSafely, reason);
	}

	public string? DumpValue(EFunction id)
	{
		return GameSettingsDefine.function2GameSettings.GetValueOrDefault(id).DumpCallback?.Invoke();
	}

	public string GetAudioCodeById(int type)
	{
		LanguageDefine languageDefineByType = LanguageSystem.Instance.GetLanguageDefineByType(type);
		if (languageDefineByType == null)
		{
			Log.Instance.Error((ELogModule)129, (ELogAuthor)31, "LanguageSystem 未定义此语种", new ReadOnlySpan<(string, object)>(("非法值", (object)type)));
			return "en";
		}
		return languageDefineByType.AudioCode;
	}

	public string GetLanguageCodeById(int type)
	{
		LanguageDefine languageDefineByType = LanguageSystem.Instance.GetLanguageDefineByType(type);
		if (languageDefineByType == null)
		{
			Log.Instance.Error((ELogModule)129, (ELogAuthor)10, "LanguageSystem 未定义此语种", new ReadOnlySpan<(string, object)>(("非法值", (object)type)));
			return "en";
		}
		return languageDefineByType.LanguageCode;
	}

	public bool CheckIsMatchQualityRecommend(EGameQualitySettingLevel quality, Func<EFunction, int?> valueGetter)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Nullable deviceRenderFeature = GameSettingsDeviceRender.Instance.GetDeviceRenderFeature(quality);
		if (!deviceRenderFeature.HasValue)
		{
			Log.Instance.Warn((ELogModule)250, (ELogAuthor)37, $"[GameSettingsManager::CheckIsMatchQualityRecommend] no device render feature for quality={quality}, return false", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		DeviceRenderFeature value = deviceRenderFeature.Value;
		foreach (var (eFunction2, num2) in GameSettingsDeviceRender.Instance.GetOtherChangedValue(value))
		{
			if ((eFunction2 == EFunction.MOBILERESOLUTION && !Info.Instance.IsMobilePlatform()) || (eFunction2 == EFunction.PCVSYNC && !Info.Instance.IsPcOrGamepadPlatform()) || (eFunction2 == EFunction.VOLUMEFOG && Info.Instance.IsMacPlatform()) || (eFunction2 == EFunction.NPCDENSITY && UKuroStaticLibrary.IsLowMemoryDevice()))
			{
				continue;
			}
			switch (eFunction2)
			{
			case EFunction.SUPERRESOLUTION:
				if (Info.Instance.IsWindowsPlatform())
				{
					EFunction superResolutionId = EFunction.SUPERRESOLUTION;
					EFunction qualityId = EFunction.SUPERRESOLUTION;
					int qualityValue = num2;
					(superResolutionId, qualityId, qualityValue) = GameSettingsDeviceRender.Instance.MapSuperResolutionRecommendValue(superResolutionId, qualityId, qualityValue);
					if (valueGetter(superResolutionId).GetValueOrDefault() == 0)
					{
						Log.Instance.Info((ELogModule)250, (ELogAuthor)96, "画质相关项被手动修改过：未开启超级分辨率", new ReadOnlySpan<(string, object)>(("superResolutionId", (object)superResolutionId)));
						return false;
					}
					int valueOrDefault = valueGetter(qualityId).GetValueOrDefault();
					if (qualityValue != valueOrDefault)
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
						buffer2[0] = ("superResolutionId", superResolutionId);
						buffer2[1] = ("qualityId", qualityId);
						buffer2[2] = ("target value", qualityValue);
						buffer2[3] = ("current value", valueOrDefault);
						instance2.Info((ELogModule)250, (ELogAuthor)96, "画质相关项被手动修改过：超级分辨率质量档位", (ReadOnlySpan<(string, object)>)buffer2);
						return false;
					}
				}
				break;
			default:
			{
				int? num3 = valueGetter(eFunction2);
				if (num3.HasValue && num2 != num3)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("functionId", (int)eFunction2);
					buffer[1] = ("target value", num2);
					instance.Info((ELogModule)250, (ELogAuthor)96, "画质相关项被手动修改过", (ReadOnlySpan<(string, object)>)buffer);
					return false;
				}
				break;
			}
			case EFunction.AnisoLevel:
			case EFunction.RayTracing:
				break;
			}
		}
		return true;
	}

	public bool CheckIsMatchFloatRenderRecommend(EGameQualitySettingLevel quality, Func<EFunction, float?> valueGetter)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable deviceRenderFeature = GameSettingsDeviceRender.Instance.GetDeviceRenderFeature(quality);
		if (!deviceRenderFeature.HasValue)
		{
			return false;
		}
		foreach (var (eFunction2, num2) in GameSettingsDeviceRender.Instance.GetOtherChangedFloatValue(deviceRenderFeature.Value))
		{
			if (!ValidApplyConfigMap.ContainsKey(eFunction2))
			{
				continue;
			}
			float? num3 = valueGetter(eFunction2);
			if (!num3.HasValue)
			{
				return false;
			}
			if (eFunction2 == EFunction.LOADINGRANGESCALELEVEL)
			{
				if (GameSettingsDeviceRender.GetRenderDistanceStepIndex(num3.Value) != GameSettingsDeviceRender.GetRenderDistanceStepIndex(num2))
				{
					return false;
				}
			}
			else if (Math.Abs(num3.Value - num2) > 0.0001f)
			{
				return false;
			}
		}
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		GameSettingsManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static GameSettingsManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
