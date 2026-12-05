using System;
using System.Collections.Generic;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixGameSettingManager
{
	private const int MASTERVOLUMEFUNCTION = 1;

	private const int VOICEVOLUMEFUNCTION = 2;

	private const int MUSICVOLUMEFUNCTION = 3;

	private const int SFXVOLUMEFUNCTION = 4;

	private const int RESOLUTION = 6;

	private const int AMBVOLUMEFUNCTION = 69;

	private const int UIVOLUMEFUNCTION = 70;

	private const int DEFAULT_VOLUME_VALUE = 100;

	public void ApplyGameSettings()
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
			if (!CloudGameManagerLauncher.Instance.IsPreLaunch)
			{
				Apply(dictionary, 6);
			}
		}
	}

	private Dictionary<int, double>? LoadPlayMenuInfo()
	{
		Dictionary<int, double> global = LauncherStorageLib.Instance.GetGlobal<Dictionary<int, double>>(ELauncherStorageGlobalKey.MenuData);
		if (global == null)
		{
			string global2 = LauncherStorageLib.Instance.GetGlobal(ELauncherStorageGlobalKey.PlayMenuInfo, "");
			if (global2 != null && global2 != "")
			{
				return LaunchUtil.ObjToMap(LauncherJson.Parse<Dictionary<string, double>>(global2) ?? new Dictionary<string, double>());
			}
		}
		return global;
	}

	private Dictionary<int, double>? LoadGameSetting()
	{
		Dictionary<int, double> dictionary = LoadPlayMenuInfo();
		if (dictionary == null)
		{
			LauncherLog.Instance.Info("[HotFixGameSettingManager][GameSettings]找不到玩家保存数据，从默认配置表中读取", default(ReadOnlySpan<(string, object)>));
			dictionary = new Dictionary<int, double>();
		}
		SetGameDataMap(dictionary, 1, ELauncherStorageGlobalKey.MasterVolume, 100);
		SetGameDataMap(dictionary, 2, ELauncherStorageGlobalKey.VoiceVolume, 100);
		SetGameDataMap(dictionary, 3, ELauncherStorageGlobalKey.MusicVolume, 100);
		SetGameDataMap(dictionary, 4, ELauncherStorageGlobalKey.SFXVolume, 100);
		SetGameDataMap(dictionary, 69, ELauncherStorageGlobalKey.AMBVolume, 100);
		SetGameDataMap(dictionary, 70, ELauncherStorageGlobalKey.UIVolume, 100);
		SetGameDataMap(dictionary, 6, ELauncherStorageGlobalKey.PcResolutionIndex);
		return dictionary;
	}

	private void SetGameDataMap(Dictionary<int, double> gameDataMapRef, int functionId, ELauncherStorageGlobalKey launcherStorageGlobalKey, int NotFoundValue = 0)
	{
		double global = LauncherStorageLib.Instance.GetGlobal(launcherStorageGlobalKey, double.NaN);
		if (!double.IsNaN(global))
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("functionId", functionId);
			buffer[1] = ("value", global);
			instance.Debug("[HotFixGameSettingManager][GameSettings]设置游戏数据Map时，存在新版本的游戏设置，将读取新版本的游戏设置数据", buffer);
			gameDataMapRef[functionId] = global;
		}
		else if (!gameDataMapRef.ContainsKey(functionId))
		{
			double? defaultGameSetttingsValue = GetDefaultGameSetttingsValue(functionId);
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("functionId", functionId);
			buffer2[1] = ("defaultValue", defaultGameSetttingsValue);
			buffer2[2] = ("NotFoundValue", NotFoundValue);
			instance2.Info("[HotFixGameSettingManager][GameSettings]设置游戏数据Map", buffer2);
			gameDataMapRef[functionId] = defaultGameSetttingsValue ?? ((double)NotFoundValue);
		}
	}

	private double? GetDefaultGameSetttingsValue(int functionId)
	{
		LaunchGameSettingMenuConfig gameSettingsMenuConfigByFunctionId = LauncherConfigLib.Instance.GetGameSettingsMenuConfigByFunctionId(functionId);
		if (gameSettingsMenuConfigByFunctionId == null)
		{
			return null;
		}
		return gameSettingsMenuConfigByFunctionId.GetDefaultValue();
	}

	private void Apply(Dictionary<int, double> gameDataMap, int functionId)
	{
		if (!gameDataMap.TryGetValue(functionId, out var value))
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("functionId", functionId);
			buffer[1] = ("value", null);
			instance.Info("[HotFixGameSettingManager][GameSettings]找不到对应热更游戏设置数据", buffer);
			return;
		}
		LauncherLog instance2 = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("functionId", functionId);
		buffer2[1] = ("value", value);
		instance2.Info("[HotFixGameSettingManager][GameSettings]应用热更游戏设置数据", buffer2);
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
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (!CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame())
		{
			List<FIntPoint> resolutionList = GetResolutionList();
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("resolutionList", resolutionList);
			buffer[1] = ("value", value);
			instance.Info("[HotFixGameSettingManager][GameSettings]当前分辨率列表", buffer);
			if (value >= 0 && value < resolutionList.Count)
			{
				FIntPoint val = resolutionList[value];
				LauncherLog instance2 = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("value", value);
				buffer2[1] = ("resolution", val);
				instance2.Info("[HotFixGameSettingManager][GameSettings]热更时应用分辨率", buffer2);
				UGameUserSettings gameUserSettings = UGameUserSettings.GetGameUserSettings();
				gameUserSettings.SetScreenResolution(val);
				gameUserSettings.ApplySettings(true);
			}
		}
	}

	public List<FIntPoint> GetResolutionList()
	{
		return LauncherGameSettingLib.Instance.GetResolutionList();
	}
}
