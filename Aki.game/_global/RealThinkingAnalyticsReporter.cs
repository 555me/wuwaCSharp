using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Typing;
using UnrealEngine;

public class RealThinkingAnalyticsReporter : Singleton
{
	private readonly Stat TrackStat = Stat.Create("ThinkingAnalyticsReporter.Track", "", "");

	private FOnTimeCalibrated? OnCalibrateDelegate;

	private static RealThinkingAnalyticsReporter? _instance;

	public static RealThinkingAnalyticsReporter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new RealThinkingAnalyticsReporter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		EventSystem.Instance.Add(EEventName.OnGetPlayerBasicInfo, (Action)OnGetPlayerBasicInfo);
		EventSystem.Instance.Add(EEventName.LogOut, (Action)LogOut);
		EventSystem.Instance.Add(EEventName.OnSetLoginServerId, (Action)SwitchToLoginServerConfig);
	}

	private void OnGetPlayerBasicInfo()
	{
		UThinkingAnalytics.Login(PlayerInfoModel.Instance.GetId().ToString(), 0);
	}

	private void LogOut()
	{
		UThinkingAnalytics.Logout(0);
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
		if (loginServerById?.TDCfg != null)
		{
			val = loginServerById.TDCfg;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("ServerId", text);
			buffer[1] = ("AppID", val.AppID);
			buffer[2] = ("URL", val.URL);
			instance.Info((ELogModule)6, (ELogAuthor)3, "使用LoginServer的数数配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (val != null)
		{
			string uRL = val.URL;
			string appID = val.AppID;
			if (UThinkingAnalytics.HasInstanceInitialized(0))
			{
				bool flag = false;
				if (text != null && UThinkingAnalytics.GetServerUrl(0) != uRL)
				{
					flag = true;
				}
				if (appID != null && UThinkingAnalytics.GetAppId(0) != appID)
				{
					flag = true;
				}
				if (flag)
				{
					UThinkingAnalytics.DestroyInstance(0, true);
				}
			}
			UThinkingAnalytics.InitializeDefaultInsWithURL_Appid(uRL, appID, 1f, 1000, 10000f, true, 10f, true);
			if (OnCalibrateDelegate == null)
			{
				OnCalibrateDelegate = DelegateUtils.ToManualReleaseDelegate<FOnTimeCalibrated>((Delegate)new Action<int>(OnCalibrate));
			}
			UThinkingAnalytics.CalibrateTime(ref OnCalibrateDelegate, 0);
			Log.Instance.Info((ELogModule)57, (ELogAuthor)9, "数数上报实例已重新创建！", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)9, "未找到 " + text + " 对应的数数上报配置", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void Report(string key, string jsonLog)
	{
		FThinkingAnalyticsForCSharp.Track(key, jsonLog, 0);
	}

	private void OnCalibrate(int index)
	{
		if (!UThinkingAnalytics.HasInstanceTimeCalibrated(index))
		{
			Log.Instance.Info((ELogModule)140, (ELogAuthor)9, "数数上报时间校准失败，可以因为以下问题导致：1.CDN数数上报配置错误；2.网络原因连接不上。", default(ReadOnlySpan<(string, object)>));
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		RealThinkingAnalyticsReporter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static RealThinkingAnalyticsReporter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
