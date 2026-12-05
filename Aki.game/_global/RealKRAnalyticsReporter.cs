using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Typing;
using UnrealEngine;

public class RealKRAnalyticsReporter : Singleton
{
	private readonly Stat TrackStat = Stat.Create("KRAnalyticsReporter.Track", "", "");

	private FKAOnTimeCalibrated? OnCalibrateDelegate;

	private static RealKRAnalyticsReporter? _instance;

	public static RealKRAnalyticsReporter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new RealKRAnalyticsReporter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		EventSystem.Instance.Add(EEventName.OnGetPlayerBasicInfo, (Action)Instance.OnGetPlayerBasicInfo);
		EventSystem.Instance.Add(EEventName.LogOut, (Action)Instance.LogOut);
		EventSystem.Instance.Add(EEventName.OnSetLoginServerId, (Action)Instance.SwitchToLoginServerConfig);
	}

	private void OnGetPlayerBasicInfo()
	{
		UKuroAnalytics.Login(PlayerInfoModel.Instance.GetId().ToString(), 0);
	}

	private void LogOut()
	{
		UKuroAnalytics.Logout(0);
	}

	private void SwitchToLoginServerConfig()
	{
		if (!KuroSdkController.Instance.GetIfGlobalSdk() || BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip())
		{
			return;
		}
		string text = LoginModel.Instance?.GetServerId();
		ITDConfig val = null;
		ILoginServersData loginServerById = BaseConfigController.Instance.GetLoginServerById(text);
		if (loginServerById?.KDCfg != null)
		{
			val = loginServerById.KDCfg;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("ServerId", text);
			buffer[1] = ("AppID", val.AppID);
			buffer[2] = ("URL", val.URL);
			instance.Info((ELogModule)6, (ELogAuthor)3, "使用LoginServer的KuroData配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (val != null)
		{
			string uRL = val.URL;
			string appID = val.AppID;
			if (UKuroAnalytics.HasInstanceInitialized(0))
			{
				bool flag = false;
				if (text != null && UKuroAnalytics.GetServerUrl(0) != uRL)
				{
					flag = true;
				}
				if (appID != null && UKuroAnalytics.GetAppId(0) != appID)
				{
					flag = true;
				}
				if (flag)
				{
					UKuroAnalytics.DestroyInstance(0, true);
				}
			}
			UKuroAnalytics.InitializeDefaultInsWithURL_Appid(uRL, appID, 1f, 1000, 10000f, true, 10f, true);
			if (OnCalibrateDelegate == null)
			{
				OnCalibrateDelegate = DelegateUtils.ToManualReleaseDelegate<FKAOnTimeCalibrated>((Delegate)new Action<int>(OnCalibrate));
			}
			UKuroAnalytics.CalibrateTime(ref OnCalibrateDelegate, 0);
			Log.Instance.Info((ELogModule)55, (ELogAuthor)9, "KuroData上报实例已重新创建！", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Log.Instance.Error((ELogModule)55, (ELogAuthor)9, "未找到 " + text + " 对应的KuroData上报配置", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void Report(string key, string jsonLog)
	{
		FKuroAnalyticsForCSharp.Track(key, jsonLog, 0);
	}

	private void OnCalibrate(int index)
	{
		if (!UKuroAnalytics.HasInstanceTimeCalibrated(index))
		{
			Log.Instance.Info((ELogModule)137, (ELogAuthor)9, "KuroData上报时间校准失败，可以因为以下问题导致：1.CDNKuroData上报配置错误；2.网络原因连接不上。", default(ReadOnlySpan<(string, object)>));
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		RealKRAnalyticsReporter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static RealKRAnalyticsReporter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
