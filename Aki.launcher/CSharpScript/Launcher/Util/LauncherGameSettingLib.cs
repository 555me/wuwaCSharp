using System;
using System.Collections.Generic;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Ui;
using UnrealEngine;

namespace CSharpScript.Launcher.Util;

public class LauncherGameSettingLib : Singleton
{
	private const int MASTERVOLUMEFUNCTION = 1;

	private const int VOICEVOLUMEFUNCTION = 2;

	private const int MUSICVOLUMEFUNCTION = 3;

	private const int SFXVOLUMEFUNCTION = 4;

	private const int RESOLUTION = 6;

	private const int AMBVOLUMEFUNCTION = 69;

	private const int UIVOLUMEFUNCTION = 70;

	private const int DEFAULT_VALUE_VALUE = 100;

	private float? DefaultMobileContentScaleFactor;

	private static LauncherGameSettingLib? _instance;

	public static LauncherGameSettingLib Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LauncherGameSettingLib();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize()
	{
		ApplyGameSettings();
	}

	public void InitInLaunch(UWorld world)
	{
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsOpenHarmonyPlatform())
		{
			GetDefaultMobileContentScaleFactor();
		}
		TryApplyMobileContentScaleFactor(world);
	}

	private void ApplyGameSettings()
	{
		Dictionary<int, double> dictionary = LoadGameSetting();
		if (dictionary != null)
		{
			Apply(dictionary, 1);
			Apply(dictionary, 2);
			Apply(dictionary, 3);
			Apply(dictionary, 4);
			Apply(dictionary, 69);
			Apply(dictionary, 70);
			Apply(dictionary, 6);
		}
	}

	public Dictionary<int, double>? LoadPlayMenuInfo()
	{
		Dictionary<int, double> global = LauncherStorageLib.Instance.GetGlobal<Dictionary<int, double>>(ELauncherStorageGlobalKey.MenuData);
		if (global == null)
		{
			string global2 = LauncherStorageLib.Instance.GetGlobal(ELauncherStorageGlobalKey.PlayMenuInfo, string.Empty);
			if (!string.IsNullOrEmpty(global2))
			{
				return LaunchUtil.ObjToMap(LauncherJson.Parse<Dictionary<int, double>>(global2));
			}
		}
		return global;
	}

	private Dictionary<int, double>? LoadGameSetting()
	{
		Dictionary<int, double> dictionary = LoadPlayMenuInfo();
		if (dictionary == null)
		{
			LauncherLog.Instance.Info("[LauncherGameSettingLib][GameSettings]找不到玩家保存数据，从默认配置表中读取????", default(ReadOnlySpan<(string, object)>));
			dictionary = new Dictionary<int, double>();
			SetGameDataMap(dictionary, 1, ELauncherStorageGlobalKey.MasterVolume, 100);
			SetGameDataMap(dictionary, 2, ELauncherStorageGlobalKey.VoiceVolume, 100);
			SetGameDataMap(dictionary, 3, ELauncherStorageGlobalKey.MusicVolume, 100);
			SetGameDataMap(dictionary, 4, ELauncherStorageGlobalKey.SFXVolume, 100);
			SetGameDataMap(dictionary, 69, ELauncherStorageGlobalKey.AMBVolume, 100);
			SetGameDataMap(dictionary, 70, ELauncherStorageGlobalKey.UIVolume, 100);
			SetGameDataMap(dictionary, 6, ELauncherStorageGlobalKey.PcResolutionIndex);
		}
		else if (LauncherStorageLib.Instance.GetGlobal(ELauncherStorageGlobalKey.HasLocalGameSettings, defaultValue: false))
		{
			SetGameDataMap(dictionary, 6, ELauncherStorageGlobalKey.PcResolutionIndex);
		}
		return dictionary;
	}

	private void SetGameDataMap(Dictionary<int, double> gameDataMapRef, int functionId, ELauncherStorageGlobalKey launcherStorageGlobalKey, int NotFoundValue = 0)
	{
		double? global = LauncherStorageLib.Instance.GetGlobal<double?>(launcherStorageGlobalKey);
		if (global.HasValue)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("functionId", functionId);
			buffer[1] = ("value", global);
			instance.Debug("[LauncherGameSettingLib][GameSettings]设置游戏数据Map时，存在新版本的游戏设置，将读取新版本的游戏设置数据", buffer);
			gameDataMapRef[functionId] = global.Value;
			return;
		}
		LaunchGameSettingMenuConfig gameSettingsMenuConfigByFunctionId = LauncherConfigLib.Instance.GetGameSettingsMenuConfigByFunctionId(functionId);
		if (gameSettingsMenuConfigByFunctionId == null)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("functionId", functionId);
			buffer2[1] = ("NotFoundValue", NotFoundValue);
			instance2.Info("[LauncherGameSettingLib][GameSettings]找不到设置系统表配置", buffer2);
			gameDataMapRef[functionId] = NotFoundValue;
		}
		else
		{
			float defaultValue = gameSettingsMenuConfigByFunctionId.GetDefaultValue();
			LauncherLog instance3 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("functionId", functionId);
			buffer3[1] = ("defaultValue", defaultValue);
			buffer3[2] = ("NotFoundValue", NotFoundValue);
			instance3.Info("[LauncherGameSettingLib][GameSettings]设置游戏数据Map", buffer3);
			gameDataMapRef[functionId] = defaultValue;
		}
	}

	private void Apply(Dictionary<int, double> gameDataMap, int functionId)
	{
		if (!gameDataMap.TryGetValue(functionId, out var value))
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("functionId", functionId);
			buffer[1] = ("value", null);
			instance.Info("[LauncherGameSettingLib][GameSettings]找不到对应热更游戏设置数据", buffer);
			return;
		}
		LauncherLog instance2 = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("functionId", functionId);
		buffer2[1] = ("value", value);
		instance2.Info("[LauncherGameSettingLib][GameSettings]应用热更游戏设置数据", buffer2);
		switch (functionId)
		{
		case 1:
			ApplyRTPCValue("volume_master", (float)value);
			break;
		case 2:
			ApplyRTPCValue("volume_voice", (float)value);
			break;
		case 3:
			ApplyRTPCValue("volume_music", (float)value);
			break;
		case 4:
			ApplyRTPCValue("volume_sfx", (float)value);
			break;
		case 69:
			ApplyRTPCValue("volume_sfx_amb", (float)value);
			break;
		case 70:
			ApplyRTPCValue("volume_sfx_ui", (float)value);
			break;
		case 6:
			ApplyResolution((int)value);
			break;
		}
	}

	private void ApplyRTPCValue(string rtpc, float value)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UAkGameplayStatics.SetRTPCValue((UAkRtpc)null, value, 0, (AActor)null, new FName(rtpc));
	}

	private void ApplyResolution(int value)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		List<FIntPoint> resolutionList = GetResolutionList();
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("resolutionList", resolutionList);
		buffer[1] = ("value", value);
		instance.Info("[LauncherGameSettingLib][GameSettings]当前分辨率列表", buffer);
		if (value >= 0 && value < resolutionList.Count)
		{
			FIntPoint val = resolutionList[value];
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("value", value);
			buffer2[1] = ("resolution", val);
			instance2.Info("[LauncherGameSettingLib][GameSettings]热更时应用分辨率", buffer2);
			UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
			gameUserSettings.SetScreenResolution(val);
			gameUserSettings.ApplySettings(true);
		}
	}

	public List<FIntPoint> GetResolutionList()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		List<FIntPoint> list = new List<FIntPoint>();
		TArray<FIntPoint> val = new TArray<FIntPoint>();
		if (UKismetSystemLibrary.GetSupportedFullscreenResolutions(ref val))
		{
			for (int num = val.Num() - 1; num >= 0; num--)
			{
				FIntPoint val2 = val.Get(num);
				list.Add(val2);
				LauncherLog.Instance.Debug("具体分辨率", ("resolution", (object)val2));
			}
		}
		if (list.Count == 0)
		{
			LauncherLog.Instance.Info("[LauncherGameSettingLib][GameSettings]获取当前分辨率列表失败", default(ReadOnlySpan<(string, object)>));
			list.Add(UGameUserSettings.GetGameUserSettings().GetDesktopResolution());
		}
		else
		{
			list.Sort(CompareResolution);
		}
		if (list.Count > 0 && list[0].X == 3620 && list[0].Y == 2036)
		{
			list.RemoveAt(0);
		}
		LauncherLog.Instance.Debug("最后的分辨率列表结果", ("resolutionList", (object)list));
		return list;
	}

	private static int CompareResolution(FIntPoint a, FIntPoint b)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (a.X == b.X)
		{
			return b.Y - a.Y;
		}
		return b.X - a.X;
	}

	private float GetDefaultMobileContentScaleFactor()
	{
		float valueOrDefault = DefaultMobileContentScaleFactor.GetValueOrDefault();
		if (!DefaultMobileContentScaleFactor.HasValue)
		{
			valueOrDefault = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.MobileContentScaleFactor");
			DefaultMobileContentScaleFactor = valueOrDefault;
		}
		return DefaultMobileContentScaleFactor.Value;
	}

	public void ApplyFoldStateMobileContentScaleFactor(UWorld world, bool isFolded)
	{
		if (!CSharpScript.Launcher.Platform.Platform.Instance.IsOpenHarmonyPlatform() || CSharpScript.Launcher.Platform.Platform.Instance.IsRedMagicDevice())
		{
			return;
		}
		float num = GetDefaultMobileContentScaleFactor();
		if (!isFolded)
		{
			switch (UKuroRenderingRuntimeBPPluginBPLibrary.GetDeviceProfileBaseProfileName())
			{
			case "Android_Mid":
				num = 2.5f;
				break;
			case "Android_High":
			case "Android_VeryHigh":
				num = 3f;
				break;
			default:
				num = 2f;
				break;
			}
		}
		float consoleVariableFloatValue = UKismetSystemLibrary.GetConsoleVariableFloatValue("r.MobileContentScaleFactor");
		if (consoleVariableFloatValue != num)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)world, FormattableString.Invariant($"r.MobileContentScaleFactor {num}"), (APlayerController)null);
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("isFolded", isFolded);
			buffer[1] = ("previousScaleFactor", consoleVariableFloatValue);
			buffer[2] = ("scaleFactor", num);
			instance.Info("折叠屏适配更新ScaleFactor", buffer);
		}
	}

	private void TryApplyMobileContentScaleFactor(UWorld world)
	{
		if (!CSharpScript.Launcher.Platform.Platform.Instance.IsRedMagicDevice() && CSharpScript.Launcher.Platform.Platform.Instance.IsFoldingScreen() && (CSharpScript.Launcher.Platform.Platform.Instance.IsAndroidPlatform() || CSharpScript.Launcher.Platform.Platform.Instance.IsOpenHarmonyPlatform()))
		{
			switch (UKuroRenderingRuntimeBPPluginBPLibrary.GetDeviceProfileBaseProfileName())
			{
			case "Android_Low":
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)world, "r.MobileContentScaleFactor 2", (APlayerController)null);
				break;
			case "Android_Mid":
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)world, "r.MobileContentScaleFactor 2.5", (APlayerController)null);
				break;
			case "Android_High":
			case "Android_VeryHigh":
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)world, "r.MobileContentScaleFactor 3", (APlayerController)null);
				break;
			default:
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)world, "r.MobileContentScaleFactor 2", (APlayerController)null);
				break;
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LauncherGameSettingLib? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LauncherGameSettingLib()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
