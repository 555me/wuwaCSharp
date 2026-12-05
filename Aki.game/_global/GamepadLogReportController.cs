using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

[Controller(0)]
public class GamepadLogReportController : UiControllerBase
{
	private const float HEARTBEAT_INTERVAL = 60000f;

	private bool IsStart;

	private string ActiveSuitName = "";

	private double LastOperateTime;

	private Dictionary<string, GamepadTypeUsage> UsageMap = new Dictionary<string, GamepadTypeUsage>();

	private TimerHandle? HeartbeatHandle;

	private static GamepadLogReportController? _Instance;

	public static GamepadLogReportController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.LocalStorageInitPlayerId, (Action)StartGamepadReportLog);
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerTypeChange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.LocalStorageInitPlayerId, (Action)StartGamepadReportLog);
		EventSystem.Instance.Remove(EEventName.InputControllerMainTypeChange, (Delegate)new Action<EInputControllerMainType, EInputControllerMainType>(OnInputControllerMainTypeChange));
		EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerTypeChange));
	}

	protected override bool OnClear()
	{
		if (Info.Instance.IsInGamepad() && IsStart)
		{
			SettleActiveTime();
		}
		StopHeartbeat();
		IsStart = false;
		ActiveSuitName = "";
		LastOperateTime = 0.0;
		UsageMap = new Dictionary<string, GamepadTypeUsage>();
		return true;
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if (IsStart && ((int)last == 2 || (int)now == 2))
		{
			if ((int)now == 2)
			{
				EnterGamepadModeLog();
			}
			else if ((int)last == 2)
			{
				ExitGamepadModeLog();
			}
		}
	}

	private void OnInputControllerTypeChange(EInputControllerType last, EInputControllerType now)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		if (IsStart && InfoDefine.InputControllerMainTypeMap.TryGetValue(last, out var value) && InfoDefine.InputControllerMainTypeMap.TryGetValue(now, out var value2) && (int)value == 2 && (int)value2 == 2)
		{
			SettleActiveTime();
			EnterGamepadModeLog();
		}
	}

	private void StartGamepadReportLog()
	{
		TryReportLog();
		InitGamepadLogReport();
	}

	private void TryReportLog()
	{
		Dictionary<string, GamepadTypeUsage> player = LocalStorage.GetPlayer<Dictionary<string, GamepadTypeUsage>>(ELocalStoragePlayerKey.GamepadUsageRecord);
		if (player == null)
		{
			return;
		}
		foreach (KeyValuePair<string, GamepadTypeUsage> item in player)
		{
			string key = item.Key;
			GamepadTypeUsage value = item.Value;
			if (value.Count > 0 || !(value.Time <= 0.0))
			{
				GamepadActiveEvent logData = new GamepadActiveEvent
				{
					i_gamepad_count = value.Count,
					i_gamepad_time = (float)Math.Floor(value.Time * TimeUtil.Instance.Millisecond),
					s_suit_name = key
				};
				LogReportController.Instance.LogReport(logData);
			}
		}
	}

	private void InitGamepadLogReport()
	{
		IsStart = true;
		ActiveSuitName = "";
		UsageMap = new Dictionary<string, GamepadTypeUsage>();
		SaveUsage();
		if (Info.Instance.IsInGamepad())
		{
			EnterGamepadModeLog();
		}
	}

	private void EnterGamepadModeLog()
	{
		string suitName = (ActiveSuitName = GetCurrentSuitName());
		LastOperateTime = TimeUtil.Instance.GetServerTimeStamp();
		GetOrCreateUsage(suitName).Count++;
		SaveUsage();
		StartHeartbeat();
	}

	private void ExitGamepadModeLog()
	{
		SettleActiveTime();
		ActiveSuitName = "";
		StopHeartbeat();
	}

	private void SettleActiveTime()
	{
		if (!string.IsNullOrEmpty(ActiveSuitName))
		{
			double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
			GetOrCreateUsage(ActiveSuitName).Time += (serverTimeStamp - LastOperateTime) * (double)TimeUtil.Instance.InverseMillisecond;
			LastOperateTime = serverTimeStamp;
			SaveUsage();
		}
	}

	private void StartHeartbeat()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		if (HeartbeatHandle == null)
		{
			HeartbeatHandle = TimerSystem.RealTimeInstance.Forever((TTimerAction)((float _) =>
			{
				SettleActiveTime();
			}), 60000f, 1f, (Stat)null, "GamepadUsageHeartbeat", true);
		}
	}

	private void StopHeartbeat()
	{
		if (HeartbeatHandle != null)
		{
			TimerSystem.RealTimeInstance.Remove(HeartbeatHandle);
			HeartbeatHandle = null;
		}
	}

	private GamepadTypeUsage GetOrCreateUsage(string suitName)
	{
		if (!UsageMap.TryGetValue(suitName, out GamepadTypeUsage value))
		{
			value = new GamepadTypeUsage();
			UsageMap[suitName] = value;
		}
		return value;
	}

	private void SaveUsage()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.GamepadUsageRecord, UsageMap);
		Log.Instance.Info((ELogModule)137, (ELogAuthor)108, "手柄埋点记录", new ReadOnlySpan<(string, object)>(("UsageMap", (object)UsageMap)));
	}

	private string GetCurrentSuitName()
	{
		string currentActiveGamepadName = UKismetSystemLibrary.GetCurrentActiveGamepadName();
		if (string.IsNullOrEmpty(currentActiveGamepadName) || !(currentActiveGamepadName != "None"))
		{
			return "Unknown";
		}
		return currentActiveGamepadName;
	}

	public static GamepadLogReportController GetOrCreateInstance()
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
		_Instance = new GamepadLogReportController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GamepadLogReportController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
