using System;
using System.Collections.Generic;
using Aki.Common.Proxy;
using Aki.Config;
using UnrealEngine;

public class LanguageSystem : Singleton, ILanguageSystemProxy
{
	public readonly Dictionary<ELanguageType, ESpeechType> languageSpeechMapping = new Dictionary<ELanguageType, ESpeechType>
	{
		[ELanguageType.Zh] = ESpeechType.Zh,
		[ELanguageType.En] = ESpeechType.En,
		[ELanguageType.Ja] = ESpeechType.Ja,
		[ELanguageType.Ko] = ESpeechType.Ko,
		[ELanguageType.Ru] = ESpeechType.En,
		[ELanguageType.Zht] = ESpeechType.Zh,
		[ELanguageType.De] = ESpeechType.En,
		[ELanguageType.Es] = ESpeechType.En,
		[ELanguageType.Pt] = ESpeechType.En,
		[ELanguageType.Id] = ESpeechType.En,
		[ELanguageType.Fr] = ESpeechType.En,
		[ELanguageType.Vi] = ESpeechType.En,
		[ELanguageType.Th] = ESpeechType.En
	};

	private readonly List<LanguageDefine> languageList = new List<LanguageDefine>
	{
		new LanguageDefine(0, "zh-Hans", "zh"),
		new LanguageDefine(1, "en", "en"),
		new LanguageDefine(2, "ja", "ja"),
		new LanguageDefine(3, "ko", "ko"),
		new LanguageDefine(4, "ru", "en"),
		new LanguageDefine(5, "zh-Hant", "zh"),
		new LanguageDefine(6, "de", "en"),
		new LanguageDefine(7, "es", "en"),
		new LanguageDefine(8, "pt", "en"),
		new LanguageDefine(9, "id", "en"),
		new LanguageDefine(10, "fr", "en"),
		new LanguageDefine(11, "vi", "en"),
		new LanguageDefine(12, "th", "en")
	};

	public readonly Dictionary<string, Culture> languageCultureMap = new Dictionary<string, Culture>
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

	private readonly Dictionary<int, LanguageDefine> languageTypeMap = new Dictionary<int, LanguageDefine>();

	private readonly Dictionary<string, LanguageDefine> languageCodeMap = new Dictionary<string, LanguageDefine>();

	private string PackageLanguageInternal;

	private string PackageAudioInternal;

	public static Action<string> NotifyLauncherLanguageHook;

	private static LanguageSystem? _instance;

	public bool GmShowLanguageKey { get; set; }

	public string GmReplaceTextContent { get; set; } = "";

	public string PackageLanguage
	{
		get
		{
			if (string.IsNullOrEmpty(PackageLanguageInternal))
			{
				return "zh-Hans";
			}
			return PackageLanguageInternal;
		}
		set
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			string packageLanguageInternal = PackageLanguageInternal;
			PackageLanguageInternal = value;
			UKuroVariableFunctionLibrary.RemoveStringValue("PackageLanguage");
			UKuroVariableFunctionLibrary.SetStringValue("PackageLanguage", value);
			ULGUIFontData.SetAllFontCurrentCulture(languageCultureMap.GetValueOrDefault(value, (Culture)11));
			UKismetInternationalizationLibrary.SetCurrentCulture(value, true);
			if (value != packageLanguageInternal)
			{
				UUIText.OnTsLanguageChange();
				LanguageDefine valueOrDefault = languageCodeMap.GetValueOrDefault(value);
				UUILangTexture.NotifyLanguageChange((EUILanguageType)((valueOrDefault == null) ? 1 : ((byte)valueOrDefault.LanguageType)));
			}
			NotifyLauncherLanguageHook?.Invoke(value);
		}
	}

	public ELanguageType? PackageLanguageType
	{
		get
		{
			if (!languageCodeMap.TryGetValue(PackageLanguage, out LanguageDefine value))
			{
				return null;
			}
			return (ELanguageType)value.LanguageType;
		}
	}

	public string PackageAudio
	{
		get
		{
			if (string.IsNullOrEmpty(PackageLanguageInternal))
			{
				return "zh";
			}
			return PackageAudioInternal;
		}
	}

	public static LanguageSystem Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LanguageSystem();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	protected override bool OnInit()
	{
		foreach (LanguageDefine language in languageList)
		{
			languageTypeMap[language.LanguageType] = language;
			languageCodeMap[language.LanguageCode] = language;
		}
		return true;
	}

	public void SetPackageAudio(string audioCode, UObject worldContext)
	{
		Log.Instance.Info((ELogModule)250, (ELogAuthor)65, "开始设置音频语种，对应【SetCurrentAudioCultureAsync】", ("Code", (object)audioCode));
		PackageAudioInternal = audioCode;
		Action<bool> callback = null;
		callback = (bool success) =>
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Success", success);
			buffer[1] = ("Code", audioCode);
			instance.Info((ELogModule)13, (ELogAuthor)31, "SetCurrentAudioCultureAsync", buffer);
			if (callback != null)
			{
				DelegateUtils.ReleaseManualReleaseDelegate((Delegate)callback);
			}
			if (success)
			{
				AudioSystem.Instance.SetState("language", audioCode);
			}
		};
		string text = audioCode;
		FOnSetCurrentAudioCultureCallback val = DelegateUtils.ToManualReleaseDelegate<FOnSetCurrentAudioCultureCallback>((Delegate)callback);
		UAkGameplayStatics.SetCurrentAudioCultureAsync(text, ref val);
	}

	private string GetDefaultCulture(string currentCulture)
	{
		if (currentCulture.Contains("zh"))
		{
			return "zh-Hans";
		}
		return "en";
	}

	public void FirstTimeSetLanguage(UObject worldContext)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		string defaultLanguage = UKismetSystemLibrary.GetDefaultLanguage();
		TArray<string> val = new TArray<string>();
		string[] aVAILABLE_LANGUAGES = CommonDefine.AVAILABLE_LANGUAGES;
		foreach (string text in aVAILABLE_LANGUAGES)
		{
			val.Add(text);
		}
		string defaultCulture = GetDefaultCulture(defaultLanguage);
		string suitableCulture = UKismetInternationalizationLibrary.GetSuitableCulture(ref val, defaultLanguage, defaultCulture);
		Nullable config = ConfigLanguageDefineByLanguageCode.GetConfig(suitableCulture, true);
		int num;
		string text2;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			LanguageDefine valueOrDefault = config.GetValueOrDefault();
			num = (valueOrDefault.IsShow ? 1 : 0);
			if (num != 0)
			{
				text2 = suitableCulture;
				goto IL_0079;
			}
		}
		text2 = GetDefaultCulture(suitableCulture);
		goto IL_0079;
		IL_0079:
		suitableCulture = text2;
		if (num == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("targetLanguage", suitableCulture);
			buffer[1] = ("currentCulture", defaultLanguage);
			instance.Info((ELogModule)13, (ELogAuthor)10, "当前语种表格配置不允许生效", buffer);
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("设备默认语言", defaultLanguage);
		buffer2[1] = ("查找不到时匹配默认语言", defaultCulture);
		buffer2[2] = ("最合适语言", suitableCulture);
		instance2.Info((ELogModule)13, (ELogAuthor)31, "第一次设置语言", buffer2);
		LanguageDefine languageDefine = (languageCodeMap.ContainsKey(suitableCulture) ? languageCodeMap[suitableCulture] : null);
		if (languageDefine == null)
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)31, "设置系统找不到配置", ("语种识别码", (object)suitableCulture));
			PackageLanguage = "en";
			return;
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("Text", languageDefine.LanguageCode);
		buffer3[1] = ("Audio", languageDefine.AudioCode);
		instance3.Info((ELogModule)13, (ELogAuthor)31, "FirstTimeSetLanguage", buffer3);
		PackageLanguage = languageDefine.LanguageCode;
	}

	public List<LanguageDefine> GetAllLanguageDefines()
	{
		return languageList;
	}

	public LanguageDefine GetLanguageDefineByType(int type)
	{
		return languageTypeMap[type];
	}

	public LanguageDefine GetLanguageDefineByCode(string code)
	{
		return languageCodeMap[code];
	}

	public string GetCultureOrDefault(string? culture)
	{
		if (!string.IsNullOrEmpty(culture))
		{
			return culture;
		}
		return PackageLanguage;
	}

	public ESpeechType GetSpeechTypeByLanguageType(ELanguageType languageType)
	{
		return languageSpeechMapping[languageType];
	}

	public int GetLanguageTypeByAudioCode(string audioCode)
	{
		foreach (LanguageDefine language in languageList)
		{
			if (language.AudioCode == audioCode)
			{
				return language.LanguageType;
			}
		}
		return 0;
	}

	public static void CreateStaticDefaultValue()
	{
		OnCreateStaticDefaultValue();
	}

	public static void ResetStaticDefaultValue()
	{
		LanguageSystem? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
		OnResetStaticDefaultValue();
	}

	private static void OnCreateStaticDefaultValue()
	{
	}

	private static void OnResetStaticDefaultValue()
	{
		NotifyLauncherLanguageHook = null;
	}

	static LanguageSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
