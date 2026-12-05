using System.Collections.Generic;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.Ui;
using UnrealEngine;

namespace CSharpScript.Launcher.Util;

public class LauncherLanguageLib : Singleton
{
	private const int TEXTLANGUAGE = 51;

	private const int VOICELANGUAGE = 52;

	private const string CHS = "zh-Hans";

	private const string CHT = "zh-Hant";

	private const string CHINESE_ISO639_1 = "zh";

	public const string ENGLISH_ISO639_1 = "en";

	private const string JAPANESE_ISO639_1 = "ja";

	public const string KOREAN_ISO639_1 = "ko";

	private const string RUSSIA_ISO639_1 = "ru";

	private const string GERMANY_ISO639_1 = "de";

	private const string SPAIN_ISO639_1 = "es";

	private const string PORTUGAL_ISO639_1 = "pt";

	private const string INDONESIA_ISO639_1 = "id";

	private const string FRANCE_ISO639_1 = "fr";

	private const string VIETNAM_ISO639_1 = "vi";

	private const string THAILAND_ISO639_1 = "th";

	private readonly string[] AVAILABLE_LANGUAGES = new string[13]
	{
		"zh-Hans", "en", "ja", "ko", "ru", "zh-Hant", "de", "es", "pt", "id",
		"fr", "vi", "th"
	};

	private const string CHS_AUDIO = "zh";

	private const string PUBLICATION_TYPE = "Publication";

	private readonly List<LaunchLangDefine> LanguageList = new List<LaunchLangDefine>
	{
		new LaunchLangDefine(0, "zh-Hans", "zh"),
		new LaunchLangDefine(1, "en", "en"),
		new LaunchLangDefine(2, "ja", "ja"),
		new LaunchLangDefine(3, "ko", "ko"),
		new LaunchLangDefine(4, "ru", "en"),
		new LaunchLangDefine(5, "zh-Hant", "zh"),
		new LaunchLangDefine(6, "de", "en"),
		new LaunchLangDefine(7, "es", "en"),
		new LaunchLangDefine(8, "pt", "en"),
		new LaunchLangDefine(9, "id", "en"),
		new LaunchLangDefine(10, "fr", "en"),
		new LaunchLangDefine(11, "vi", "en"),
		new LaunchLangDefine(12, "th", "en")
	};

	public readonly Dictionary<string, Culture> LanguageCultureMap = new Dictionary<string, Culture>
	{
		["zh-Hans"] = (Culture)11,
		["en"] = (Culture)0,
		["ja"] = (Culture)10,
		["ko"] = (Culture)9,
		["ru"] = (Culture)6,
		["zh-Hant"] = (Culture)12,
		["de"] = (Culture)3,
		["es"] = (Culture)4,
		["pt"] = (Culture)14,
		["id"] = (Culture)16,
		["fr"] = (Culture)1,
		["vi"] = (Culture)17,
		["th"] = (Culture)18
	};

	private readonly Dictionary<int, LaunchLangDefine> LanguageTypeMap = new Dictionary<int, LaunchLangDefine>();

	private readonly Dictionary<string, LaunchLangDefine> LanguageCodeMap = new Dictionary<string, LaunchLangDefine>();

	private string? PackageLanguageInternal;

	private string? PackageAudioLanguage;

	private bool IsInit;

	private static LauncherLanguageLib? _instance;

	public string? PackageLanguage
	{
		get
		{
			return PackageLanguageInternal;
		}
		private set
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			PackageLanguageInternal = value;
			ULGUIFontData.SetAllFontCurrentCulture(LanguageCultureMap[value]);
		}
	}

	public static LauncherLanguageLib Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LauncherLanguageLib();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	protected override bool OnInit()
	{
		foreach (LaunchLangDefine language in LanguageList)
		{
			LanguageTypeMap[language.LanguageType] = language;
			LanguageCodeMap[language.LanguageCode] = language;
		}
		return true;
	}

	public string GetDefaultCulture(string currentCulture)
	{
		if (currentCulture.Contains("zh"))
		{
			return "zh-Hans";
		}
		return "en";
	}

	private Dictionary<int, double>? LoadPlayMenuInfo()
	{
		int? global = LauncherStorageLib.Instance.GetGlobal<int?>(ELauncherStorageGlobalKey.TextLanguage);
		int? global2 = LauncherStorageLib.Instance.GetGlobal<int?>(ELauncherStorageGlobalKey.VoiceLanguage);
		if (global.HasValue && global2.HasValue)
		{
			return new Dictionary<int, double>
			{
				[51] = global.Value,
				[52] = global2.Value
			};
		}
		Dictionary<int, double> global3 = LauncherStorageLib.Instance.GetGlobal<Dictionary<int, double>>(ELauncherStorageGlobalKey.MenuData);
		if (global3 == null)
		{
			string global4 = LauncherStorageLib.Instance.GetGlobal(ELauncherStorageGlobalKey.PlayMenuInfo, string.Empty);
			if (!string.IsNullOrEmpty(global4))
			{
				Dictionary<string, double> dictionary = LauncherJson.Parse<Dictionary<string, double>>(global4);
				if (dictionary != null)
				{
					return LaunchUtil.ObjToMap(dictionary);
				}
			}
		}
		return global3;
	}

	public void Initialize(bool bIsPlayerInEditor)
	{
		if (IsInit)
		{
			return;
		}
		IsInit = true;
		Dictionary<int, double> dictionary = LoadPlayMenuInfo();
		bool flag = dictionary != null;
		if ((flag | bIsPlayerInEditor) || UKuroLauncherLibrary.GetAppInternalUseType() == "Publication")
		{
			Dictionary<int, double> dictionary2 = null;
			if (flag)
			{
				dictionary2 = dictionary;
			}
			else
			{
				dictionary2 = new Dictionary<int, double>();
				dictionary2[51] = LauncherConfigLib.Instance.GetMenuConfigByFunctionId(51)?.OptionsDefault ?? 0;
				dictionary2[52] = LauncherConfigLib.Instance.GetMenuConfigByFunctionId(52)?.OptionsDefault ?? 0;
			}
			LaunchLangDefine launchLangDefine = (dictionary2.TryGetValue(51, out var value) ? GetLanguageDefineByType((int)value) : null);
			PackageLanguage = ((launchLangDefine != null) ? launchLangDefine.LanguageCode : "en");
			LaunchLangDefine launchLangDefine2 = (dictionary2.TryGetValue(52, out var value2) ? GetLanguageDefineByType((int)value2) : null);
			PackageAudioLanguage = ((launchLangDefine2 != null) ? launchLangDefine2.AudioCode : "en");
			return;
		}
		string text = UKismetSystemLibrary.GetDefaultLanguage().ToString();
		string defaultCulture = GetDefaultCulture(text);
		TArray<string> val = new TArray<string>();
		for (int i = 0; i < AVAILABLE_LANGUAGES.Length; i++)
		{
			val.Add(AVAILABLE_LANGUAGES[i]);
		}
		string text2 = UKismetInternationalizationLibrary.GetSuitableCulture(ref val, text, defaultCulture).ToString();
		bool flag2 = LauncherConfigLib.Instance.IsLanguageValid(text2);
		text2 = (flag2 ? text2 : GetDefaultCulture(text2));
		if (!flag2)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("targetLanguage", text2);
			buffer[1] = ("currentCulture", text);
			instance.Info("当前语种表格配置不允许生效", buffer);
		}
		LauncherLog.Instance.Warn("从本地获取语言配置失败，使用平台的配置", ("targetLanguage", (object)text2));
		LaunchLangDefine languageDefineByCode = GetLanguageDefineByCode(text2);
		if (languageDefineByCode == null)
		{
			PackageLanguage = "en";
			PackageAudioLanguage = "zh";
		}
		else
		{
			PackageLanguage = languageDefineByCode.LanguageCode;
			PackageAudioLanguage = languageDefineByCode.AudioCode;
		}
	}

	public string? GetPackageLanguage()
	{
		return PackageLanguageInternal;
	}

	public void SetPackageLanguage(string language)
	{
		PackageLanguageInternal = language;
	}

	public string? GetPackageAudioLanguage()
	{
		return PackageAudioLanguage;
	}

	public IReadOnlyList<LaunchLangDefine> GetAllLanguageDefines()
	{
		return LanguageList;
	}

	public LaunchLangDefine? GetLanguageDefineByType(int type)
	{
		if (!LanguageTypeMap.TryGetValue(type, out LaunchLangDefine value))
		{
			return null;
		}
		return value;
	}

	public LaunchLangDefine? GetLanguageDefineByCode(string code)
	{
		if (!LanguageCodeMap.TryGetValue(code, out LaunchLangDefine value))
		{
			return null;
		}
		return value;
	}

	public List<string> GetUsedAudioCodes()
	{
		HashSet<string> hashSet = new HashSet<string>();
		string packageAudioLanguage = GetPackageAudioLanguage();
		if (packageAudioLanguage != null)
		{
			hashSet.Add(packageAudioLanguage);
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		foreach (LaunchLangDefine language in LanguageList)
		{
			if (!hashSet2.Contains(language.AudioCode))
			{
				hashSet2.Add(language.AudioCode);
				string key = "UseLanguage_" + language.AudioCode;
				string deviceSavedString = LauncherStorageLib.Instance.GetDeviceSavedString(key, "");
				if (!string.IsNullOrEmpty(deviceSavedString) && deviceSavedString.Trim().Length > 0)
				{
					hashSet.Add(language.AudioCode);
				}
			}
		}
		List<string> list = new List<string>(hashSet);
		LauncherLog.Instance.Info("GetUsedAudioCodes", ("usedAudioCodes", (object)string.Join(",", list)));
		return list;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LauncherLanguageLib? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LauncherLanguageLib()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
