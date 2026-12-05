using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Launcher.BaseConfig;
using UnrealEngine;

public static class ReconnectProcessReporter
{
	public static void ReportReconnectProcess(EReconnectProcessStep reconvStep, ErrorCode code = (ErrorCode)0)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected I4, but got Unknown
		SdkLoginConfig sdkLoginConfig = LoginModel.Instance.GetSdkLoginConfig();
		ReconvProcessLink reconvProcessLink = new ReconvProcessLink();
		reconvProcessLink.s_trace_id = ReConnectModel.Instance.ReconvTraceId;
		reconvProcessLink.s_player_id = PlayerInfoModel.Instance.GetId()?.ToString() ?? "0";
		reconvProcessLink.s_user_id = sdkLoginConfig?.Uid ?? "";
		reconvProcessLink.s_user_name = sdkLoginConfig?.UserName ?? LoginModel.Instance.GetAccount();
		reconvProcessLink.s_reconv_step = reconvStep.ToString();
		reconvProcessLink.s_app_version = UKuroLauncherLibrary.GetAppVersion();
		reconvProcessLink.s_launcher_version = LocalStorage.GetDeviceSaved(ELocalStorageDeviceKey.LauncherPatchVersion, reconvProcessLink.s_app_version);
		reconvProcessLink.s_resource_version = LocalStorage.GetDeviceSaved(ELocalStorageDeviceKey.PatchVersion, reconvProcessLink.s_app_version);
		reconvProcessLink.s_client_version = BaseConfigController.Instance.GetVersionString();
		reconvProcessLink.i_error_code = (int)code;
		LogReportController.Instance.LogReport(reconvProcessLink);
	}
}
