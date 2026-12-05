using System.Collections.Generic;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.ThinkDataReport;
using CSharpScript.Launcher.Util;

namespace CSharpScript.Launcher;

public class HotPatchLoginReport
{
	public static void HotPatchLogAppendDefaultData(HotPatchLog data)
	{
		data.s_version = HotPatchLogReport.Instance.Version;
		data.client_platform = HotPatchLogReport.Instance.Platform;
		data.s_client_version = ThinkDataLaunchReporter.Instance.ClientVersion;
		data.device_id = HotPatchLogReport.Instance.DeviceId;
	}

	public static HotPatchLog CreateHotPatchLog(string eventId, string s_step_result, string? s_step_id = null, string? uniqueId = null, string? playerId = null, string? s_url_prefix = null)
	{
		HotPatchLog hotPatchLog = new HotPatchLog
		{
			event_id = eventId,
			s_step_result = s_step_result,
			s_url_prefix = s_url_prefix,
			s_step_id = (s_step_id ?? eventId),
			unique_id = (uniqueId ?? ""),
			player_id = (playerId ?? "")
		};
		HotPatchLogAppendDefaultData(hotPatchLog);
		return hotPatchLog;
	}

	public static Dictionary<string, string> GetDataMapFormHotPatchLog(HotPatchLog log)
	{
		return new Dictionary<string, string>
		{
			["event_id"] = log.event_id,
			["s_version"] = log.s_version ?? "",
			["s_step_result"] = log.s_step_result ?? "",
			["client_platform"] = log.client_platform ?? "",
			["s_client_version"] = log.s_client_version ?? "",
			["s_url_prefix"] = log.s_url_prefix ?? "",
			["s_step_id"] = log.s_step_id ?? "",
			["device_id"] = log.device_id ?? "",
			["unique_id"] = log.unique_id ?? "",
			["player_id"] = log.player_id ?? ""
		};
	}

	public static void Report(HotPatchLog data)
	{
		LauncherSdk.Get().ReportChannelEvent(data);
	}

	public static void ReportGameLoadComplete(HotPatchLog data)
	{
		if (LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.GameLoadCompleteFlag, 0) != 0)
		{
			LauncherSdk.Get().ReportChannelEvent(data);
			return;
		}
		SdkGameLoadComplete sdkReportData = new SdkGameLoadComplete(GetDataMapFormHotPatchLog(data));
		LauncherSdk.Get().AdditionReportForSdk(data, sdkReportData);
		LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.GameLoadCompleteFlag, 1);
	}
}
