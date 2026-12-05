using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Typing;
using UnrealEngine;

[Controller(0)]
public class LogReportController : UiControllerBase
{
	private string ClientVersion = "";

	private TimerHandle? LogReportTimer;

	private static LogReportController? _Instance;

	public static LogReportController Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		ClientVersion = BaseConfigController.Instance.GetVersionString();
		int? intConfig = ConfigCommonParamById.GetIntConfig("LogReportTimeCheckPeriod");
		if (!intConfig.HasValue || intConfig == 0)
		{
			return false;
		}
		LogReportTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)CheckLogReport, (float)(intConfig.Value * TimeUtil.Instance.InverseMillisecond), 1f, (Stat)null, (string)null, false);
		return true;
	}

	protected override bool OnClear()
	{
		if (LogReportTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(LogReportTimer);
			LogReportTimer = null;
		}
		return true;
	}

	public void LogReport(CommonLogData logData)
	{
		if (logData.event_id == "")
		{
			Log.Instance.Error((ELogModule)137, (ELogAuthor)31, "event_id 不能为空", new ReadOnlySpan<(string, object)>(("logData", (object)logData)));
		}
		SetLogDataInfo(logData);
		ThinkingAnalyticsReporter.Instance.Report("c" + logData.event_id, Json.Encode((object)logData, (JsonSerializerOptions)null) ?? "");
	}

	public void UnitLogReport(IUnitLogData logData)
	{
		LogReportModel.Instance.GetTimerAssemblyLogData(logData.event_id)?.SetLogDataToAssembly(logData);
	}

	private void SetLogDataInfo(CommonLogData logData)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		logData.client_version = ClientVersion;
		logData.platform = LoginModel.Instance.Platform;
		if (logData is PlayerCommonLogData playerCommonLogData)
		{
			playerCommonLogData.player_id = PlayerInfoModel.Instance.GetId()?.ToString() ?? "0";
			playerCommonLogData.client_platform = KuroApplication.IniPlatformName();
			if (KuroSdkController.Instance.CanUseSdk())
			{
				playerCommonLogData.device_id = UKuroSDKManager.GetBasicInfo().DeviceId;
			}
			playerCommonLogData.net_status = ((object)PlatformModel.Instance.GetNetStatus()/*cast due to constrained. prefix*/).ToString();
			playerCommonLogData.world_level = WorldLevelModel.Instance.CurWorldLevel.ToString() ?? "0";
			playerCommonLogData.player_level = FunctionModel.Instance.GetPlayerLevel()?.ToString() ?? "0";
			playerCommonLogData.world_own_id = (GameModeModel.Instance.IsMulti ? CreatureModel.Instance.GetWorldOwner().ToString() : "0");
		}
	}

	private void CheckLogReport(float delta)
	{
		ICollection<AssemblyLogData> allTimerAssemblyLogData = LogReportModel.Instance.GetAllTimerAssemblyLogData();
		List<string> list = new List<string>();
		foreach (AssemblyLogData item in allTimerAssemblyLogData)
		{
			if (item.SendTimePeriod == 0)
			{
				continue;
			}
			item.SendTimeAccumulate += delta;
			if (!(item.SendTimeAccumulate < (double)item.SendTimePeriod))
			{
				item.SendTimeAccumulate = 0.0;
				if (item.CheckIsSend())
				{
					list.Add(item.AssemblyId);
					CommonLogData assemblyLogInfo = item.AssemblyLogInfo;
					SetLogDataInfo(assemblyLogInfo);
					ThinkingAnalyticsReporter.Instance.Report("c" + assemblyLogInfo.event_id, Json.Encode((object)assemblyLogInfo, (JsonSerializerOptions)null) ?? "");
					item.AfterSend();
				}
			}
		}
		Log.Instance.Info((ELogModule)137, (ELogAuthor)38, "已发送集合日志Id", new ReadOnlySpan<(string, object)>(("AssemblyIdList", (object)list)));
	}

	public static LogReportController GetOrCreateInstance()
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
		_Instance = new LogReportController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LogReportController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
