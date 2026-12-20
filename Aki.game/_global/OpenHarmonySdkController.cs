using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[Controller(0)]
public class OpenHarmonySdkController : ControllerBase
{
	private const int MESSAGE_TYPE_PACKAGE_INFO = 0;

	private const int MESSAGE_TYPE_CONFIG_INFO = 1;

	private const int ENGINE_TYPE_UE = 1;

	private const int GAME_TYPE = 2;

	private const string BUNDLE_NAME = "com.kurogame.mingchao.hongmeng.huawei";

	public bool IsEnable = true;

	private bool IsInitialized;

	private bool EventBound;

	private static OpenHarmonySdkController? _Instance;

	public static OpenHarmonySdkController Instance => _Instance;

	public void SetEnable(bool enable)
	{
		IsEnable = enable;
	}

	public bool CanUse()
	{
		if (IsEnable)
		{
			return Info.Instance.IsOpenHarmonyPlatform();
		}
		return false;
	}

	protected override bool OnInit()
	{
		if (!CanUse())
		{
			return true;
		}
		InitGamePerformance();
		UpdateGameConfigInfo();
		RegisterSettingsListener();
		return true;
	}

	protected override bool OnClear()
	{
		if (EventBound)
		{
			UnRegisterSettingsListener();
		}
		IsInitialized = false;
		return true;
	}

	public void InitGamePerformance()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		if (CanUse())
		{
			string text = "com.kurogame.mingchao.hongmeng.huawei";
			string appVersion = UKuroLauncherLibrary.GetAppVersion();
			string engineVersion = UKismetSystemLibrary.GetEngineVersion();
			bool flag = GameSettingsDeviceRender.Instance.IsVulkanRHI() > 0;
			FKuroHarmonyGamePackageInfo val = new FKuroHarmonyGamePackageInfo
			{
				MessageType = 0,
				BundleName = text,
				AppVersion = appVersion,
				EngineType = 1,
				EngineVersion = engineVersion,
				GameType = 2,
				bVulkanSupported = flag
			};
			UKuroOpenHarmonyLibrary.InitGamePerformance(ref val);
			IsInitialized = true;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("BundleName", text);
			buffer[1] = ("AppVersion", appVersion);
			buffer[2] = ("EngineType", 1);
			buffer[3] = ("EngineVersion", engineVersion);
			buffer[4] = ("GameType", 2);
			buffer[5] = ("bVulkanSupported", flag);
			instance.Info((ELogModule)116, (ELogAuthor)28, "[OpenHarmonySdk] InitGamePerformance", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void UpdateGameConfigInfo()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		if (CanUse())
		{
			if (!IsInitialized)
			{
				Log.Instance.Warn((ELogModule)116, (ELogAuthor)28, "[OpenHarmonySdk] UpdateGameConfigInfo skip: not initialized", default(ReadOnlySpan<(string, object)>));
				return;
			}
			int currentValueSafely = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.MOBILERESOLUTION);
			string currentResolutionStr = GetCurrentResolutionStr();
			int lastOptionsValue = GetLastOptionsValue(EFunction.MOBILERESOLUTION, currentValueSafely);
			int frameRate = GameSettingsDeviceRender.Instance.FrameRate;
			int maxFrameRate = GameSettingsDeviceRenderDefine.FrameRateListOpenHarmony[GameSettingsDeviceRenderDefine.FrameRateListOpenHarmony.Length - 1];
			string maxResolution = currentResolutionStr;
			bool bAntiAliasing = GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.ANTIALISING) != 0;
			FKuroHarmonyGameConfigInfo val = new FKuroHarmonyGameConfigInfo
			{
				MessageType = 1,
				MaxPictureQualityLevel = lastOptionsValue,
				CurrentPictureQualityLevel = currentValueSafely,
				MaxFrameRate = maxFrameRate,
				CurrentFrameRate = frameRate,
				MaxResolution = maxResolution,
				CurrentResolution = currentResolutionStr,
				bAntiAliasing = bAntiAliasing,
				bShadow = false,
				bMultithreading = false,
				bParticle = false,
				bHdMode = false
			};
			UKuroOpenHarmonyLibrary.UpdateGameConfigInfo(ref val);
		}
	}

	private int GetLastOptionsValue(EFunction functionId, int fallback)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable valueOrNull = DictionaryExtension.GetValueOrNull<EFunction, MenuConfig>((IReadOnlyDictionary<EFunction, MenuConfig>)GameSettingsManager.Instance.ValidApplyConfigMap, functionId);
		object obj;
		if (!valueOrNull.HasValue)
		{
			obj = null;
		}
		else
		{
			MenuConfig valueOrDefault = valueOrNull.GetValueOrDefault();
			obj = valueOrDefault.OptionsValue();
		}
		int[] array = (int[])obj;
		if (array == null || array.Length == 0)
		{
			return fallback;
		}
		return array[^1];
	}

	private void RegisterSettingsListener()
	{
		if (!EventBound)
		{
			EventSystem.Instance.Add<EFunction>(EEventName.RefreshMenuSetting, OnMenuSettingChanged);
			EventSystem.Instance.Add<int>(EEventName.SettingFrameRateChanged, OnFrameRateChanged);
			EventBound = true;
		}
	}

	private void UnRegisterSettingsListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshMenuSetting, (Delegate)new Action<EFunction>(OnMenuSettingChanged));
		EventSystem.Instance.Remove(EEventName.SettingFrameRateChanged, (Delegate)new Action<int>(OnFrameRateChanged));
		EventBound = false;
	}

	private void OnMenuSettingChanged(EFunction functionId)
	{
		if (functionId == EFunction.MOBILERESOLUTION || functionId == EFunction.HIGHESTFPS || functionId == EFunction.ANTIALISING)
		{
			UpdateGameConfigInfo();
		}
	}

	private void OnFrameRateChanged(int frameRate)
	{
		UpdateGameConfigInfo();
	}

	private string GetCurrentResolutionStr()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
		if (gameUserSettings == null)
		{
			return "";
		}
		FIntPoint screenResolution = gameUserSettings.GetScreenResolution();
		return $"{screenResolution.X}x{screenResolution.Y}";
	}

	public static OpenHarmonySdkController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new OpenHarmonySdkController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static OpenHarmonySdkController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
