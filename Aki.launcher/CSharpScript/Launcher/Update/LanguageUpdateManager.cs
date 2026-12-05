using System.Collections.Generic;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.Update;

public class LanguageUpdateManager : Singleton
{
	private bool Initialized;

	private readonly Dictionary<string, LanguageUpdater> UpdaterMap = new Dictionary<string, LanguageUpdater>();

	private readonly List<int> AllLanguageType = new List<int>();

	private static LanguageUpdateManager? _instance;

	public static LanguageUpdateManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LanguageUpdateManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init(UObject worldContext)
	{
		if (Initialized)
		{
			return;
		}
		AppPathMisc appPathMisc = new AppPathMisc();
		foreach (LaunchLangDefine allLanguageDefine in LauncherLanguageLib.Instance.GetAllLanguageDefines())
		{
			if (UpdaterMap.ContainsKey(allLanguageDefine.AudioCode))
			{
				continue;
			}
			LanguageUpdater languageUpdater = new LanguageUpdater();
			languageUpdater.LanguageCode = allLanguageDefine.AudioCode;
			languageUpdater.Downloader = new UrlPrefixDownload();
			languageUpdater.VersionMisc = new LanguageVersionMisc(languageUpdater.LanguageCode);
			LanguageUpdateUiEvent languageUpdateUiEvent = null;
			UpdateReportEvent reportEvent = new UpdateReportEvent("in-game-" + languageUpdater.LanguageCode);
			languageUpdateUiEvent = new LanguageUpdateUiEvent();
			languageUpdater.DiffResInfo = ResPackageInfo.GetLanguageInfo(languageUpdater.LanguageCode);
			ResPackageInfo languageInfo = ResPackageInfo.GetLanguageInfo(languageUpdater.LanguageCode);
			List<ResPackageInfo> list = new List<ResPackageInfo> { languageInfo };
			foreach (KeyValuePair<string, ResPackageInfo> roleVoiceInfo in ResPackageInfo.RoleVoiceInfos)
			{
				if (roleVoiceInfo.Key.Split('_')[^1] == languageUpdater.LanguageCode)
				{
					list.Add(roleVoiceInfo.Value);
					languageUpdater.RoleVoiceResInfos.Add(roleVoiceInfo.Value);
				}
			}
			languageUpdater.DiffUpdater = new DiffUpdate(list, languageUpdater.Downloader, languageUpdateUiEvent, reportEvent, forceUpdate: true, EUpdateType.IndependentLang);
			UpdaterMap[languageUpdater.LanguageCode] = languageUpdater;
			languageUpdater.Init(worldContext, languageUpdateUiEvent);
			AllLanguageType.Add(allLanguageDefine.LanguageType);
		}
		Initialized = true;
	}

	public List<int> GetAllLanguageTypeForAudio()
	{
		return AllLanguageType;
	}

	public List<LanguageVersionMisc> GetAllLanguagesVersionMisc()
	{
		List<LanguageVersionMisc> list = new List<LanguageVersionMisc>();
		foreach (KeyValuePair<string, LanguageUpdater> item in UpdaterMap)
		{
			list.Add(item.Value.VersionMisc);
		}
		return list;
	}

	public LanguageUpdater GetUpdater(string languageCode)
	{
		return UpdaterMap[languageCode];
	}

	public void StopAllDownload()
	{
		foreach (KeyValuePair<string, LanguageUpdater> item in UpdaterMap)
		{
			item.Value.Pause();
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LanguageUpdateManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LanguageUpdateManager()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
