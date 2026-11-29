using System;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Launcher.ThinkDataReport;

public class RealKRDataLaunchReporter
{
	public static void InitializeInstance()
	{
		if (!BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip())
		{
			ITDConfig iTDConfig = BaseConfigModel.Instance.EntryJson?.KDCfg;
			if (iTDConfig != null)
			{
				InitializeDefaultInstanceWithUrlAppId(iTDConfig?.URL, iTDConfig?.AppID);
				CalibrateInstanceTime();
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("Url", iTDConfig?.URL);
				buffer[1] = ("AppID", iTDConfig?.AppID);
				buffer[2] = ("Index", 0);
				instance.Info("[KuroData] 启动创建KuroData实例", buffer);
			}
			else
			{
				LauncherLog.Instance.Error("[KuroData] CDN下发数据未配置KuroData上报相关配置，创建上报实例失败！", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	private static void InitializeDefaultInstanceWithUrlAppId(string? serverUrl = null, string? appId = null)
	{
		bool flag = false;
		string text = null;
		string text2 = null;
		if (UKuroAnalytics.HasInstanceInitialized(0))
		{
			if (serverUrl != null)
			{
				text = UKuroAnalytics.GetServerUrl(0);
				if (text != serverUrl)
				{
					flag = true;
				}
			}
			if (appId != null)
			{
				text2 = UKuroAnalytics.GetAppId(0);
				if (text2 != appId)
				{
					flag = true;
				}
			}
			if (flag)
			{
				UKuroAnalytics.DestroyInstance(0, false);
			}
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("needRemoveInstance", flag);
		buffer[1] = ("oldServerUrl", text);
		buffer[2] = ("oldAppId", text2);
		buffer[3] = ("serverUrl", serverUrl);
		buffer[4] = ("AppId", appId);
		instance.Info("[KuroData] InitializeDefaultInstanceWithUrlAppId", buffer);
		if (serverUrl != null && appId != null)
		{
			UKuroAnalytics.InitializeDefaultInsWithURL_Appid(serverUrl, appId, 1f, 1000, 10000f, true, 10f, true);
		}
		else
		{
			UKuroAnalytics.Initialize();
		}
		ThinkDataLaunchReporter.Instance.ClientVersion = BaseConfigController.Instance.GetVersionString();
		UKuroAnalytics.Logout(0);
	}

	private static void OnTimeCalibrateEnd(int index)
	{
		if (!UKuroAnalytics.HasInstanceTimeCalibrated(index))
		{
			LauncherLog.Instance.Info("[KuroData] KuroData上报时间校准失败，可以因为以下问题导致：1.CDN KuroData上报配置错误；2.网络原因连接不上。", default(ReadOnlySpan<(string, object)>));
		}
	}

	public static void CalibrateInstanceTime()
	{
		FKAOnTimeCalibrated val = DelegateUtils.ToManualReleaseDelegate<FKAOnTimeCalibrated>((Delegate)new Action<int>(OnTimeCalibrateEnd));
		UKuroAnalytics.CalibrateTime(ref val, 0);
	}

	public static void Report(string key, string jsonLog)
	{
		FKuroAnalyticsForCSharp.Track(key, jsonLog);
	}
}
