using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.NetworkDetection;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using UnrealEngine;

namespace CSharpScript.Launcher.LogUpload;

public class LauncherLogUpload : Singleton
{
	private bool EnableAutoSend;

	private const int AdmissibleSize = 5;

	private ILogUploadParams? LogUploadParams;

	private string StartTime = "";

	private const int MaxUploadBackUpLogNum = 20;

	private string UserId = "";

	private const string SendedLogPath = "Logs/Sendedlogs.json";

	private ILocalSendedSave? SendedLogs;

	private string RuleSuffix = "";

	private static LauncherLogUpload? _instance;

	public static LauncherLogUpload Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LauncherLogUpload();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		if (AppUtil.IsPioneerApp())
		{
			UKuroStaticLibrary.ResetHttpMaxFlushTimeSeconds();
			EnableAutoSend = true;
		}
		UKuroTencentCOSLibrary.EnableAuthorization(false);
		ILogReport logReport = BaseConfigController.Instance.GetCdnReturnConfigInfo()?.LogReport;
		if (logReport != null)
		{
			UKuroTencentCOSLibrary.SetSendLogConfig("", "", logReport.name, logReport.region);
		}
		else
		{
			LauncherLog.Instance.Error("CDN下发数据未配置腾讯云对象存储相关配置！", default(ReadOnlySpan<(string, object)>));
		}
		UKuroTencentCOSLibrary.SetAdmissibleValue(5);
		FOnPrepareSendDelegate val = DelegateUtils.ToManualReleaseDelegate<FOnPrepareSendDelegate>((Delegate)new _003C_003EA_007B00000003_007D<TArray<string>>(PreSendFiles));
		FOnPostSended val2 = DelegateUtils.ToManualReleaseDelegate<FOnPostSended>((Delegate)new _003C_003EA_007B00000003_007D<TArray<string>>(PostSended));
		UKuroTencentCOSLibrary.SetHandleFunc(ref val, ref val2);
		if (EnableAutoSend)
		{
			if (CSharpScript.Launcher.Platform.Platform.Instance.IsPcOrGamepadPlatform())
			{
				UKuroTencentCOSLibrary.EnableAutoSendWhenExit();
			}
			if (CSharpScript.Launcher.Platform.Platform.Instance.IsMobilePlatform() && UKuroLauncherLibrary.GetNetworkConnectionType() == 4)
			{
				FOnProgress onProgress = DelegateUtils.ToManualReleaseDelegate<FOnProgress>((Delegate)new Action<ESendState, float>(OnAutoSendProgres));
				SendLog(onProgress, new SendLogReason
				{
					Reason = ELauncherLogUploadReason.Manual
				});
			}
		}
	}

	public void SetParams(ILogUploadParams params_)
	{
		LogUploadParams = params_;
	}

	private string LauncherLogUploadReasonToString(ELauncherLogUploadReason reason)
	{
		return reason switch
		{
			ELauncherLogUploadReason.Manual => "C001", 
			ELauncherLogUploadReason.Customer => "KF001", 
			ELauncherLogUploadReason.ErrorPopup => "C002", 
			ELauncherLogUploadReason.ErrorPopupWithCode => "C", 
			_ => "", 
		};
	}

	private void SetRuleSuffix(ISendLogReason reason)
	{
		if (reason.Reason == ELauncherLogUploadReason.ErrorPopupWithCode)
		{
			if (!string.IsNullOrEmpty(reason.Info))
			{
				if (Regex.IsMatch(reason.Info, "^\\d+$"))
				{
					RuleSuffix = LauncherLogUploadReasonToString(reason.Reason) + reason.Info;
					return;
				}
				RuleSuffix = "";
				LauncherLog.Instance.Warn("[LauncherLogUpload] 以错误码弹窗模式上报，但是错误码格式错误（非纯数字）！默认回退成旧版本，不含规则码后缀！", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				RuleSuffix = "";
				LauncherLog.Instance.Warn("[LauncherLogUpload] 以错误码弹窗模式上报，但是忘记传错误码！默认回退成旧版本，不含规则码后缀！", default(ReadOnlySpan<(string, object)>));
			}
		}
		else
		{
			RuleSuffix = LauncherLogUploadReasonToString(reason.Reason);
		}
	}

	private void OnAutoSendProgres(ESendState State, float Rate)
	{
		if (State == ESendState.ESS_Done || State == ESendState.ESS_Fail)
		{
			UKuroTencentCOSLibrary.SetIsAutoSend(false);
		}
	}

	public void PostSended(in TArray<string> SendedFiles)
	{
		if (SendedLogs == null)
		{
			SendedLogs = new ILocalSendedSave
			{
				Paths = new List<string>()
			};
		}
		string logFilename = KuroLoggingLibrary.GetLogFilename();
		int num = SendedFiles.Num();
		for (int i = 0; i < num; i++)
		{
			string text = SendedFiles.Get(i);
			if (!text.EndsWith(logFilename) && !SendedLogs.Paths.Contains(text))
			{
				SendedLogs.Paths.Add(text);
			}
		}
		UKuroStaticLibrary.SaveStringToFile(LauncherJson.Stringify(SendedLogs), UKuroLauncherLibrary.GameSavedDir() + "Logs/Sendedlogs.json", false);
	}

	public void PreSendFiles(in TArray<string> FileNames)
	{
		TArray<string> val = new TArray<string>();
		List<string> list = new List<string>();
		int num = FileNames.Num();
		for (int i = 0; i < num; i++)
		{
			string text = FileNames.Get(i);
			if (IsDir(text))
			{
				continue;
			}
			string text2 = text.Split('/')[^1].ToLower();
			string[] array = text2.Split('.');
			string text3 = null;
			if (array.Length > 1)
			{
				text3 = array[^1];
			}
			if (text2 == "cgsdk_.log")
			{
				val.Add(text);
			}
			else if (text2.StartsWith("client") && !text2.StartsWith("client_") && !(text3 != "log"))
			{
				if (text2.StartsWith("client-"))
				{
					list.Add(text);
				}
				else
				{
					val.Add(text);
				}
			}
		}
		string text4 = UKuroLauncherLibrary.GameSavedDir() + "Logs/Sendedlogs.json";
		if (UKuroStaticLibrary.FileExists(text4))
		{
			string text5 = null;
			UKuroStaticLibrary.LoadFileToString(ref text5, text4);
			SendedLogs = LauncherJson.Parse<ILocalSendedSave>(text5);
			if (SendedLogs != null)
			{
				HashSet<string> hashSet = new HashSet<string>(list);
				List<string> paths = SendedLogs.Paths;
				SendedLogs.Paths = new List<string>();
				foreach (string item in paths)
				{
					if (hashSet.Contains(item))
					{
						SendedLogs.Paths.Add(item);
					}
				}
			}
		}
		if (list.Count > 20)
		{
			list.Sort();
			list.RemoveRange(0, list.Count - 20);
		}
		if (SendedLogs != null)
		{
			HashSet<string> hashSet2 = new HashSet<string>(SendedLogs.Paths);
			List<string> list2 = new List<string>();
			foreach (string item2 in list)
			{
				if (!hashSet2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
			list = list2;
		}
		if (list.Count > 0)
		{
			Match match = Regex.Match(list[0], "\\d{4}.\\d{1,2}.\\d{1,2}-\\d{1,2}.\\d{1,2}.\\d{1,2}");
			if (match.Success && match.Groups.Count > 0)
			{
				StartTime = match.Groups[0].Value;
			}
		}
		foreach (string item3 in list)
		{
			val.Add(item3);
		}
		string engineIniPath = UKuroTencentCOSLibrary.GetEngineIniPath();
		if (!string.IsNullOrEmpty(engineIniPath) && UKuroStaticLibrary.FileExists(engineIniPath))
		{
			val.Add(engineIniPath);
		}
		bool flag = UKuroTencentCOSLibrary.IsAutoSendWhenExitRunning();
		string suffix = LauncherLogUploadReasonToString(ELauncherLogUploadReason.Manual);
		string text6 = (flag ? GetSendZipName(suffix) : GetSendZipName(RuleSuffix));
		if (flag)
		{
			UKuroTencentCOSLibrary.SetIsAutoSend(false);
		}
		RuleSuffix = "";
		UKuroTencentCOSLibrary.SetFilesToSend(ref val);
		UKuroTencentCOSLibrary.SetSendLogZipName(text6);
		UKuroTencentCOSLibrary.SetCloudPath(GetFullPath(text6));
	}

	private bool IsDir(string path)
	{
		return UKuroStaticLibrary.DirectoryExists(path);
	}

	private string GetSendZipPlatformName()
	{
		string text = KuroApplication.IniPlatformName();
		switch (text)
		{
		case "XboxOne":
		case "XSX":
		case "WinGDK":
			return "Xbox";
		case "Android":
		case "Windows":
		case "PS5":
		case "IOS":
		case "Mac":
		case "Linux":
		case "OpenHarmony":
			return text;
		default:
			LauncherLog.Instance.Error("未识别的平台, 默认归类到Default分类下", ("平台名", (object)text));
			return "Default";
		}
	}

	private string GetSendZipName(string suffix)
	{
		UpdateUserId();
		string text = "";
		if (StartTime != "")
		{
			text = StartTime + "-";
		}
		string text2 = ((suffix == "") ? "" : ("-" + suffix));
		DateTime now = DateTime.Now;
		int year = now.Year;
		int month = now.Month;
		int day = now.Day;
		string text3 = $"{year}.{month}.{day}-{now.Hour}.{now.Minute}.{now.Second}";
		if (UserId == "")
		{
			return text + text3 + text2 + ".zip";
		}
		return $"{UserId}-{text}{text3}{text2}.zip";
	}

	private string GetFullPath(string zipName)
	{
		DateTime now = DateTime.Now;
		string text = now.Year.ToString();
		string text2 = now.Month.ToString();
		string text3 = now.Day.ToString();
		return "/" + text + "/" + text2 + "/" + text3 + "/" + GetSendZipPlatformName() + "/" + zipName;
	}

	public void SendLog(FOnProgress OnProgress, ISendLogReason? reason = null)
	{
		RuleSuffix = "";
		if (reason != null)
		{
			SetRuleSuffix(reason);
		}
		UKuroTencentCOSLibrary.SendLogToTencentCOS(ref OnProgress);
	}

	private void UpdateUserId()
	{
		string text = "";
		if (LogUploadParams.Net.IsServerConnected())
		{
			text = LogUploadParams.PlayerInfoModel.GetId()?.ToString() ?? "";
		}
		else
		{
			int? num = LogUploadParams.LocalStorage.GetRecentlyLoginUid();
			if (num.HasValue)
			{
				text = num.ToString();
			}
		}
		string text2 = "0";
		if (LogUploadParams.KuroSdkController.CanUseSdk())
		{
			text2 = LogUploadParams.LoginModel?.GetSdkLoginConfigUid() ?? "0";
		}
		UserId = text2 + "-" + text;
		LauncherLog.Instance.Info("获取日志上传UID", ("UID", (object)UserId));
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LauncherLogUpload? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LauncherLogUpload()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
