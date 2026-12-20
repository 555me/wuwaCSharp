using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.PackageUpdate;
using UnrealEngine;

[Controller(0)]
public class ParallelPackageController : ControllerBase
{
	public bool GmTest;

	private ParallelPackageConfig? Config;

	private bool CurrentLoginShowState;

	private static ParallelPackageController? _Instance;

	public static ParallelPackageController Instance => _Instance;

	protected override bool OnInit()
	{
		InitParallelPackageConfig();
		return true;
	}

	public void TestParallelPackage()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		GmTest = true;
		BaseConfigController.Instance.GetCdnReturnConfigInfo().ParallelPackageDescUrl = new IUpdateUrl
		{
			MainUrl = "https://gm-test.aki-game.com/force_update/OptionalUpdate.json",
			SubUrl = "https://gm-test.aki-game.com/force_update/OptionalUpdate.json"
		};
		InitParallelPackageConfig();
	}

	private void InitParallelPackageConfig()
	{
		string appParallel = UKuroLauncherLibrary.GetAppParallel();
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "InitParallelPackageConfig", new ReadOnlySpan<(string, object)>(("parallelName", (object)appParallel)));
		GetParallelPackageConfig(switchUrl: false, OnInitParallelPackageConfig);
	}

	public void RefreshCdnConfigAndCheckVersion(Action<bool> onNeedUpdate)
	{
		GetParallelPackageConfig(switchUrl: false, (bool state, string data) =>
		{
			OnInitParallelPackageConfig(state, data);
			onNeedUpdate(CheckParallelPackageVersionOnly());
		});
	}

	private void HttpGetInfo(string url, Action<bool, int, string> callBack, int currentTryCount = 0)
	{
		Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "InitParallelPackageConfig", new ReadOnlySpan<(string, object)>(("url", (object)url)));
		Http.Get(url, (Dictionary<string, string>)null, (Action<bool, int, string>)((bool success, int code, string data) =>
		{
			if (!success || code != 200)
			{
				callBack(arg1: false, code, data);
			}
			else
			{
				callBack(arg1: true, code, data);
			}
		}), (float?)null);
	}

	private void GetParallelPackageConfig(bool switchUrl, Action<bool, string> onGetConfig)
	{
		string url = "";
		EntryJson cdnReturnConfigInfo = BaseConfigController.Instance.GetCdnReturnConfigInfo();
		if (cdnReturnConfigInfo == null)
		{
			Log.Instance.Error((ELogModule)116, (ELogAuthor)64, "CDN return config info is null!!", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (cdnReturnConfigInfo.ParallelPackageDescUrl == null)
		{
			url = "";
		}
		else
		{
			url = (switchUrl ? cdnReturnConfigInfo.ParallelPackageDescUrl.MainUrl : cdnReturnConfigInfo.ParallelPackageDescUrl.SubUrl);
		}
		HttpGetInfo(url, (bool state, int code, string data) =>
		{
			if (!state)
			{
				if (switchUrl)
				{
					Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "InitParallelPackageConfig", new ReadOnlySpan<(string, object)>(("Failed to get parallel package config", (object)url)));
					onGetConfig(state, data);
				}
				else
				{
					GetParallelPackageConfig(switchUrl: true, onGetConfig);
				}
			}
			else
			{
				onGetConfig(state, data);
			}
		});
	}

	private void OnInitParallelPackageConfig(bool state, string data)
	{
		if (!state)
		{
			Log.Instance.Info((ELogModule)116, (ELogAuthor)28, "InitParallelPackageConfig fail", new ReadOnlySpan<(string, object)>((data, (object)BaseConfigController.Instance.GetCdnReturnConfigInfo().ParallelPackageDescUrl)));
		}
		else
		{
			Config = Json.Parse<ParallelPackageConfig>(data, (JsonSerializerOptions)null);
		}
	}

	private string GetCacheParallelPackageVersion()
	{
		string global = LocalStorage.GetGlobal<string>(ELocalStorageGlobalKey.ParallelPackageVersion);
		if (global == null)
		{
			return "";
		}
		return global;
	}

	public bool CheckParallelPackageWithCache()
	{
		if (GmTest)
		{
			return true;
		}
		if (CurrentLoginShowState)
		{
			return false;
		}
		string cacheParallelPackageVersion = GetCacheParallelPackageVersion();
		if (GetCurrentPlatformParallelPackageVersionText() == cacheParallelPackageVersion)
		{
			return false;
		}
		return CheckParallelPackage();
	}

	public bool CheckParallelPackage()
	{
		if (!Info.Instance.IsMobilePlatform())
		{
			return false;
		}
		return CheckParallelPackageVersionOnly();
	}

	public bool CheckParallelPackageVersionOnly()
	{
		if (Config == null)
		{
			return false;
		}
		ParallelPackageUrlConfig currentPlatformParallelPackageVersion = GetCurrentPlatformParallelPackageVersion();
		if (currentPlatformParallelPackageVersion == null)
		{
			return false;
		}
		string parentVersion = currentPlatformParallelPackageVersion.parentVersion;
		string childVersion = currentPlatformParallelPackageVersion.childVersion;
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		if (GetSplitAppVersion(parentVersion) != GetSplitAppVersion(appVersion))
		{
			return false;
		}
		if (!float.TryParse(childVersion, out var result) || !float.TryParse(UKuroLauncherLibrary.GetAppChangeList(), out var result2))
		{
			return false;
		}
		return result > result2;
	}

	private string GetSplitAppVersion(string version)
	{
		string[] array = version.Split('.');
		if (array.Length < 2)
		{
			return version;
		}
		return array[0] + "." + array[1];
	}

	private string GetPackageUpdateContentByLanguageCode(string languageCode)
	{
		Dictionary<string, ParallelPackageLanguageContent> languageConfig = Config.languageConfig;
		if (languageConfig == null)
		{
			return "";
		}
		if (!languageConfig.TryGetValue(languageCode, out var value))
		{
			return "";
		}
		return value.content;
	}

	private string GetPackageUpdateTitleByLanguageCode(string languageCode)
	{
		Dictionary<string, ParallelPackageLanguageContent> languageConfig = Config.languageConfig;
		if (languageConfig == null)
		{
			return "";
		}
		if (!languageConfig.TryGetValue(languageCode, out var value))
		{
			return "";
		}
		return value.title;
	}

	private string GetCurrentPlatformParallelPackageVersionText()
	{
		ParallelPackageUrlConfig currentPlatformParallelPackageVersion = GetCurrentPlatformParallelPackageVersion();
		if (currentPlatformParallelPackageVersion == null)
		{
			return "";
		}
		return currentPlatformParallelPackageVersion.parentVersion + "_" + currentPlatformParallelPackageVersion.childVersion;
	}

	private ParallelPackageUrlConfig? GetCurrentPlatformParallelPackageVersion()
	{
		if (Config == null || Config.version == 0)
		{
			return null;
		}
		string text = PublicUtil.Instance.OverridePackageId ?? KuroSdkController.Instance.GetPackageId();
		if (Config.packageConfig == null)
		{
			return null;
		}
		int count = Config.packageConfig.Count;
		for (int i = 0; i < count; i++)
		{
			ParallelPackageUrlConfig parallelPackageUrlConfig = Config.packageConfig[i];
			if (parallelPackageUrlConfig.packageId == text)
			{
				return parallelPackageUrlConfig;
			}
		}
		return null;
	}

	public void TryShowParallelPackageUpdateConfirmBox(ParallelPackageDownloadBoxShowReason reason)
	{
		if (!CheckParallelPackageWithCache())
		{
			return;
		}
		CurrentLoginShowState = true;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ParallelPackageUpdate);
		string packageLanguage = LanguageSystem.Instance.PackageLanguage;
		string text = GetPackageUpdateTitleByLanguageCode(packageLanguage);
		string text2 = GetPackageUpdateContentByLanguageCode(packageLanguage);
		if (text == "")
		{
			text = ConfigMultiTextLang.GetLocalTextNew("ParallelPackageUpdateDefaultTitle", (string)null) ?? "";
		}
		if (text2 == "")
		{
			text2 = ConfigMultiTextLang.GetLocalTextNew("ParallelPackageUpdateDefaultDesc", (string)null) ?? "";
		}
		confirmBoxDataNew.SetTitle(text);
		confirmBoxDataNew.SetTextArgs(text2);
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleTextKey = "ParallelPackageVersionTip";
		bool toggleState = false;
		confirmBoxDataNew.SetToggleFunction((bool isSelectOn) =>
		{
			toggleState = isSelectOn;
		});
		confirmBoxDataNew.CanExecuteCloseFunc = (int selectedIndex) => selectedIndex != 2;
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			PackageUpdateController.Instance.TryOpenParallelPackageUpdateUrl();
			int i_type = ((reason == ParallelPackageDownloadBoxShowReason.Auto) ? 1 : 3);
			ParallelDownloadConfirmBoxOperation logData2 = new ParallelDownloadConfirmBoxOperation
			{
				i_type = i_type
			};
			LogReportController.Instance.LogReport(logData2);
		});
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			ParallelDownloadConfirmBoxOperation logData2 = new ParallelDownloadConfirmBoxOperation
			{
				i_type = 2
			};
			LogReportController.Instance.LogReport(logData2);
		});
		confirmBoxDataNew.SetCloseFunction(() =>
		{
			if (toggleState)
			{
				string currentPlatformParallelPackageVersionText = GetCurrentPlatformParallelPackageVersionText();
				LocalStorage.SetGlobal(ELocalStorageGlobalKey.ParallelPackageVersion, currentPlatformParallelPackageVersionText);
			}
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		if (reason == ParallelPackageDownloadBoxShowReason.Auto)
		{
			AutoShowParallelDownloadConfirmBox logData = new AutoShowParallelDownloadConfirmBox();
			LogReportController.Instance.LogReport(logData);
		}
	}

	public static ParallelPackageController GetOrCreateInstance()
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
		_Instance = new ParallelPackageController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ParallelPackageController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
