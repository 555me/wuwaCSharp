using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.GameSettings;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Launcher;
using CSharpScript.Launcher.Platform;
using UnrealEngine;

public class GameSettingsDeviceRender : Singleton
{
	private const string KuroFITranslucentLightingModeCVar = "r.KuroFI.TranslucentLightingMode";

	private const string KuroFIEnableSingleOcclusionBloomReplaceCVar = "r.KuroFI.EnableSingleOcclusionBloomReplace";

	private Dictionary<int, DeviceRenderFeature>? DeviceRenderFeatureCfgMapInternal;

	private int? RecommendQualityLvInternal;

	private int DevicePhysicalGbRam;

	public int DeviceVideoGbRam;

	public int CPUFrequency;

	public int CPUCores;

	public int CPUCoresIncludingHyperthreads;

	public string CPUBrand = "";

	public bool IsSupportedAFME;

	public string DriverDate = "Unknown";

	public string DriverVersion = "Unknown";

	public string AdapterDriverVersion = "Unknown";

	public string WindowsVersion = "Unknown";

	public bool IsSSDDevice;

	public bool IsAdreno;

	public bool IsXuanJie;

	private string MobileDeviceModel = "";

	private string MobileDeviceMake = "";

	private string VendorName = "";

	private string DeviceName = "";

	private string BaseProfileName = "";

	public int DeviceScore;

	public int LowMemoryDeviceMark;

	private bool IsBrokenGLPacingDevice;

	private string RHIName = "";

	private int HardwareLevel;

	public EGameDeviceType DeviceType = EGameDeviceType.PC_HIGH;

	private EGameQualityRange QualityRange = EGameQualityRange.One2Three;

	private EGameQualitySettingLevel? RecommendQualityDeviceCap;

	private bool EnableVolumeFog = true;

	private Nullable DefaultResolution;

	private TArray<FIntPoint> ResolutionListRef;

	private int FrameRateTemploary;

	private int FrameRateInternal;

	private bool DLSSGEnable;

	private int DLSSGMode;

	private bool AFMEEnable;

	private bool AFMERunning;

	private string? ProfileNameCache;

	private float FrameSecondsInternal;

	private readonly HashSet<string> ReduceCsmReasonSet = new HashSet<string>();

	private int XessEnabled;

	private int XefgMode;

	private readonly Dictionary<string, int> XefgDisableTemporaryKeys = new Dictionary<string, int>();

	public Dictionary<string, IPerformanceLimitConfig> PerformanceLimitRunning = new Dictionary<string, IPerformanceLimitConfig>();

	public int InCacheSceneColorMode;

	private readonly Dictionary<EFunction, int> renderFeatureValueBuffer = new Dictionary<EFunction, int>();

	private List<DeviceRenderFeature>? RenderDistanceFeatures;

	private EGameDeviceType? RenderDistanceDeviceType;

	private EGameDeviceType? RenderDistanceTestDeviceId;

	private const int RenderDistanceExtensionPositionCount = 2;

	private bool? IsSteamDeckInternal;

	private readonly Dictionary<string, int> DLSSGDisalbeTemporaryKeys = new Dictionary<string, int>();

	private readonly Dictionary<string, int> AFMEDisalbeTemporaryKeys = new Dictionary<string, int>();

	private readonly Dictionary<string, EFFXFIApplyMode> FFXFIDisableTemporaryReasons = new Dictionary<string, EFFXFIApplyMode>();

	private Dictionary<string, int> TemporaryIntCVars = new Dictionary<string, int>();

	private static GameSettingsDeviceRender? _instance;

	private Dictionary<int, DeviceRenderFeature>? DeviceRenderFeatureCfgMap
	{
		get
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			if (DeviceRenderFeatureCfgMapInternal == null)
			{
				IReadOnlyList<DeviceRenderFeature> deviceRenderFeatureConfigListByDeviceId = GameSettingsConfig.Instance.GetDeviceRenderFeatureConfigListByDeviceId((int)DeviceType);
				if (deviceRenderFeatureConfigListByDeviceId == null)
				{
					Log.Instance.Error((ELogModule)250, (ELogAuthor)65, "当前机型未定义RenderFeature", new ReadOnlySpan<(string, object)>(("deviceType", (object)DeviceType.ToString())));
					return null;
				}
				DeviceRenderFeatureCfgMapInternal = new Dictionary<int, DeviceRenderFeature>();
				foreach (DeviceRenderFeature item in deviceRenderFeatureConfigListByDeviceId)
				{
					DeviceRenderFeature current = item;
					DeviceRenderFeatureCfgMapInternal[current.QualityType] = current;
				}
			}
			return DeviceRenderFeatureCfgMapInternal;
		}
	}

	private int? RecommendQualityLv
	{
		get
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			if (!RecommendQualityLvInternal.HasValue)
			{
				IReadOnlyList<DeviceRenderFeature> deviceRenderFeatureConfigListByDeviceId = GameSettingsConfig.Instance.GetDeviceRenderFeatureConfigListByDeviceId((int)DeviceType);
				if (deviceRenderFeatureConfigListByDeviceId == null)
				{
					Log.Instance.Error((ELogModule)250, (ELogAuthor)65, "当前机型未定义RenderFeature", new ReadOnlySpan<(string, object)>(("deviceType", (object)DeviceType.ToString())));
					return null;
				}
				foreach (DeviceRenderFeature item in deviceRenderFeatureConfigListByDeviceId)
				{
					DeviceRenderFeature current = item;
					if (current.DefaultQuality == 1)
					{
						RecommendQualityLvInternal = current.QualityType;
						break;
					}
				}
			}
			return RecommendQualityLvInternal;
		}
	}

	public EGameQualitySettingLevel GameQualitySettingLevel => (EGameQualitySettingLevel)GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.IMAGEQUALITY, 2);

	public int PhysicalGBRam => DevicePhysicalGbRam;

	private int[] FrameRateListAndroid
	{
		get
		{
			if (IsRedMagicLow())
			{
				return GameSettingsDeviceRenderDefine.FrameRateListAndroidForRedMagicLow;
			}
			if (IsRedMagicHigh())
			{
				return GameSettingsDeviceRenderDefine.FrameRateListAndroidForRedMagic;
			}
			return GameSettingsDeviceRenderDefine.FrameRateListAndroid;
		}
	}

	public int FrameRate => FrameRateInternal;

	public float FrameSeconds => FrameSecondsInternal;

	public bool IsFrameRateTemporaryLocked => FrameRateTemploary > 0;

	public static GameSettingsDeviceRender Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameSettingsDeviceRender();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private bool IsSpecificMobileGpuByProfile(string keyword, bool fullMatch)
	{
		if (ProfileNameCache == null)
		{
			ProfileNameCache = UKuroRenderingRuntimeBPPluginBPLibrary.GetDeviceProfileProfileName();
		}
		if (fullMatch)
		{
			return keyword == ProfileNameCache;
		}
		return ProfileNameCache.Contains(keyword);
	}

	public bool IsTargetBaseProfile(string keyword, bool fullMatch)
	{
		if (fullMatch)
		{
			return keyword == BaseProfileName;
		}
		return BaseProfileName.Contains(keyword);
	}

	public void InitializeBaseInfo()
	{
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Expected I4, but got Unknown
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		DevicePhysicalGbRam = UKuroRenderingRuntimeBPPluginBPLibrary.GetPhysicalGBRam();
		DeviceVideoGbRam = ((UKuroStaticLibrary.GetVideoMemoryGB() > 0) ? (UKuroStaticLibrary.GetVideoMemoryGB() + 1) : 0);
		VendorName = UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIVendorName();
		DeviceName = UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIDeviceName();
		BaseProfileName = UKuroRenderingRuntimeBPPluginBPLibrary.GetDeviceProfileBaseProfileName();
		DeviceScore = UKuroRenderingRuntimeBPPluginBPLibrary.GetDeviceProfileDeviceScore();
		RHIName = UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName();
		HardwareLevel = UKuroRenderingRuntimeBPPluginBPLibrary.GetDeviceHardwareLevel();
		DriverDate = UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIDriverDate();
		DriverVersion = UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIDriverVersion();
		AdapterDriverVersion = UKuroRenderingRuntimeBPPluginBPLibrary.GetAdapterUserDriverVersion();
		WindowsVersion = UKuroRenderingRuntimeBPPluginBPLibrary.GetWindowsVersion();
		IsSSDDevice = UKuroRenderingRuntimeBPPluginBPLibrary.IsSSDDevice();
		IsAdreno = IsSpecificMobileGpuByProfile("Adreno", fullMatch: false);
		IsXuanJie = IsSpecificMobileGpuByProfile("Xiaomi_O1", fullMatch: true);
		MobileDeviceModel = UKuroRenderingRuntimeBPPluginBPLibrary.GetMobileDeviceModel();
		MobileDeviceMake = UKuroRenderingRuntimeBPPluginBPLibrary.GetMobileDeviceMake();
		CPUFrequency = UKuroRenderingRuntimeBPPluginBPLibrary.GetCPUFrequency();
		CPUCores = UKuroRenderingRuntimeBPPluginBPLibrary.GetCPUCores();
		CPUCoresIncludingHyperthreads = UKuroRenderingRuntimeBPPluginBPLibrary.GetCPUCoresIncludingHyperthreads();
		CPUBrand = UKuroRenderingRuntimeBPPluginBPLibrary.GetCPUBrand();
		IsSupportedAFME = UKismetRenderingLibrary.IsSupportedAFME();
		LowMemoryDeviceMark = UKismetSystemLibrary.GetConsoleVariableIntValue("memory.LowMemoryDeviceMark");
		if (UKuroFFXFSR3BlueprintLibrary.IsSupported())
		{
			UKuroFFXFSR3BlueprintLibrary.DumpAMDGPUInfos();
			if (IsFFXFISupported())
			{
				EventSystem.Instance.Add(EEventName.OnStartLoadingState, (Action)TempDisableFFXFIWhenLoading);
				EventSystem.Instance.Add(EEventName.OnFinishLoadingState, (Action)RecoverFFXFITempStateWhenLoading);
				EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, TempDisableFFXFIWhenSeqC);
				EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, RecoverFFXFITempStateFromSeqC);
			}
		}
		if (Info.Instance.IsMobilePlatform() && IsVulkanRHI() == 0 && MobileDeviceMake.Contains("Xiaomi"))
		{
			IsBrokenGLPacingDevice = true;
		}
		if (Platform.Instance.IsMobilePlatform())
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Mobile.UseClusteredDeferredShading -1", (APlayerController)null);
			if (IsVulkanRHI() != 0)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.LGUI.CreateMeshSectionOptTrans true", (APlayerController)null);
			}
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Mobile.UseClusteredDeferredShading 2", (APlayerController)null);
		}
		if (Platform.Instance.IsIOSPlatform())
		{
			DeviceType = EGameDeviceType.IOS_LOW;
			if (DeviceScore < 150)
			{
				DeviceType = EGameDeviceType.IOS_LOWEST;
			}
			else if (DeviceScore > 250 && DeviceScore < 360)
			{
				DeviceType = EGameDeviceType.IOS_MIDDLE;
			}
			else if (DeviceScore >= 360)
			{
				DeviceType = EGameDeviceType.IOS_HIGH;
			}
			else if (DeviceScore >= 650)
			{
				DeviceType = EGameDeviceType.IOS_VERY_HIGH;
			}
			if (UKuroStaticLibrary.IsLowMemoryDevice())
			{
				DeviceType = EGameDeviceType.IOS_LOWEST;
			}
		}
		else if (Platform.Instance.IsAndroidPlatform() || (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetWorldFeatureLevel((UObject)(object)GlobalData.World) == 0)
		{
			if (BaseProfileName == "Android_Lowest")
			{
				DeviceType = EGameDeviceType.ANDROID_LOWEST;
			}
			else if (BaseProfileName == "Android_Low")
			{
				DeviceType = EGameDeviceType.ANDROID_LOW;
			}
			else if (BaseProfileName == "Android_Mid")
			{
				DeviceType = EGameDeviceType.ANDROID_MIDDLE;
			}
			else if (BaseProfileName == "Android_High")
			{
				DeviceType = EGameDeviceType.ANDROID_HIGH;
			}
			else if (BaseProfileName == "Android_VeryHigh")
			{
				DeviceType = EGameDeviceType.ANDROID_VERY_HIGH;
			}
			else
			{
				DeviceType = EGameDeviceType.ANDROID_LOW;
			}
			if (UKuroStaticLibrary.IsLowMemoryDevice())
			{
				DeviceType = EGameDeviceType.ANDROID_LOWEST;
			}
			if (!IsHuaweiAndroid() && !IsMaliNewSocOrXclipseOrPowerVR() && IsVulkanRHI() == 0)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.HZBOcclusion 2", (APlayerController)null);
			}
		}
		else if (Platform.Instance.IsPs5Platform())
		{
			DeviceType = EGameDeviceType.PS;
		}
		else if (Platform.Instance.IsXSXPlatform())
		{
			DeviceType = EGameDeviceType.XBox;
		}
		else if (Platform.Instance.IsMacPlatform())
		{
			if (BaseProfileName == "Mac_Low")
			{
				DeviceType = EGameDeviceType.PC_LOWEST;
			}
			else if (BaseProfileName == "Mac_Mid")
			{
				DeviceType = EGameDeviceType.PC_LOW;
			}
			else if (BaseProfileName == "Mac_High")
			{
				DeviceType = EGameDeviceType.PC_LOW;
			}
			else if (BaseProfileName == "Mac_VeryHigh")
			{
				DeviceType = EGameDeviceType.PC_MIDDLE;
				DeviceScore = 550;
			}
			else
			{
				DeviceType = EGameDeviceType.PC_MIDDLE;
			}
		}
		else if (Platform.Instance.IsCloudGame())
		{
			DeviceType = EGameDeviceType.CLOUD_GAME;
		}
		else if (BaseProfileName == "Windows_Lowest")
		{
			DeviceType = EGameDeviceType.PC_LOWEST;
		}
		else if (BaseProfileName == "Windows_Low")
		{
			DeviceType = EGameDeviceType.PC_LOW;
		}
		else if (BaseProfileName == "Windows_Mid")
		{
			DeviceType = EGameDeviceType.PC_MIDDLE;
		}
		else if (BaseProfileName == "Windows_High")
		{
			DeviceType = EGameDeviceType.PC_HIGH;
		}
		else if (BaseProfileName == "Windows_VeryHigh")
		{
			DeviceType = EGameDeviceType.PC_VERY_HIGH;
		}
		else if (BaseProfileName == "Windows_Highest")
		{
			DeviceType = EGameDeviceType.PC_HIGHEST;
		}
		else if (BaseProfileName == "Windows")
		{
			DeviceType = EGameDeviceType.PC_HIGH;
		}
		else
		{
			DeviceType = EGameDeviceType.PC_MIDDLE;
		}
		UpdateQualityRange();
		int num = (int)RemoteInfo.Instance.ActiveTier;
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(839, num.ToString());
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray20<(string, object)> buffer = default;
		buffer[0] = ("VendorName", VendorName);
		buffer[1] = ("CPUBrand", CPUBrand);
		buffer[2] = ("DeviceName", DeviceName);
		buffer[3] = ("BaseProfileName", BaseProfileName);
		buffer[4] = ("DriverDate", DriverDate);
		buffer[5] = ("DriverVersion", DriverVersion);
		buffer[6] = ("AdapterDriverVersion", AdapterDriverVersion);
		buffer[7] = ("PhysicalGBRam", DevicePhysicalGbRam.ToString());
		buffer[8] = ("VideoGbRam", DeviceVideoGbRam.ToString());
		buffer[9] = ("DeviceScore", DeviceScore.ToString());
		buffer[10] = ("RHIName", RHIName);
		buffer[11] = ("WindowsVersion", WindowsVersion);
		buffer[12] = ("IsSSDDevice", IsSSDDevice.ToString());
		buffer[13] = ("HardwareLevel", HardwareLevel.ToString());
		buffer[14] = ("DeviceType", DeviceType.ToString());
		buffer[15] = ("ResourceQualityTier", num.ToString());
		buffer[16] = ("QualityRange", QualityRange.ToString());
		buffer[17] = ("platform", ((object)Platform.Instance.Type/*cast due to constrained. prefix*/).ToString());
		buffer[18] = ("MobileDeviceModel", MobileDeviceModel);
		buffer[19] = ("LowMemoryDeviceMark", LowMemoryDeviceMark.ToString());
		instance.Info((ELogModule)24, (ELogAuthor)65, "初始化当前设备基本信息", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void Initialize()
	{
		EventSystem.Instance.Emit(EEventName.AfterGameQualitySettingsManagerInitialize);
	}

	public void Clear()
	{
		CancelAllPerformanceLimit();
	}

	public bool IsDriverNeedUpdate()
	{
		string pattern = "(\\d{1,2})-(\\d{1,2})-(\\d{4})";
		Match match = Regex.Match(DriverDate, pattern);
		if (IsNvidiaGPU() && GetRTXSeriesNumber(DeviceName) >= 3000)
		{
			if (match.Success && new DateTime(int.Parse(match.Groups[3].Value), int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value)) < DateTimeOffset.FromUnixTimeMilliseconds((long)TimeUtil.Instance.GetServerTimeStamp()).LocalDateTime.AddMonths(-6))
			{
				return true;
			}
		}
		else if (match.Success && int.Parse(match.Groups[3].Value) < 2023)
		{
			return true;
		}
		return !UKuroRenderingRuntimeBPPluginBPLibrary.GetDriverValid();
	}

	public bool IsDriverNeedUpdateForRayTracing()
	{
		string pattern = "(\\d{1,2})-(\\d{1,2})-(\\d{4})";
		Match match = Regex.Match(DriverDate, pattern);
		if (match.Success)
		{
			int num = int.Parse(match.Groups[3].Value);
			int num2 = int.Parse(match.Groups[1].Value);
			int num3 = int.Parse(match.Groups[2].Value);
			if (num < 2024)
			{
				return true;
			}
			if (num == 2024 && num2 < 6)
			{
				return true;
			}
			if (num == 2024 && num2 == 6 && num3 < 4)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsDriverNeedUpdateForRayTracingAMD9000()
	{
		string pattern = "(\\d{1,2})-(\\d{1,2})-(\\d{4})";
		Match match = Regex.Match(DriverDate, pattern);
		if (match.Success)
		{
			int num = int.Parse(match.Groups[3].Value);
			int num2 = int.Parse(match.Groups[1].Value);
			int num3 = int.Parse(match.Groups[2].Value);
			if (num < 2025)
			{
				return true;
			}
			if (num == 2025 && num2 < 10)
			{
				return true;
			}
			if (num == 2025 && num2 == 10 && num3 < 25)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsDxr1_1NotSupported()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		return (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetRayTracingSupportedType() == 1;
	}

	private void UpdateQualityRange()
	{
		EGameDeviceType eGameDeviceType = DeviceType;
		RecommendQualityDeviceCap = null;
		if (eGameDeviceType == EGameDeviceType.PC_HIGHEST && !GameSettingsManager.Instance.IsPcHighestDevice())
		{
			eGameDeviceType = EGameDeviceType.PC_HIGH;
			RecommendQualityDeviceCap = EGameQualitySettingLevel.High;
		}
		switch (eGameDeviceType)
		{
		case EGameDeviceType.PC_HIGHEST:
			QualityRange = EGameQualityRange.Three2Five;
			break;
		case EGameDeviceType.PC_VERY_HIGH:
		case EGameDeviceType.ANDROID_VERY_HIGH:
		case EGameDeviceType.IOS_VERY_HIGH:
			QualityRange = EGameQualityRange.Two2Four;
			break;
		case EGameDeviceType.PC_HIGH:
			QualityRange = EGameQualityRange.One2Three;
			break;
		case EGameDeviceType.PC_MIDDLE:
		case EGameDeviceType.ANDROID_MIDDLE:
		case EGameDeviceType.ANDROID_HIGH:
		case EGameDeviceType.IOS_MIDDLE:
		case EGameDeviceType.IOS_HIGH:
			QualityRange = EGameQualityRange.One2Three;
			break;
		case EGameDeviceType.PS:
		case EGameDeviceType.XBox:
			QualityRange = EGameQualityRange.Zero2One;
			break;
		case EGameDeviceType.CLOUD_GAME:
			QualityRange = EGameQualityRange.One;
			break;
		default:
			QualityRange = EGameQualityRange.Zero2Two;
			break;
		case EGameDeviceType.PC_LOWEST:
		case EGameDeviceType.PC_LOW:
		case EGameDeviceType.ANDROID_LOWEST:
		case EGameDeviceType.ANDROID_LOW:
		case EGameDeviceType.IOS_LOWEST:
		case EGameDeviceType.IOS_LOW:
			break;
		}
	}

	public Nullable GetDeviceRenderFeature(EGameQualitySettingLevel qualityLevel)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (DeviceRenderFeatureCfgMap != null && DeviceRenderFeatureCfgMap.TryGetValue((int)qualityLevel, out var value))
		{
			return value;
		}
		if (GameSettingsManager.Instance.IsImageQualityUnlockedForTesting())
		{
			EGameDeviceType? imageQualityTestDeviceId = GetImageQualityTestDeviceId();
			IReadOnlyList<DeviceRenderFeature> readOnlyList = ((!imageQualityTestDeviceId.HasValue) ? null : GameSettingsConfig.Instance.GetDeviceRenderFeatureConfigListByDeviceId((int)imageQualityTestDeviceId.Value));
			if (readOnlyList != null)
			{
				foreach (DeviceRenderFeature item in readOnlyList)
				{
					DeviceRenderFeature current = item;
					if (current.QualityType == (int)qualityLevel)
					{
						return current;
					}
				}
			}
		}
		return null;
	}

	public EGameDeviceType? GetImageQualityTestDeviceId()
	{
		if (!GameSettingsManager.Instance.CanUnlockImageQualityForTesting())
		{
			return null;
		}
		if (Info.Instance.IsIosPlatform())
		{
			return EGameDeviceType.IOS_VERY_HIGH;
		}
		if (Info.Instance.IsMobilePlatform())
		{
			return EGameDeviceType.ANDROID_VERY_HIGH;
		}
		if (DeviceType >= EGameDeviceType.IOS_LOWEST && DeviceType <= EGameDeviceType.IOS_VERY_HIGH)
		{
			return EGameDeviceType.IOS_VERY_HIGH;
		}
		if (DeviceType >= EGameDeviceType.ANDROID_LOWEST && DeviceType <= EGameDeviceType.ANDROID_VERY_HIGH)
		{
			return EGameDeviceType.ANDROID_VERY_HIGH;
		}
		return EGameDeviceType.PC_MIDDLE;
	}

	public Nullable GetCurrentDeviceRenderFeature()
	{
		return GetDeviceRenderFeature(GameQualitySettingLevel);
	}

	public Nullable GetDefaultDeviceRenderFeature()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (DeviceRenderFeatureCfgMap != null)
		{
			foreach (KeyValuePair<int, DeviceRenderFeature> item in DeviceRenderFeatureCfgMap)
			{
				DeviceRenderFeature value = item.Value;
				if (value.DefaultQuality == 1)
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	public (EFunction superResolutionId, EFunction qualityId, int qualityValue) MapSuperResolutionRecommendValue(EFunction superResolutionId, EFunction qualityId, int qualityValue)
	{
		EFunction eFunction = superResolutionId;
		EFunction eFunction2 = qualityId;
		int item = qualityValue;
		if (IsDlssGpuDevice())
		{
			eFunction = EFunction.NVIDIADLSS;
			eFunction2 = EFunction.NVIDIADLSSQUALITY;
			item = 99;
		}
		else if (IsXess2Supported())
		{
			eFunction = EFunction.XESS2;
			eFunction2 = EFunction.XESS2_QUALITY;
		}
		else if (IsFsr3Supported() && !IsFsr3FallbackToFsr())
		{
			eFunction = EFunction.FSR3;
			eFunction2 = EFunction.FSR3_QUALITY;
		}
		else
		{
			eFunction = EFunction.FSR;
			eFunction2 = EFunction.FSR;
			item = 1;
		}
		return (superResolutionId: eFunction, qualityId: eFunction2, qualityValue: item);
	}

	public Dictionary<EFunction, int> GetOtherChangedValue(DeviceRenderFeature targetCfg)
	{
		renderFeatureValueBuffer.Clear();
		renderFeatureValueBuffer[EFunction.HIGHESTFPS] = GetFrameIndexByList(targetCfg.FPS);
		renderFeatureValueBuffer[EFunction.SHADOWQUALITY] = targetCfg.ShadowQuality;
		renderFeatureValueBuffer[EFunction.NIAGARAQUALITY] = targetCfg.FxQuality;
		renderFeatureValueBuffer[EFunction.IMAGEDETAIL] = targetCfg.ImageDetail;
		renderFeatureValueBuffer[EFunction.ANTIALISING] = targetCfg.AntiAliasing;
		renderFeatureValueBuffer[EFunction.SCENEAO] = targetCfg.AO;
		renderFeatureValueBuffer[EFunction.VOLUMEFOG] = targetCfg.VolumeFog;
		renderFeatureValueBuffer[EFunction.VOLUMELIGHT] = targetCfg.VolumeLight;
		renderFeatureValueBuffer[EFunction.MOTIONBLUR] = targetCfg.MotionBlur;
		renderFeatureValueBuffer[EFunction.PCVSYNC] = targetCfg.VSync;
		renderFeatureValueBuffer[EFunction.MOBILERESOLUTION] = targetCfg.ScreenPercentage;
		renderFeatureValueBuffer[EFunction.NPCDENSITY] = targetCfg.NpcDensity;
		renderFeatureValueBuffer[EFunction.VegetationDensity] = targetCfg.VegetationDensity;
		renderFeatureValueBuffer[EFunction.BLOOM] = targetCfg.Bloom;
		renderFeatureValueBuffer[EFunction.SUPERRESOLUTION] = targetCfg.SuperResolution;
		renderFeatureValueBuffer[EFunction.RayTracing] = targetCfg.Raytracing;
		if (Info.Instance.IsPs5Platform())
		{
			renderFeatureValueBuffer[EFunction.PSSR] = 1;
		}
		return renderFeatureValueBuffer;
	}

	private static MenuConfig GetRenderDistanceMenuConfig()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return GameSettingsManager.Instance.ValidApplyConfigMap[EFunction.LOADINGRANGESCALELEVEL];
	}

	public static int GetRenderDistanceMaxStepIndex()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		MenuConfig renderDistanceMenuConfig = GetRenderDistanceMenuConfig();
		decimal num = (decimal)Math.Pow(10.0, renderDistanceMenuConfig.Digits);
		decimal num2 = (decimal)renderDistanceMenuConfig.SliderRange(0);
		return (int)Math.Round(((decimal)renderDistanceMenuConfig.SliderRange(1) - num2) * num, MidpointRounding.AwayFromZero);
	}

	public static int GetRenderDistanceBaseMaxStepIndex()
	{
		return GetRenderDistanceMaxStepIndex() - 2;
	}

	public static int GetRenderDistanceStepIndex(float value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		MenuConfig renderDistanceMenuConfig = GetRenderDistanceMenuConfig();
		float num = renderDistanceMenuConfig.SliderRange(0);
		float num2 = renderDistanceMenuConfig.SliderRange(1);
		float num3 = MathUtils.Instance.Clamp(value, num, num2);
		decimal num4 = (decimal)Math.Pow(10.0, renderDistanceMenuConfig.Digits);
		return (int)Math.Round(((decimal)num3 - (decimal)num) * num4, MidpointRounding.AwayFromZero);
	}

	public static float GetRenderDistanceValueByStepIndex(int stepIndex)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		MenuConfig renderDistanceMenuConfig = GetRenderDistanceMenuConfig();
		decimal num = (decimal)Math.Pow(10.0, renderDistanceMenuConfig.Digits);
		return (float)Math.Round((decimal)renderDistanceMenuConfig.SliderRange(0) + (decimal)stepIndex / num, renderDistanceMenuConfig.Digits, MidpointRounding.AwayFromZero);
	}

	public static float NormalizeRenderDistanceValue(float value)
	{
		return GetRenderDistanceValueByStepIndex(GetRenderDistanceStepIndex(value));
	}

	public static int GetRenderDistanceRecommendStepIndex(int index, int count)
	{
		if (count == 1)
		{
			return 0;
		}
		return (int)Math.Round((double)GetRenderDistanceBaseMaxStepIndex() * (double)index / (double)(count - 1), MidpointRounding.AwayFromZero);
	}

	public static int GetRenderDistanceQualityIndex(int stepIndex, int count)
	{
		for (int num = count - 1; num >= 0; num--)
		{
			if (stepIndex >= GetRenderDistanceRecommendStepIndex(num, count))
			{
				return num;
			}
		}
		return 0;
	}

	public float? GetRenderDistanceRecommendation(int quality)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DeviceRenderFeature> renderDistanceFeatures = GetRenderDistanceFeatures();
		if (renderDistanceFeatures == null)
		{
			return null;
		}
		int index = 0;
		for (int i = 0; i < renderDistanceFeatures.Count; i++)
		{
			DeviceRenderFeature val = renderDistanceFeatures[i];
			if (val.QualityType > quality)
			{
				break;
			}
			index = i;
		}
		return GetRenderDistanceValueByStepIndex(GetRenderDistanceRecommendStepIndex(index, renderDistanceFeatures.Count));
	}

	public float? GetLoadingRangeScaleDefault(DeviceRenderFeature featureCfg)
	{
		return GetRenderDistanceRecommendation(featureCfg.QualityType);
	}

	public Dictionary<EFunction, float> GetOtherChangedFloatValue(DeviceRenderFeature targetCfg)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EFunction, float> dictionary = new Dictionary<EFunction, float>();
		if (GameSettingsManager.Instance.IsValid(EFunction.LOADINGRANGESCALELEVEL, allowRebuild: false))
		{
			float? loadingRangeScaleDefault = GetLoadingRangeScaleDefault(targetCfg);
			if (loadingRangeScaleDefault.HasValue)
			{
				dictionary[EFunction.LOADINGRANGESCALELEVEL] = loadingRangeScaleDefault.Value;
			}
		}
		return dictionary;
	}

	public IReadOnlyList<DeviceRenderFeature>? GetRenderDistanceFeatures()
	{
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		EGameDeviceType? eGameDeviceType = (GameSettingsManager.Instance.IsImageQualityUnlockedForTesting() ? GetImageQualityTestDeviceId() : ((EGameDeviceType?)null));
		if (RenderDistanceFeatures == null || RenderDistanceDeviceType != DeviceType || RenderDistanceTestDeviceId != eGameDeviceType)
		{
			IReadOnlyList<DeviceRenderFeature> deviceRenderFeatureConfigListByDeviceId = GameSettingsConfig.Instance.GetDeviceRenderFeatureConfigListByDeviceId((int)DeviceType);
			if (deviceRenderFeatureConfigListByDeviceId == null || deviceRenderFeatureConfigListByDeviceId.Count == 0)
			{
				Log.Instance.Error((ELogModule)250, (ELogAuthor)126, "渲染距离机型配置查询失败或无配置行", new ReadOnlySpan<(string, object)>(("deviceType", (object)DeviceType.ToString())));
				return null;
			}
			List<DeviceRenderFeature> list = new List<DeviceRenderFeature>(deviceRenderFeatureConfigListByDeviceId);
			if (eGameDeviceType.HasValue)
			{
				IReadOnlyList<DeviceRenderFeature> deviceRenderFeatureConfigListByDeviceId2 = GameSettingsConfig.Instance.GetDeviceRenderFeatureConfigListByDeviceId((int)eGameDeviceType.Value);
				if (deviceRenderFeatureConfigListByDeviceId2 != null)
				{
					HashSet<int> hashSet = new HashSet<int>();
					foreach (DeviceRenderFeature item in list)
					{
						DeviceRenderFeature current = item;
						hashSet.Add(current.QualityType);
					}
					foreach (DeviceRenderFeature item2 in deviceRenderFeatureConfigListByDeviceId2)
					{
						DeviceRenderFeature current2 = item2;
						if (hashSet.Add(current2.QualityType))
						{
							list.Add(current2);
						}
					}
				}
			}
			list.Sort((DeviceRenderFeature left, DeviceRenderFeature right) => left.QualityType.CompareTo(right.QualityType));
			RenderDistanceFeatures = list;
			RenderDistanceDeviceType = DeviceType;
			RenderDistanceTestDeviceId = eGameDeviceType;
		}
		return RenderDistanceFeatures;
	}

	public bool IsIosAndAndroidHighDevice()
	{
		if (DeviceType != EGameDeviceType.ANDROID_MIDDLE && DeviceType != EGameDeviceType.ANDROID_HIGH && DeviceType != EGameDeviceType.ANDROID_VERY_HIGH && DeviceType != EGameDeviceType.IOS_MIDDLE && DeviceType != EGameDeviceType.IOS_HIGH)
		{
			return DeviceType == EGameDeviceType.IOS_VERY_HIGH;
		}
		return true;
	}

	public bool IsAndroidPlatformNotLow()
	{
		if (DeviceType != EGameDeviceType.ANDROID_LOW && DeviceType != EGameDeviceType.ANDROID_MIDDLE && DeviceType != EGameDeviceType.ANDROID_HIGH)
		{
			return DeviceType == EGameDeviceType.ANDROID_VERY_HIGH;
		}
		return true;
	}

	public bool IsAndroidPlatformScreenBetter()
	{
		if (DeviceType != EGameDeviceType.ANDROID_MIDDLE && DeviceType != EGameDeviceType.ANDROID_HIGH)
		{
			return DeviceType == EGameDeviceType.ANDROID_VERY_HIGH;
		}
		return true;
	}

	public bool IsAndroidPlatformScreenBad()
	{
		if (DeviceType != EGameDeviceType.ANDROID_LOWEST)
		{
			return DeviceType == EGameDeviceType.ANDROID_LOW;
		}
		return true;
	}

	public bool IsAndroidPlatformLowest()
	{
		return DeviceType == EGameDeviceType.ANDROID_LOWEST;
	}

	public bool IsAndroidPlatformLow()
	{
		return DeviceType == EGameDeviceType.ANDROID_LOW;
	}

	public bool IsAndroidPlatformAOValid()
	{
		if (Platform.Instance.IsAndroidPlatform())
		{
			return !IsAndroidPlatformScreenBad();
		}
		return false;
	}

	public bool IsIOSPlatformAOValid()
	{
		if (Platform.Instance.IsIOSPlatform())
		{
			return DeviceScore >= 230;
		}
		return false;
	}

	public bool IsOpenHarmonyPlatformAOValid()
	{
		if (Platform.Instance.IsOpenHarmonyPlatform())
		{
			return !IsAndroidPlatformScreenBad();
		}
		return false;
	}

	public bool IsAndroidAdreno()
	{
		return IsAdreno;
	}

	public bool IsRedMagic()
	{
		return Platform.Instance.IsRedMagicDevice();
	}

	public bool IsRedMagicLow()
	{
		return Platform.Instance.IsRedMagicDeviceLow();
	}

	public bool IsRedMagicHigh()
	{
		return Platform.Instance.IsRedMagicDeviceHigh();
	}

	public bool IsLowMemoryDevice()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.PlatformType == 1 && DevicePhysicalGbRam < 4)
		{
			return true;
		}
		if ((int)Info.Instance.PlatformType == 2 && DevicePhysicalGbRam <= 4)
		{
			return true;
		}
		return false;
	}

	public int GetD3D12Type()
	{
		if (RHIName.Contains("D3D12"))
		{
			return 1;
		}
		return 0;
	}

	public int IsVulkanRHI()
	{
		if (RHIName.Contains("Vulkan"))
		{
			return 1;
		}
		return 0;
	}

	public int IsMetalCpp()
	{
		if (RHIName.Contains("MetalNew"))
		{
			return 1;
		}
		return 0;
	}

	public bool IsQualcommGpu()
	{
		return DeviceName.Contains("Qualcomm(R) Adreno(TM)");
	}

	public bool IsMaliNewSocOrXclipseOrPowerVR()
	{
		if (DeviceName.Contains("G710") || DeviceName.Contains("G715") || DeviceName.Contains("G720") || DeviceName.Contains("G610") || DeviceName.Contains("G615") || DeviceName.Contains("G620") || DeviceName.Contains("Xclipse") || DeviceName.Contains("BXM-8-256"))
		{
			return true;
		}
		return false;
	}

	public bool IsHuaweiAndroid()
	{
		if (string.IsNullOrEmpty(VendorName))
		{
			Log.Instance.Error((ELogModule)24, (ELogAuthor)41, "GameSettingsManager尚未初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (DeviceName.Contains("Maleoon") && Platform.Instance.IsAndroidPlatform())
		{
			return true;
		}
		return false;
	}

	private string GetMaleoonModel()
	{
		if (string.IsNullOrEmpty(DeviceName))
		{
			return string.Empty;
		}
		Match match = Regex.Match(DeviceName, "Maleoon\\s*(\\d+[A-Z]?)(?![A-Z0-9])", RegexOptions.IgnoreCase);
		if (match.Success)
		{
			return match.Groups[1].Value.ToUpperInvariant();
		}
		return string.Empty;
	}

	private int GetOpenHarmonyMajorVersion()
	{
		string oSVersion = UKuroStaticLibrary.GetOSVersion();
		if (string.IsNullOrEmpty(oSVersion))
		{
			return 0;
		}
		Match match = Regex.Match(oSVersion, "(\\d+)\\.\\d+\\.\\d+");
		if (match.Success)
		{
			return int.Parse(match.Groups[1].Value);
		}
		return 0;
	}

	public bool IsMaleoonSuperResolutionSupported()
	{
		if (!Platform.Instance.IsOpenHarmonyPlatform())
		{
			return false;
		}
		string maleoonModel = GetMaleoonModel();
		switch (maleoonModel)
		{
		default:
			if (!(maleoonModel == "955A"))
			{
				return false;
			}
			goto case "935";
		case "935":
		case "935A":
		case "955":
			return GetOpenHarmonyMajorVersion() >= 7;
		}
	}

	public bool IsMaleoonRayTracingNormalSupported()
	{
		if (!Platform.Instance.IsOpenHarmonyPlatform())
		{
			return false;
		}
		string maleoonModel = GetMaleoonModel();
		if (!(maleoonModel == "935"))
		{
			return maleoonModel == "935A";
		}
		return true;
	}

	public bool IsMaleoonRayTracingSuperSupported()
	{
		if (!Platform.Instance.IsOpenHarmonyPlatform())
		{
			return false;
		}
		string maleoonModel = GetMaleoonModel();
		if (!(maleoonModel == "955"))
		{
			return maleoonModel == "955A";
		}
		return true;
	}

	public bool IsNvidiaGPU()
	{
		return VendorName == "NVIDIA";
	}

	public bool IsUltraGpuDevice()
	{
		if (string.IsNullOrEmpty(VendorName))
		{
			Log.Instance.Error((ELogModule)24, (ELogAuthor)41, "GameSettingsManager尚未初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (IsNvidiaGPU() && DeviceName.Contains("RTX"))
		{
			return true;
		}
		return false;
	}

	public bool IsNvidia4060()
	{
		if (IsNvidiaGPU())
		{
			return DeviceName.Contains("4060");
		}
		return false;
	}

	public bool IsNvidia5060AndAbove()
	{
		Match match = Regex.Match(DeviceName, "\\bRTX\\s*(50\\d{2})\\b", RegexOptions.IgnoreCase);
		if (!match.Success)
		{
			return false;
		}
		int num = int.Parse(match.Groups[1].Value);
		if (IsNvidiaGPU())
		{
			return num >= 5060;
		}
		return false;
	}

	public bool IsNvidiaLaptopGPU()
	{
		if (IsNvidiaGPU())
		{
			return DeviceName.Contains("Laptop");
		}
		return false;
	}

	public bool Is120FrameGPU()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(VendorName))
		{
			Log.Instance.Error((ELogModule)24, (ELogAuthor)41, "GameQualitySettingsManager尚未初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if ((VendorName == "AMD" || IsNvidiaGPU() || VendorName == "Intel") && DeviceScore > 1300)
		{
			return true;
		}
		if (VendorName == "Intel" && (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetRayTracingSupportedType() == 0)
		{
			return true;
		}
		return false;
	}

	public bool IsLaptopCPU_Old()
	{
		if (!CPUBrand.Contains("14900") && !CPUBrand.Contains("14790") && !CPUBrand.Contains("14700") && !CPUBrand.Contains("14650") && !CPUBrand.Contains("14600") && !CPUBrand.Contains("14500") && !CPUBrand.Contains("14490") && !CPUBrand.Contains("14450") && !CPUBrand.Contains("14400") && !CPUBrand.Contains("13980") && !CPUBrand.Contains("13950") && !CPUBrand.Contains("13905") && !CPUBrand.Contains("13900") && !CPUBrand.Contains("13800") && !CPUBrand.Contains("13790") && !CPUBrand.Contains("13705") && !CPUBrand.Contains("13700") && !CPUBrand.Contains("13650") && !CPUBrand.Contains("13620") && !CPUBrand.Contains("13600") && !CPUBrand.Contains("13500") && !CPUBrand.Contains("13490") && !CPUBrand.Contains("13450") && !CPUBrand.Contains("13400") && !CPUBrand.Contains("12950") && !CPUBrand.Contains("12900") && !CPUBrand.Contains("12850") && !CPUBrand.Contains("12800") && !CPUBrand.Contains("12700") && !CPUBrand.Contains("12650") && !CPUBrand.Contains("12600") && !CPUBrand.Contains("12500") && !CPUBrand.Contains("11980") && !CPUBrand.Contains("11950") && !CPUBrand.Contains("11900") && !CPUBrand.Contains("11850") && !CPUBrand.Contains("11800") && !CPUBrand.Contains("11700") && !CPUBrand.Contains("10980") && !CPUBrand.Contains("10940") && !CPUBrand.Contains("10920") && !CPUBrand.Contains("10900") && !CPUBrand.Contains("10885") && !CPUBrand.Contains("10875") && !CPUBrand.Contains("10870") && !CPUBrand.Contains("10850") && !CPUBrand.Contains("10700") && !CPUBrand.Contains("9980") && !CPUBrand.Contains("9940") && !CPUBrand.Contains("9920") && !CPUBrand.Contains("9900") && !CPUBrand.Contains("9880") && !CPUBrand.Contains("9820") && !CPUBrand.Contains("9800") && !CPUBrand.Contains("9-7900") && !CPUBrand.Contains("7-7820") && !CPUBrand.Contains("7-6900") && !CPUBrand.Contains("9-185") && !CPUBrand.Contains("7-165") && !CPUBrand.Contains("7-155") && !CPUBrand.Contains("5-135") && !CPUBrand.Contains("5-125") && !CPUBrand.Contains("9-3495") && !CPUBrand.Contains("9-3475") && !CPUBrand.Contains("7-3465") && !CPUBrand.Contains("7-3455") && !CPUBrand.Contains("7-3445") && !CPUBrand.Contains("5-3435") && !CPUBrand.Contains("5-3425") && !CPUBrand.Contains("7-1270") && !CPUBrand.Contains("7-1260") && !CPUBrand.Contains("5-1250") && !CPUBrand.Contains("5-1240") && !CPUBrand.Contains("9700") && !CPUBrand.Contains("9600") && !CPUBrand.Contains("8945") && !CPUBrand.Contains("8845") && !CPUBrand.Contains("8840") && !CPUBrand.Contains("8700") && !CPUBrand.Contains("7980") && !CPUBrand.Contains("7970") && !CPUBrand.Contains("7960") && !CPUBrand.Contains("7950") && !CPUBrand.Contains("7945") && !CPUBrand.Contains("7940") && !CPUBrand.Contains("7900") && !CPUBrand.Contains("7845") && !CPUBrand.Contains("7840") && !CPUBrand.Contains("7800") && !CPUBrand.Contains("7745") && !CPUBrand.Contains("7735") && !CPUBrand.Contains("7700") && !CPUBrand.Contains("6980") && !CPUBrand.Contains("6900") && !CPUBrand.Contains("6800") && !CPUBrand.Contains("5980") && !CPUBrand.Contains("5975") && !CPUBrand.Contains("5965") && !CPUBrand.Contains("5955") && !CPUBrand.Contains("5950") && !CPUBrand.Contains("5945") && !CPUBrand.Contains("5900") && !CPUBrand.Contains("5800") && !CPUBrand.Contains("5700") && !CPUBrand.Contains("4900") && !CPUBrand.Contains("4800") && !CPUBrand.Contains("4700") && !CPUBrand.Contains("3975") && !CPUBrand.Contains("3970") && !CPUBrand.Contains("3960") && !CPUBrand.Contains("3955") && !CPUBrand.Contains("3950") && !CPUBrand.Contains("3945") && !CPUBrand.Contains("3900") && !CPUBrand.Contains("3800") && !CPUBrand.Contains("3700") && !CPUBrand.Contains("2950") && !CPUBrand.Contains("2920") && !CPUBrand.Contains("2700") && !CPUBrand.Contains("1950") && !CPUBrand.Contains("1920") && !CPUBrand.Contains("1900") && !CPUBrand.Contains("1800") && !CPUBrand.Contains("1700") && !CPUBrand.Contains("Intel(R) Core(TM) i5-11600K") && !CPUBrand.Contains("Intel(R) Core(TM) i5-12490F") && !CPUBrand.Contains("Intel(R) Core(TM) Ultra 9 28") && !CPUBrand.Contains("Intel(R) Core(TM) Ultra 9 27") && !CPUBrand.Contains("Intel(R) Core(TM) Ultra 7 26") && !CPUBrand.Contains("Intel(R) Core(TM) Ultra 7 25") && !CPUBrand.Contains("Intel(R) Core(TM) Ultra 5 24") && !CPUBrand.Contains("Intel(R) Core(TM) Ultra 5 23") && !CPUBrand.Contains("AMD Ryzen 5 9") && !CPUBrand.Contains("AMD Ryzen 7 9") && !CPUBrand.Contains("AMD Ryzen 9 9") && !CPUBrand.Contains("AMD Ryzen 5 8600"))
		{
			return CPUBrand.Contains("AMD Ryzen 7 7435H");
		}
		return true;
	}

	public bool IsLaptopCPU()
	{
		if (IsLaptopCPU_Old())
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)93, "IsOldLaptopCPU", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		string text = CPUBrand.ToUpperInvariant();
		if (text.Contains("INTEL"))
		{
			bool flag = Regex.IsMatch(text, "\\b\\d+(HX|HK|H|P|U|Y|G1|G2|G3|G4|G5|G6|G7)\\b");
			bool flag2 = Regex.IsMatch(text, "\\b\\d+(K|F|KF|T)\\b");
			if (flag)
			{
				return !flag2;
			}
			return false;
		}
		if (text.Contains("AMD"))
		{
			bool flag3 = Regex.IsMatch(text, "\\b\\d+(H|HS|HX|U)\\b");
			bool flag4 = Regex.IsMatch(text, "\\b(H|HS|HX|U)\\b");
			return flag3 | flag4;
		}
		return false;
	}

	private bool IsFrameRate120IOSDevice()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.PlatformType == 1)
		{
			return DeviceScore > 500;
		}
		return false;
	}

	private bool IsFrameRate120MacDevice()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.PlatformType == 4)
		{
			return DeviceScore > 500;
		}
		return false;
	}

	private bool IsAMDX3DCPU()
	{
		if (CPUBrand.Contains("AMD"))
		{
			return CPUBrand.Contains("X3D");
		}
		return false;
	}

	private bool IsFrameRate120Device()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("CPUFrequency", CPUFrequency.ToString());
		buffer[1] = ("CPUCoresIncludingHyperthreads", CPUCoresIncludingHyperthreads.ToString());
		buffer[2] = ("AMDX3DCPU", IsAMDX3DCPU().ToString());
		buffer[3] = ("IsLaptopCPU", IsLaptopCPU().ToString());
		buffer[4] = ("Is120FrameGPU", Is120FrameGPU().ToString());
		instance.Info((ELogModule)24, (ELogAuthor)69, "判断IsFrameRate120Device", (ReadOnlySpan<(string, object)>)buffer);
		if (((CPUFrequency >= 3000 && CPUCoresIncludingHyperthreads >= 16) || IsAMDX3DCPU() || IsLaptopCPU()) && Is120FrameGPU())
		{
			return true;
		}
		return false;
	}

	public bool IsFrameRate120DeviceForAllDevice()
	{
		if ((!Info.Instance.IsPcOrGamepadPlatform() || !IsFrameRate120Device()) && (!Info.Instance.IsIosPlatform() || !IsFrameRate120IOSDevice()))
		{
			if (Info.Instance.IsMacPlatform())
			{
				return IsFrameRate120MacDevice();
			}
			return false;
		}
		return true;
	}

	public bool IsAndroidHighestResolutionDevice()
	{
		return DeviceScore >= 280;
	}

	public bool IsAndroidHighResolutionDevice()
	{
		if (DeviceType != EGameDeviceType.ANDROID_MIDDLE && DeviceType != EGameDeviceType.ANDROID_HIGH)
		{
			return DeviceType == EGameDeviceType.ANDROID_VERY_HIGH;
		}
		return true;
	}

	public bool IsMetalFxDevice()
	{
		return UKuroRenderingRuntimeBPPluginBPLibrary.IsSupportsMetalFx();
	}

	public bool IsPWSDKDevice()
	{
		return false;
	}

	public bool IsIRXActive()
	{
		return false;
	}

	public void TurnOffIRX()
	{
	}

	public void TurnOnIRX()
	{
	}

	public bool IsNvidiaDlessPluginLoaded()
	{
		return UKismetSystemLibrary.GetConsoleVariableIntValue("r.NGX.Enable") == 1;
	}

	public bool IsNvidiaStreamlinePluginLoaded()
	{
		return UKismetSystemLibrary.GetConsoleVariableBoolValue("r.Streamline.HasLoaded");
	}

	public bool IsNvidiaDlssPluginLoaded()
	{
		return UKismetSystemLibrary.GetConsoleVariableIntValue("r.NGX.Enable") == 1;
	}

	public static bool IsDlssBlueprintModuleLoaded()
	{
		return UKuroStaticLibrary.IsModuleLoaded("DLSSBlueprint");
	}

	public bool IsStreamlineDlssgPluginLoaded()
	{
		if (UKuroStaticLibrary.IsModuleLoaded("StreamlineDLSSGBlueprint"))
		{
			return IsNvidiaStreamlinePluginLoaded();
		}
		return false;
	}

	public bool IsDlssGpuDevice()
	{
		if (string.IsNullOrEmpty(VendorName))
		{
			Log.Instance.Error((ELogModule)24, (ELogAuthor)41, "GameSettingsManager尚未初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (IsNvidiaGPU() && DeviceName.Contains("RTX"))
		{
			return true;
		}
		return false;
	}

	private int? GetRTXSeriesNumber(string deviceName)
	{
		if (string.IsNullOrEmpty(deviceName))
		{
			return null;
		}
		Match match = Regex.Match(deviceName, "RTX\\s*(\\d+)", RegexOptions.IgnoreCase);
		if (match.Success && match.Groups.Count > 1)
		{
			return int.Parse(match.Groups[1].Value);
		}
		return null;
	}

	private int? GetAMDSeriesNumber(string deviceName)
	{
		if (string.IsNullOrEmpty(deviceName))
		{
			return null;
		}
		Match match = Regex.Match(deviceName, "RX\\s*(\\d+)", RegexOptions.IgnoreCase);
		if (match.Success && match.Groups.Count > 1)
		{
			return int.Parse(match.Groups[1].Value);
		}
		return null;
	}

	public bool IsRayTracingGpuDevice()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Invalid comparison between Unknown and I4
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Invalid comparison between Unknown and I4
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Invalid comparison between Unknown and I4
		switch (VendorName.ToLower())
		{
		case "intel":
		{
			bool flag3 = (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetRayTracingSupportedType() == 0;
			if (!flag3)
			{
				Log.Instance.Warn((ELogModule)24, (ELogAuthor)65, "Intel显卡，引擎底层检测不支持光追", new ReadOnlySpan<(string, object)>(("deviceName", (object)DeviceName)));
			}
			return flag3;
		}
		case "amd":
		{
			int? aMDSeriesNumber = GetAMDSeriesNumber(DeviceName);
			if (!aMDSeriesNumber.HasValue)
			{
				Log.Instance.Warn((ELogModule)24, (ELogAuthor)65, "非AMD RX系列，或者型号解析不出来，不能开启光追", new ReadOnlySpan<(string, object)>(("deviceName", (object)DeviceName)));
				return false;
			}
			if (MathUtils.Instance.InRangeArray((double)aMDSeriesNumber.Value, new double[2] { 6700.0, 6799.0 }) || MathUtils.Instance.InRangeArray((double)aMDSeriesNumber.Value, new double[2] { 7600.0, 7699.0 }))
			{
				Log instance4 = Log.Instance;
				(string, object) reference3 = ("amdSeriesNumber", aMDSeriesNumber.Value.ToString());
				instance4.Warn((ELogModule)24, (ELogAuthor)65, "AMD RX 某些型号不支持光追", new ReadOnlySpan<(string, object)>(in reference3));
				return false;
			}
			if (MathUtils.Instance.InRangeArray((double)aMDSeriesNumber.Value, new double[2] { 9000.0, 9999.0 }) && IsDriverNeedUpdateForRayTracingAMD9000())
			{
				Log instance5 = Log.Instance;
				(string, object) reference4 = ("amdSeriesNumber", aMDSeriesNumber.Value.ToString());
				instance5.Warn((ELogModule)24, (ELogAuthor)74, "AMD 9000 驱动不支持光追", new ReadOnlySpan<(string, object)>(in reference4));
				return false;
			}
			bool flag4 = (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetRayTracingSupportedType() == 0;
			if (!flag4)
			{
				Log instance6 = Log.Instance;
				(string, object) reference5 = ("amdSeriesNumber", aMDSeriesNumber.Value.ToString());
				instance6.Warn((ELogModule)24, (ELogAuthor)65, "AMD显卡满足型号要求，但引擎底层检测不支持光追", new ReadOnlySpan<(string, object)>(in reference5));
			}
			return flag4;
		}
		case "nvidia":
		{
			if (DeviceName.ToLower().Contains("titan rtx"))
			{
				bool flag = (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetRayTracingSupportedType() == 0;
				if (!flag)
				{
					Log.Instance.Warn((ELogModule)24, (ELogAuthor)65, "NVIDIA Titan RTX，引擎底层检测不支持光追", default(ReadOnlySpan<(string, object)>));
				}
				return flag;
			}
			int? rTXSeriesNumber = GetRTXSeriesNumber(DeviceName);
			if (!rTXSeriesNumber.HasValue)
			{
				Log.Instance.Warn((ELogModule)24, (ELogAuthor)65, "非RTX系列，或者型号解析不出来，不能开启光追", new ReadOnlySpan<(string, object)>(("deviceName", (object)DeviceName)));
				return false;
			}
			if (rTXSeriesNumber >= 2070 && (rTXSeriesNumber < 3000 || rTXSeriesNumber >= 3060))
			{
				bool flag2 = (int)UKuroRenderingRuntimeBPPluginBPLibrary.GetRayTracingSupportedType() == 0;
				if (!flag2)
				{
					Log instance2 = Log.Instance;
					(string, object) reference = ("nvSeriesNumber", rTXSeriesNumber.Value.ToString());
					instance2.Warn((ELogModule)24, (ELogAuthor)65, "NVIDIA显卡满足型号要求，但引擎底层检测不支持光追", new ReadOnlySpan<(string, object)>(in reference));
				}
				return flag2;
			}
			Log instance3 = Log.Instance;
			(string, object) reference2 = ("nvSeriesNumber", rTXSeriesNumber.Value.ToString());
			instance3.Warn((ELogModule)24, (ELogAuthor)65, "NVIDIA RTX 型号未达到光追白名单要求", new ReadOnlySpan<(string, object)>(in reference2));
			return false;
		}
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("vendorName", VendorName);
			buffer[1] = ("deviceName", DeviceName);
			instance.Warn((ELogModule)24, (ELogAuthor)65, "不可识别的显卡类型，不能开启光追", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		}
	}

	public bool IsRTX50()
	{
		int? rTXSeriesNumber = GetRTXSeriesNumber(DeviceName);
		if (!rTXSeriesNumber.HasValue)
		{
			return false;
		}
		return rTXSeriesNumber.Value > 5000;
	}

	public bool IsShowRayTracingSetting()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		if (IsRayTracingGpuDevice())
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)65, "允许显示光追设置：当前设备为支持光追的设备", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		if ((int)UKuroRenderingRuntimeBPPluginBPLibrary.GetRayTracingSupportedType() == 1)
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)65, "允许显示光追设置：设备不支持 DXR 1.1", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		return false;
	}

	public bool IsDlss3HardwareSchedulingDisabled()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		if (string.IsNullOrEmpty(VendorName))
		{
			Log.Instance.Error((ELogModule)24, (ELogAuthor)41, "GameSettingsManager尚未初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (!IsNvidiaDlssPluginLoaded() || !IsStreamlineDlssgPluginLoaded())
		{
			Log.Instance.Error((ELogModule)24, (ELogAuthor)74, "DlSS or Streamline尚未加载", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return (int)UStreamlineLibraryDLSSG.QueryDLSSGSupport() == 5;
	}

	public bool IsDlssSupported()
	{
		if (IsDlssBlueprintModuleLoaded() && IsNvidiaDlssPluginLoaded())
		{
			return UDLSSLibrary.IsDLSSSupported();
		}
		return false;
	}

	public bool IsDlss3GpuDevice()
	{
		if (string.IsNullOrEmpty(VendorName))
		{
			Log.Instance.Error((ELogModule)24, (ELogAuthor)41, "GameSettingsManager尚未初始化", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (IsNvidiaGPU() && (DeviceName.Contains("RTX 40") || DeviceName.Contains("RTX 50")))
		{
			return true;
		}
		return false;
	}

	public bool IsFsrDevice()
	{
		if (Platform.Instance.IsPs5Platform())
		{
			Log.Instance.Info((ELogModule)24, (ELogAuthor)93, "PS5不支持Fsr", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		bool flag = IsDlssGpuDevice();
		bool flag2 = IsXess2Supported();
		bool flag3 = IsMetalFxDevice();
		bool flag4 = IsFsr3Supported() && UKuroFFXFSR3BlueprintLibrary.IsGlobalSwitchOn();
		if (!flag && !flag2 && !flag3)
		{
			return !flag4;
		}
		return false;
	}

	public bool IsXess2Supported()
	{
		return UXeSSBlueprintLibrary.IsXeSSSupported();
	}

	public bool IsXeFGSupported()
	{
		return UXeFGBlueprintLibrary.IsXeFGSupported();
	}

	public bool IsSteamDeck()
	{
		if (!IsSteamDeckInternal.HasValue)
		{
			IsSteamDeckInternal = Environment.GetEnvironmentVariable("SteamDeck") == "1" || Environment.GetEnvironmentVariable("SteamOS") == "1";
			Log.Instance.Info((ELogModule)24, (ELogAuthor)92, "IsSteamDeck", new ReadOnlySpan<(string, object)>(("result", (object)(IsSteamDeckInternal.Value ? 1 : 0))));
		}
		return IsSteamDeckInternal.Value;
	}

	public bool IsFsr3Supported()
	{
		if (IsSteamDeck())
		{
			return false;
		}
		if (UKuroFFXFSR3BlueprintLibrary.IsSupported())
		{
			return UKuroFFXFSR3BlueprintLibrary.SupportFSR3();
		}
		return false;
	}

	public bool IsFFXFISupported()
	{
		if (IsSteamDeck())
		{
			return false;
		}
		if (UKuroFFXFSR3BlueprintLibrary.IsSupported())
		{
			return UKuroFFXFSR3BlueprintLibrary.SupportFI();
		}
		return false;
	}

	public bool IsFsr3FallbackToFsr()
	{
		if (IsFsr3Supported())
		{
			return GetD3D12Type() <= 0;
		}
		return false;
	}

	public bool IsVulkanDevice()
	{
		bool flag = UKismetSystemLibrary.IsVulkanAutoDetectMode();
		bool flag2 = UKuroRenderingRuntimeBPPluginBPLibrary.SupportVulkan();
		if (flag)
		{
			string mobileDeviceModel = UKuroRenderingRuntimeBPPluginBPLibrary.GetMobileDeviceModel();
			TArray<string> vulkanAllowedModels = UKismetSystemLibrary.GetVulkanAllowedModels();
			bool flag3 = false;
			for (int i = 0; i < vulkanAllowedModels.Num(); i++)
			{
				if (vulkanAllowedModels.Get(i).Contains(mobileDeviceModel))
				{
					flag3 = true;
					break;
				}
			}
			flag2 |= flag3;
			TArray<string> vulkanBlockedModels = UKismetSystemLibrary.GetVulkanBlockedModels();
			bool flag4 = false;
			for (int j = 0; j < vulkanBlockedModels.Num(); j++)
			{
				if (vulkanBlockedModels.Get(j).Contains(mobileDeviceModel))
				{
					flag4 = true;
					break;
				}
			}
			flag2 = flag2 && !flag4;
		}
		else
		{
			TArray<string> vulkanAllowedModels2 = UKismetSystemLibrary.GetVulkanAllowedModels();
			TArray<string> vulkanBlockedModels2 = UKismetSystemLibrary.GetVulkanBlockedModels();
			string mobileDeviceModel2 = UKuroRenderingRuntimeBPPluginBPLibrary.GetMobileDeviceModel();
			if (mobileDeviceModel2.Length != 0)
			{
				bool flag5 = false;
				for (int k = 0; k < vulkanAllowedModels2.Num(); k++)
				{
					if (vulkanAllowedModels2.Get(k).Contains(mobileDeviceModel2))
					{
						flag5 = true;
						break;
					}
				}
				bool flag6 = false;
				for (int l = 0; l < vulkanBlockedModels2.Num(); l++)
				{
					if (vulkanBlockedModels2.Get(l).Contains(mobileDeviceModel2))
					{
						flag6 = true;
						break;
					}
				}
				flag2 = flag5 && !flag6;
			}
		}
		return flag2;
	}

	public bool IsEnableVolumeFog()
	{
		return EnableVolumeFog;
	}

	public void CloseVolumeFog()
	{
		EnableVolumeFog = false;
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.volumetricfog 0", (APlayerController)null);
	}

	public FIntPoint GetResolutionByList(int index)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		List<FIntPoint> resolutionList = GetResolutionList();
		int index2 = MathUtils.Instance.Clamp(index, 0, resolutionList.Count - 1);
		return resolutionList[index2];
	}

	public List<FIntPoint> GetResolutionList()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		List<FIntPoint> list = new List<FIntPoint>();
		if (list.Count == 0)
		{
			ResolutionListRef = new TArray<FIntPoint>();
			if (UKismetSystemLibrary.GetSupportedFullscreenResolutions(ref ResolutionListRef))
			{
				for (int num = ResolutionListRef.Num() - 1; num >= 0; num--)
				{
					FIntPoint item = ResolutionListRef.Get(num);
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				list.Add(UGameUserSettings.GetGameUserSettings().GetDesktopResolution());
				Log.Instance.Warn((ELogModule)129, (ELogAuthor)41, "获取分辨率列表失败", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				list.Sort((FIntPoint a, FIntPoint b) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_0028: Unknown result type (might be due to invalid IL or missing references)
					//IL_0015: Unknown result type (might be due to invalid IL or missing references)
					return (a.X == b.X) ? b.Y.CompareTo(a.Y) : b.X.CompareTo(a.X);
				});
			}
		}
		if (list.Count > 0 && list[0].X == 3620 && list[0].Y == 2036)
		{
			list.RemoveAt(0);
		}
		return list;
	}

	public int GetResolutionIndexByList(FIntPoint resolution)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		List<FIntPoint> resolutionList = GetResolutionList();
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < resolutionList.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(',');
			}
			FIntPoint val = resolutionList[i];
			stringBuilder.Append(val.X).Append('x').Append(val.Y);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("resolutionList", stringBuilder.ToString());
		buffer[1] = ("current resolution", $"{resolution.X}x{resolution.Y}");
		instance.Info((ELogModule)24, (ELogAuthor)65, "获取分辨率索引时的列表", (ReadOnlySpan<(string, object)>)buffer);
		int num = 0;
		foreach (FIntPoint item in resolutionList)
		{
			FIntPoint current = item;
			if (current.Equals(resolution))
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	public FIntPoint GetDefaultScreenResolution()
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (!DefaultResolution.HasValue)
		{
			List<FIntPoint> resolutionList = GetResolutionList();
			if (resolutionList.Count > 0)
			{
				FIntPoint val = resolutionList[0];
				if (!IsUltraGpuDevice() && (val.X > 2000 || val.Y > 1100))
				{
					foreach (FIntPoint item in resolutionList)
					{
						if (item.X < 2000 && item.Y < 1100)
						{
							val = item;
							break;
						}
					}
				}
				DefaultResolution = val;
			}
			else
			{
				DefaultResolution = UGameUserSettings.GetGameUserSettings().GetDesktopResolution();
			}
		}
		return DefaultResolution.Value;
	}

	public int GetMobileResolutionByIndex(int index)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.PlatformType == 1)
		{
			return (new int[4] { 70, 80, 85, 100 })[index];
		}
		if (IsAndroidPlatformLowest())
		{
			return (new int[4] { 60, 80, 85, 90 })[index];
		}
		if (IsAndroidHighestResolutionDevice())
		{
			return (new int[4] { 66, 75, 83, 100 })[index];
		}
		return (new int[4] { 80, 90, 100, 100 })[index];
	}

	public int GetFrameIndexByList(int frameRate)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Invalid comparison between Unknown and I4
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.PlatformType == 9)
		{
			return 0;
		}
		if ((int)Info.Instance.PlatformType == 1)
		{
			if (NoLinq.Contains<int>(GameSettingsDeviceRenderDefine.FrameRateListIos, frameRate))
			{
				return Array.IndexOf(GameSettingsDeviceRenderDefine.FrameRateListIos, frameRate);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("frameRate", frameRate.ToString());
			buffer[1] = ("list", string.Join(",", GameSettingsDeviceRenderDefine.FrameRateListIos));
			instance.Error((ELogModule)250, (ELogAuthor)65, "[ios]当前帧数不在帧数列表中，返回0", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		if ((int)Info.Instance.PlatformType == 2)
		{
			if (NoLinq.Contains<int>(FrameRateListAndroid, frameRate))
			{
				return Array.IndexOf(FrameRateListAndroid, frameRate);
			}
			if (frameRate >= 40 && frameRate <= 45 && NoLinq.Contains<int>(FrameRateListAndroid, 40))
			{
				return Array.IndexOf(FrameRateListAndroid, 40);
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("frameRate", frameRate.ToString());
			buffer2[1] = ("list", string.Join(",", FrameRateListAndroid));
			instance2.Error((ELogModule)250, (ELogAuthor)65, "[android]当前帧数不在帧数列表中，返回0", (ReadOnlySpan<(string, object)>)buffer2);
			return 0;
		}
		if ((int)Info.Instance.PlatformType == 10)
		{
			if (NoLinq.Contains<int>(GameSettingsDeviceRenderDefine.FrameRateListOpenHarmony, frameRate))
			{
				return Array.IndexOf(GameSettingsDeviceRenderDefine.FrameRateListOpenHarmony, frameRate);
			}
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("frameRate", frameRate.ToString());
			buffer3[1] = ("list", string.Join(",", GameSettingsDeviceRenderDefine.FrameRateListOpenHarmony));
			instance3.Error((ELogModule)250, (ELogAuthor)65, "[openharmony]当前帧数不在帧数列表中，返回0", (ReadOnlySpan<(string, object)>)buffer3);
			return 0;
		}
		if (NoLinq.Contains<int>(GameSettingsDeviceRenderDefine.FrameRateListPc, frameRate))
		{
			return Array.IndexOf(GameSettingsDeviceRenderDefine.FrameRateListPc, frameRate);
		}
		Log instance4 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
		buffer4[0] = ("frameRate", frameRate.ToString());
		buffer4[1] = ("list", string.Join(",", GameSettingsDeviceRenderDefine.FrameRateListAndroid));
		instance4.Error((ELogModule)250, (ELogAuthor)65, "[pc]当前帧数不在帧数列表中，返回0", (ReadOnlySpan<(string, object)>)buffer4);
		return 0;
	}

	public int GetFrameByList(int index)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.PlatformType == 1)
		{
			int num = MathUtils.Instance.Clamp(index, 0, GameSettingsDeviceRenderDefine.FrameRateListIos.Length - 1);
			return GameSettingsDeviceRenderDefine.FrameRateListIos[num];
		}
		if ((int)Info.Instance.PlatformType == 2)
		{
			int num2 = MathUtils.Instance.Clamp(index, 0, FrameRateListAndroid.Length - 1);
			return FrameRateListAndroid[num2];
		}
		if ((int)Info.Instance.PlatformType == 9)
		{
			int num3 = MathUtils.Instance.Clamp(index, 0, GameSettingsDeviceRenderDefine.FrameRateListXSX.Length - 1);
			return GameSettingsDeviceRenderDefine.FrameRateListXSX[num3];
		}
		if ((int)Info.Instance.PlatformType == 10)
		{
			int num4 = MathUtils.Instance.Clamp(index, 0, GameSettingsDeviceRenderDefine.FrameRateListOpenHarmony.Length - 1);
			return GameSettingsDeviceRenderDefine.FrameRateListOpenHarmony[num4];
		}
		int num5 = MathUtils.Instance.Clamp(index, 0, GameSettingsDeviceRenderDefine.FrameRateListPc.Length - 1);
		return GameSettingsDeviceRenderDefine.FrameRateListPc[num5];
	}

	public void ApplyDLSSG(int value)
	{
		if (!IsStreamlineDlssgPluginLoaded())
		{
			return;
		}
		try
		{
			if (value == 0)
			{
				UStreamlineLibraryDLSSG.SetDLSSGMode((EStreamlineDLSSGMode)0);
				Log.Instance.Info((ELogModule)23, (ELogAuthor)48, "ApplyDLSSG 0", default(ReadOnlySpan<(string, object)>));
			}
			else if (DLSSGEnable)
			{
				if (IsRTX50())
				{
					switch (value)
					{
					case 1:
						UStreamlineLibraryDLSSG.SetDLSSGMode((EStreamlineDLSSGMode)17);
						break;
					case 2:
						UStreamlineLibraryDLSSG.SetDLSSGMode((EStreamlineDLSSGMode)23);
						break;
					case 3:
						UStreamlineLibraryDLSSG.SetDLSSGMode((EStreamlineDLSSGMode)31);
						break;
					case 4:
						UStreamlineLibraryDLSSG.SetDLSSGMode((EStreamlineDLSSGMode)37);
						break;
					case 5:
						UStreamlineLibraryDLSSG.SetDLSSGMode((EStreamlineDLSSGMode)59);
						break;
					}
				}
				else
				{
					UStreamlineLibraryDLSSG.SetDLSSGMode((EStreamlineDLSSGMode)251);
				}
				Log.Instance.Info((ELogModule)23, (ELogAuthor)48, "ApplyDLSSG", new ReadOnlySpan<(string, object)>(("Mode", (object)DLSSGMode.ToString())));
			}
			ApplyUnlimitedFrameRate(value != 0);
		}
		catch (Exception ex)
		{
			Log.Instance.Warn((ELogModule)23, (ELogAuthor)48, "Module Streamline not found", new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
		}
	}

	public void EnableDLSSG(int value)
	{
		if (!IsStreamlineDlssgPluginLoaded())
		{
			return;
		}
		DLSSGEnable = value != 0;
		DLSSGMode = value;
		SetDLSSGRetainResourcesWhenOff(DLSSGEnable);
		if (UKuroStaticLibrary.IsModuleLoaded("StreamlineReflexBlueprint"))
		{
			if (value == 0)
			{
				UStreamlineLibraryReflex.SetReflexMode((EStreamlineReflexMode)0);
				Log.Instance.Info((ELogModule)23, (ELogAuthor)48, "SetReflexMode 0", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				UStreamlineLibraryReflex.SetReflexMode((EStreamlineReflexMode)3);
				Log.Instance.Info((ELogModule)23, (ELogAuthor)48, "SetReflexMode 3", default(ReadOnlySpan<(string, object)>));
			}
		}
		ApplyUnlimitedFrameRate(DLSSGEnable);
		if (DLSSGDisalbeTemporaryKeys.Count == 0)
		{
			ApplyDLSSG(DLSSGMode);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Mode", DLSSGMode.ToString());
		buffer[1] = ("DisalbeTemporaryKeys", DLSSGDisalbeTemporaryKeys.Count.ToString());
		instance.Info((ELogModule)23, (ELogAuthor)48, "EnableDLSSG", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool IsEnableDLSSG()
	{
		return DLSSGEnable;
	}

	private void SetDLSSGRetainResourcesWhenOff(bool enable)
	{
		int value = (enable ? 1 : 0);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.Streamline.DLSSG.RetainResourcesWhenOff {value}", (APlayerController)null);
		Log.Instance.Info((ELogModule)23, (ELogAuthor)48, "SetDLSSGRetainResourcesWhenOff", new ReadOnlySpan<(string, object)>(("Value", (object)value.ToString())));
	}

	public void TemporaryDisableDLSSG(string key)
	{
		if (IsDlss3GpuDevice() && IsNvidiaStreamlinePluginLoaded())
		{
			DLSSGDisalbeTemporaryKeys[key] = 1;
			if (DLSSGDisalbeTemporaryKeys.Count > 0)
			{
				ApplyDLSSG(0);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", key);
			buffer[1] = ("num", DLSSGDisalbeTemporaryKeys.Count.ToString());
			instance.Info((ELogModule)50, (ELogAuthor)48, "disable DLSSG temploary", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void CancelTemporaryDisableDLSSG(string key)
	{
		if (IsDlss3GpuDevice() && IsNvidiaStreamlinePluginLoaded())
		{
			DLSSGDisalbeTemporaryKeys.Remove(key);
			if (DLSSGDisalbeTemporaryKeys.Count == 0 && IsEnableDLSSG())
			{
				ApplyDLSSG(DLSSGMode);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", key);
			buffer[1] = ("num", DLSSGDisalbeTemporaryKeys.Count.ToString());
			instance.Info((ELogModule)50, (ELogAuthor)48, "recover DLSSG", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void EnableAFME(int value)
	{
		AFMEEnable = value != 0;
		ApplyAFME();
	}

	public void ApplyAFME()
	{
		if (AFMEDisalbeTemporaryKeys.Count <= 0 && AFMEEnable)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.FEstimation.Option 0", (APlayerController)null);
			AFMERunning = true;
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.FEstimation.Option 1", (APlayerController)null);
			AFMERunning = false;
		}
		ApplyFrameRate(FrameRateInternal);
	}

	public void ApplyKuroFITranslucentEnhance(bool bEnable)
	{
		int value = (bEnable ? 1 : 0);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"{"r.KuroFI.TranslucentLightingMode"} {value}", (APlayerController)null);
	}

	public void ApplyKuroFISingleOcclusionBloomReplace(bool bEnable)
	{
		int value = (bEnable ? 1 : 0);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"{"r.KuroFI.EnableSingleOcclusionBloomReplace"} {value}", (APlayerController)null);
	}

	public void TemporaryDisableAFME(string key)
	{
		if (IsSupportedAFME)
		{
			bool flag = AFMEDisalbeTemporaryKeys.Count == 0;
			AFMEDisalbeTemporaryKeys[key] = 1;
			if (flag)
			{
				ApplyAFME();
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("key", key);
			buffer[1] = ("num", AFMEDisalbeTemporaryKeys.Count.ToString());
			buffer[2] = ("ApplyAFME", flag.ToString());
			instance.Info((ELogModule)50, (ELogAuthor)41, "disable AFME temploary", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void CancelTemporaryDisableAFME(string key)
	{
		if (IsSupportedAFME && AFMEDisalbeTemporaryKeys.Count > 0)
		{
			AFMEDisalbeTemporaryKeys.Remove(key);
			bool flag = AFMEDisalbeTemporaryKeys.Count == 0;
			if (flag)
			{
				ApplyAFME();
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("key", key);
			buffer[1] = ("num", AFMEDisalbeTemporaryKeys.Count.ToString());
			buffer[2] = ("ApplyAFME", flag.ToString());
			instance.Info((ELogModule)50, (ELogAuthor)41, "recover AFME", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void TemporaryDisableFrameGeneration(string key)
	{
		if (IsSupportedAFME)
		{
			TemporaryDisableAFME(key);
		}
		if (IsDlss3GpuDevice() && IsNvidiaStreamlinePluginLoaded())
		{
			TemporaryDisableDLSSG(key);
		}
		if (IsFFXFISupported())
		{
			ToggleFFXFIStateTemporarily(EFFXFIApplyMode.UIView, bRecover: false, key);
		}
		if (IsXess2Supported())
		{
			TemporaryDisableXefg(key);
		}
	}

	public void EnableXeSS(bool value)
	{
		if (value)
		{
			XessEnabled++;
		}
		else
		{
			XessEnabled--;
		}
		if (XessEnabled > 0)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.XeSS.Enabled 1", (APlayerController)null);
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.XeSS.Enabled 0", (APlayerController)null);
		}
	}

	public void ApplyXefg(int mode)
	{
		bool flag = XessEnabled > 0 && mode > 0;
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"r.XeFG.MaxInterpolatedFrames {mode}", (APlayerController)null);
		if (flag)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.XeFG.Enabled 1", (APlayerController)null);
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.XeFG.Enabled 0", (APlayerController)null);
		}
		ApplyUnlimitedFrameRate(flag);
	}

	public void EnableXefg(int mode)
	{
		XefgMode = mode;
		if (XefgDisableTemporaryKeys.Count == 0)
		{
			ApplyXefg(mode);
		}
	}

	public void TemporaryDisableXefg(string key)
	{
		if (IsXess2Supported())
		{
			if (XefgDisableTemporaryKeys.Count == 0)
			{
				ApplyXefg(0);
			}
			XefgDisableTemporaryKeys[key] = XefgMode;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", key);
			buffer[1] = ("num", XefgDisableTemporaryKeys.Count.ToString());
			instance.Info((ELogModule)50, (ELogAuthor)48, "disable Xefg temporary", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void CancelTemporaryDisableXefg(string key)
	{
		if ((XefgDisableTemporaryKeys.ContainsKey(key) || !(key != "CursorVisialbe")) && IsXess2Supported())
		{
			XefgDisableTemporaryKeys.Remove(key);
			if (XefgDisableTemporaryKeys.Count == 0)
			{
				ApplyXefg(XefgMode);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("key", key);
			buffer[1] = ("value", XefgMode.ToString());
			buffer[2] = ("num", XefgDisableTemporaryKeys.Count.ToString());
			instance.Info((ELogModule)50, (ELogAuthor)48, "enable Xefg temporary", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void CancelTemporaryDisableFrameGeneration(string key)
	{
		if (IsSupportedAFME)
		{
			CancelTemporaryDisableAFME(key);
		}
		if (IsDlss3GpuDevice() && IsNvidiaStreamlinePluginLoaded())
		{
			CancelTemporaryDisableDLSSG(key);
		}
		if (IsFFXFISupported())
		{
			ToggleFFXFIStateTemporarily(EFFXFIApplyMode.UIView, bRecover: true, key);
		}
		if (IsXess2Supported())
		{
			CancelTemporaryDisableXefg(key);
		}
	}

	private EFFXFIApplyMode? GetFFXFIActiveTemporaryMode()
	{
		EFFXFIApplyMode? result = null;
		foreach (EFFXFIApplyMode value in FFXFIDisableTemporaryReasons.Values)
		{
			if (!result.HasValue || value < result.Value)
			{
				result = value;
			}
		}
		return result;
	}

	public void ToggleFFXFIStateTemporarily(EFFXFIApplyMode applyMode, bool bRecover, string key)
	{
		if (!IsFFXFISupported())
		{
			return;
		}
		string key2 = $"{(int)applyMode}:{key}";
		EFFXFIApplyMode? fFXFIActiveTemporaryMode = GetFFXFIActiveTemporaryMode();
		if (bRecover)
		{
			if (!FFXFIDisableTemporaryReasons.Remove(key2))
			{
				return;
			}
		}
		else
		{
			FFXFIDisableTemporaryReasons[key2] = applyMode;
		}
		EFFXFIApplyMode? fFXFIActiveTemporaryMode2 = GetFFXFIActiveTemporaryMode();
		int fsr3FgSwitchState = GameSettingsUtils.GetFsr3FgSwitchState(EFFXFIApplyMode.Default);
		if (!fFXFIActiveTemporaryMode2.HasValue)
		{
			GameSettingsUtils.LeaveTemporaryFFXFIApplyState();
			GameSettingsUtils.ApplyFsr3Fg((fsr3FgSwitchState != 0) ? 1 : 0, EFFXFIApplyMode.Default);
			return;
		}
		GameSettingsUtils.EnterTemporaryFFXFIApplyState();
		if (fFXFIActiveTemporaryMode != fFXFIActiveTemporaryMode2)
		{
			GameSettingsUtils.ApplyFsr3Fg(0, fFXFIActiveTemporaryMode2.Value);
		}
	}

	public void TempDisableFFXFIWhenLoading()
	{
		if (IsFFXFISupported())
		{
			ToggleFFXFIStateTemporarily(EFFXFIApplyMode.Loading, bRecover: false, "Loading");
		}
	}

	public void RecoverFFXFITempStateWhenLoading()
	{
		if (IsFFXFISupported())
		{
			ToggleFFXFIStateTemporarily(EFFXFIApplyMode.Loading, bRecover: true, "Loading");
		}
	}

	public void TempDisableFFXFIWhenSeqC(PlotInfo plotInfo)
	{
		if (IsFFXFISupported())
		{
			ToggleFFXFIStateTemporarily(EFFXFIApplyMode.SeqC, bRecover: false, "PlotNetwork");
		}
	}

	public void RecoverFFXFITempStateFromSeqC(PlotResultInfo plotResultInfo)
	{
		if (IsFFXFISupported())
		{
			ToggleFFXFIStateTemporarily(EFFXFIApplyMode.SeqC, bRecover: true, "PlotNetwork");
		}
	}

	public void ApplyFrameRate(int value)
	{
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Invalid comparison between Unknown and I4
		int num = 0;
		int num2 = 0;
		if (value > 0)
		{
			int num3 = 24;
			int num4 = 120;
			FrameRateInternal = MathUtils.Instance.Clamp(value, num3, num4);
			FrameSecondsInternal = 1f / (float)FrameRateInternal;
			num = FrameRateInternal;
			if (FrameRateTemploary > 0)
			{
				num = FrameRateTemploary;
			}
			num2 = num;
			if (Info.Instance.IsMobilePlatform())
			{
				if (AFMERunning)
				{
					num *= 2;
				}
				TArray<int> supportedRefreshRates = UKuroRenderingRuntimeBPPluginBPLibrary.GetSupportedRefreshRates();
				List<int> list = new List<int>();
				for (int i = 0; i < supportedRefreshRates.Num(); i++)
				{
					list.Add(supportedRefreshRates.Get(i));
				}
				list.Sort((int a, int b) => a - b);
				int? num5 = null;
				for (int num6 = 0; num6 < list.Count; num6++)
				{
					if (list[num6] >= num)
					{
						num5 = list[num6];
						break;
					}
				}
				num = (num5.HasValue ? num5.Value : list[list.Count - 1]);
				if (AFMERunning && num > 0)
				{
					num2 = Math.Min(num2, num / 2);
				}
			}
		}
		if (IsBrokenGLPacingDevice)
		{
			num = 60;
			if (Info.Instance.IsMobilePlatform() && AFMERunning)
			{
				num2 = 30;
			}
		}
		if (Info.Instance.IsAndroidPlatform() && AFMERunning && IsEnergySavingFrameInterpolationSupported())
		{
			num = 60;
			num2 = 30;
			Log.Instance.Info((ELogModule)250, (ELogAuthor)96, "节能插帧-锁定帧数为30", default(ReadOnlySpan<(string, object)>));
		}
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		gameUserSettings.SetFrameRateLimit((float)num2);
		if (Info.Instance.IsAndroidPlatform() || Info.Instance.IsOpenHarmonyPlatform() || (int)Info.Instance.PlatformType == 1)
		{
			gameUserSettings.SetFramePace(num);
		}
		gameUserSettings.ApplySettings(true);
		if (PerfSightController.IsEnable)
		{
			UPerfSightHelper.PostEvent(801, value.ToString());
		}
		EventSystem.Instance.Emit(EEventName.SettingFrameRateChanged, num);
	}

	public void ApplyUnlimitedFrameRate(bool value)
	{
		if (value)
		{
			ApplyFrameRate(0);
		}
		else
		{
			ApplyFrameRate(FrameRateInternal);
		}
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		if (GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.PCVSYNC, 0, allowRebuild: false) == 1)
		{
			gameUserSettings.SetVSyncEnabled(!value);
			gameUserSettings.ApplySettings(true);
		}
	}

	public int GetMaxRoleShadowNum()
	{
		int gameQualitySettingLevel = (int)GameQualitySettingLevel;
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			return GameSettingsDeviceRenderDefine.MaxRoleShadowNumWithGameGraphQualityPc[gameQualitySettingLevel];
		}
		return GameSettingsDeviceRenderDefine.MaxRoleShadowNumWithGameGraphQualityMobile[gameQualitySettingLevel];
	}

	public int GetMaxRoleShadowDistance()
	{
		int gameQualitySettingLevel = (int)GameQualitySettingLevel;
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			return GameSettingsDeviceRenderDefine.MaxRoleShadowDistanceWithGameGraphQualityPc[gameQualitySettingLevel];
		}
		return GameSettingsDeviceRenderDefine.MaxRoleShadowDistanceWithGameGraphQualityMobile[gameQualitySettingLevel];
	}

	public int GetMaxDecalShadowDistance()
	{
		int gameQualitySettingLevel = (int)GameQualitySettingLevel;
		if (Info.Instance.IsPcOrGamepadPlatform())
		{
			return GameSettingsDeviceRenderDefine.MaxDecalShadowDistanceWithGameGraphQualityPc[gameQualitySettingLevel];
		}
		return GameSettingsDeviceRenderDefine.MaxDecalShadowDistanceWithGameGraphQualityMobile[gameQualitySettingLevel];
	}

	public int IsMainPlayerUseRealRoleShadow()
	{
		int gameQualitySettingLevel = (int)GameQualitySettingLevel;
		return GameSettingsDeviceRenderDefine.MainPlayerRealShadow[gameQualitySettingLevel];
	}

	public void SetFrameRateTemploary(int frameRate)
	{
		FrameRateTemploary = MathUtils.Instance.Clamp(frameRate, 24, 120);
		FrameSecondsInternal = 1f / (float)FrameRateTemploary;
	}

	public void SetSequenceFrameRateLimit()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		if ((int)Info.Instance.PlatformType == 1)
		{
			if (FrameRateInternal > 31)
			{
				SetFrameRateTemploary(30);
				ApplyFrameRate(FrameRateInternal);
			}
		}
		else if ((int)Info.Instance.PlatformType == 2)
		{
			if (FrameRateInternal > 31)
			{
				SetFrameRateTemploary(30);
				ApplyFrameRate(FrameRateInternal);
			}
		}
		else if ((int)Info.Instance.PlatformType == 10 && FrameRateInternal > 31)
		{
			SetFrameRateTemploary(30);
			ApplyFrameRate(FrameRateInternal);
		}
		if (Info.Instance.IsMobilePlatform())
		{
			TryReduceCsmUpdateFrequency("Plot");
		}
	}

	public void CancleSequenceFrameRateLimit()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		CancelFrameRateTemploary();
		ApplyFrameRate(FrameRateInternal);
		if ((int)Info.Instance.PlatformType == 1 || (int)Info.Instance.PlatformType == 2 || (int)Info.Instance.PlatformType == 10)
		{
			TryRestoreCsmUpdateFrequency("Plot");
		}
	}

	public void CancelFrameRateTemploary()
	{
		FrameRateTemploary = 0;
		FrameSecondsInternal = 1f / (float)FrameRateInternal;
	}

	public void TryReduceCsmUpdateFrequency(string reason)
	{
		int count = ReduceCsmReasonSet.Count;
		ReduceCsmReasonSet.Add(reason);
		if (count == 0 && ReduceCsmReasonSet.Count == 1)
		{
			ReduceCsmUpdateFrequency();
		}
	}

	public void TryRestoreCsmUpdateFrequency(string reason)
	{
		if (ReduceCsmReasonSet.Remove(reason) && ReduceCsmReasonSet.Count == 0)
		{
			RestoreCsmUpdateFrequency();
		}
	}

	private void RestoreCsmUpdateFrequency()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.CSMMode3EnableUpdateIntervalOverride 0", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.PSO.IOSCompilationTimeLimit 2.0", (APlayerController)null);
	}

	private void ReduceCsmUpdateFrequency()
	{
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.CSMMode3EnableUpdateIntervalOverride 1", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.CacheMode3CacheUpdateIntervalsOverride \"3000,3000,3000,3000,3000,3000\"", (APlayerController)null);
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.PSO.IOSCompilationTimeLimit 0.1", (APlayerController)null);
	}

	public void RefreshPerformanceLimit(string reason)
	{
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<string, IPerformanceLimitConfig> item in PerformanceLimitRunning)
		{
			if (item.Value.FrameLimit)
			{
				num++;
			}
			if (item.Value.CacheWorldFrame)
			{
				num2++;
			}
		}
		if (!Info.Instance.IsPcOrGamepadPlatform())
		{
			if (num > 0)
			{
				SetFrameRateTemploary(30);
				ApplyFrameRate(FrameRateInternal);
			}
			else
			{
				CancelFrameRateTemploary();
				ApplyFrameRate(FrameRateInternal);
			}
		}
		if (num2 > 0 && InCacheSceneColorMode == 0)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.CacheSceneColor.Start", (APlayerController)null);
			InCacheSceneColorMode = 1;
		}
		else if (num2 == 0 && InCacheSceneColorMode == 1)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.CacheSceneColor.Stop", (APlayerController)null);
			InCacheSceneColorMode = 0;
		}
	}

	public void ApplyPerformanceLimit(string tag, bool cacheWorldFrame, bool frameLimit)
	{
		PerformanceLimitRunning[tag] = new PerformanceLimitConfig
		{
			FrameLimit = frameLimit,
			CacheWorldFrame = cacheWorldFrame
		};
		RefreshPerformanceLimit(tag);
	}

	public void CancelPerformanceLimit(string tag)
	{
		if (PerformanceLimitRunning.Remove(tag))
		{
			RefreshPerformanceLimit(tag);
		}
	}

	public void CancelAllPerformanceLimit()
	{
		PerformanceLimitRunning.Clear();
		CancelFrameRateTemploary();
		ApplyFrameRate(FrameRateInternal);
		RefreshPerformanceLimit("[CancelAll]");
	}

	public void SetIsAutoAdjustImageQuality(bool isAutoAdjustImageQuality)
	{
		if (isAutoAdjustImageQuality)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.AutoCoolUIEnable 1", (APlayerController)null);
		}
		else
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Kuro.AutoCoolUIEnable 0", (APlayerController)null);
		}
	}

	public EGameQualitySettingLevel? GetRecommendQualityLv()
	{
		EGameQualitySettingLevel? result = (EGameQualitySettingLevel?)RecommendQualityLv;
		if (!result.HasValue)
		{
			return null;
		}
		if (RecommendQualityDeviceCap.HasValue && result.Value > RecommendQualityDeviceCap.Value)
		{
			result = RecommendQualityDeviceCap.Value;
		}
		EGameQualitySettingLevel? maxQualityLevelByResourceTier = GameSettingsManager.Instance.GetMaxQualityLevelByResourceTier();
		if (maxQualityLevelByResourceTier.HasValue && result.Value > maxQualityLevelByResourceTier.Value)
		{
			result = maxQualityLevelByResourceTier.Value;
		}
		return result;
	}

	public EGameQualityRange GetQualityRange()
	{
		return QualityRange;
	}

	public (string, bool) GetCPUInformation()
	{
		string text = CPUBrand.ToLower();
		bool flag = true;
		if (text.Contains("intel"))
		{
			Match match = Regex.Match(CPUBrand, "i([0-9])-([0-9]{4,5})", RegexOptions.IgnoreCase);
			if (match.Success && match.Groups.Count >= 3)
			{
				int num = int.Parse(match.Groups[1].Value);
				string value = match.Groups[2].Value;
				int num2 = 0;
				num2 = ((value.Length != 4) ? int.Parse(value.Substring(0, 2)) : int.Parse(value[0].ToString()));
				if (num < 5 || num2 < 9)
				{
					flag = false;
				}
			}
		}
		else if (text.Contains("amd"))
		{
			Match match2 = Regex.Match(CPUBrand, "ryzen\\s+[3579]\\s+([0-9]{4})", RegexOptions.IgnoreCase);
			if (match2.Success && match2.Groups.Count >= 2 && int.Parse(match2.Groups[1].Value) < 2700)
			{
				flag = false;
			}
		}
		return (CPUBrand, !flag);
	}

	public (string, bool) GetGPUInformation()
	{
		string text = DeviceName.ToLower();
		bool flag = true;
		if (text.Contains("nvidia") || text.Contains("geforce"))
		{
			Match match = Regex.Match(DeviceName, "gtx\\s*(\\d{3,4})", RegexOptions.IgnoreCase);
			if (match.Success && match.Groups.Count >= 2 && int.Parse(match.Groups[1].Value) < 1060)
			{
				flag = false;
			}
		}
		else if (text.Contains("amd") || text.Contains("radeon"))
		{
			Match match2 = Regex.Match(DeviceName, "rx\\s*(\\d{3,4})", RegexOptions.IgnoreCase);
			if (match2.Success && match2.Groups.Count >= 2 && int.Parse(match2.Groups[1].Value) < 570)
			{
				flag = false;
			}
		}
		if (DeviceType == EGameDeviceType.PC_LOWEST)
		{
			flag = false;
		}
		return (DeviceName, !flag);
	}

	public (string, bool) GetGraphicDriverVersion()
	{
		bool item = IsDriverNeedUpdate();
		return (AdapterDriverVersion, item);
	}

	public (string, bool) GetGraphicAPI()
	{
		string item = RHIName;
		if (RHIName == "D3D11")
		{
			item = "DX11";
		}
		else if (RHIName == "D3D12")
		{
			item = "DX12";
		}
		bool flag = UKismetSystemLibrary.GetCommandLine().Contains("-dx11");
		bool item2 = RHIName == "D3D11" && !flag;
		return (item, item2);
	}

	public (string, bool) GetMemoryInformation()
	{
		int num = (int)Math.Ceiling((double)DevicePhysicalGbRam / 4.0) * 4;
		bool flag = num >= 16;
		return ($"{num}GB", !flag);
	}

	public (string, bool) GetVideoMemoryInformation()
	{
		if (DeviceVideoGbRam > 0)
		{
			return ($"{DeviceVideoGbRam}GB", false);
		}
		return ("", false);
	}

	public (string, bool) GetGameInstallPath()
	{
		string text = (IsSSDDevice ? ConfigMultiTextLang.GetLocalTextNew("DeviceInfo_InstallPath_SSD", (string)null) : ConfigMultiTextLang.GetLocalTextNew("DeviceInfo_InstallPath_HDD", (string)null));
		return (text ?? "", string.IsNullOrEmpty(text));
	}

	public (string, bool) GetWindowsVersion()
	{
		return (WindowsVersion, false);
	}

	public bool ShouldOverrideVegetationDitherDefaultValue()
	{
		if (VendorName.ToLower() != "intel")
		{
			return false;
		}
		if (!DeviceName.Contains("A580") && !DeviceName.Contains("A750"))
		{
			return DeviceName.Contains("A770");
		}
		return true;
	}

	public bool IsAutoExposureOn()
	{
		return UKismetSystemLibrary.GetConsoleVariableIntValue("r.Kuro.AutoExposure") == 1;
	}

	public bool IsEnergySavingFrameInterpolationSupported()
	{
		return UKismetSystemLibrary.GetConsoleVariableIntValue("r.Mobile.EnergySavingFrameInterpolation") == 1;
	}

	public void TemporarySetIntCVar(string Name, int Value)
	{
		if (!TemporaryIntCVars.ContainsKey(Name))
		{
			TemporaryIntCVars[Name] = UKismetSystemLibrary.GetConsoleVariableIntValue(Name);
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"{Name} {Value}", (APlayerController)null);
	}

	public void TemporaryResetIntCVar(string Name)
	{
		if (TemporaryIntCVars.ContainsKey(Name))
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"{Name} {TemporaryIntCVars[Name]}", (APlayerController)null);
			TemporaryIntCVars.Remove(Name);
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		GameSettingsDeviceRender? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static GameSettingsDeviceRender()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
