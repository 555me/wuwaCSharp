using System;
using Aki.Config;
using CSharpScript.Core.Common;

[Config(0)]
public class UiResourceConfig : ConfigBase
{
	public bool IsPcPlatform;

	private static UiResourceConfig? _Instance;

	public static UiResourceConfig Instance => _Instance;

	public string GetResourcePath(string resourceId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigUiResourceById.GetConfig(resourceId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)20, (ELogAuthor)10, "查找资源配置失败", new ReadOnlySpan<(string, object)>(("ResourceId", (object)resourceId)));
			return "";
		}
		return GetResourcePathNormal(config.Value);
	}

	public string GetResourcePathNormal(UiResource resource)
	{
		if (Info.Instance.IsInTouch() || string.IsNullOrEmpty(resource.PcPath))
		{
			return resource.Path;
		}
		return resource.PcPath;
	}

	public Nullable GetResourceConfig(string resourceId)
	{
		return ConfigUiResourceById.GetConfig(resourceId, true);
	}

	public string GetLogoPathByLanguage(string logoName)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigLangOfLogoByName.GetConfig(logoName, true);
		if (!config.HasValue)
		{
			return "";
		}
		LangOfLogo value;
		switch (LanguageSystem.Instance.PackageLanguage)
		{
		case "en":
			value = config.Value;
			return value.EnLogo;
		case "zh-Hans":
			value = config.Value;
			return value.ZhHansLogo;
		case "ja":
			value = config.Value;
			return value.JpLogo;
		case "zh-Hant":
			value = config.Value;
			return value.ZhHantLogo;
		case "ko":
			value = config.Value;
			return value.KrLogo;
		default:
			value = config.Value;
			return value.EnLogo;
		}
	}

	public string GetThirdPartyLogoTexturePath(ELogoSize size)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		if (!Info.Instance.IsHomeConsolePlatform())
		{
			return "";
		}
		text = ((!Info.Instance.IsPs5Platform()) ? ("T_PlatformXbox" + size.ToValue()) : ("T_PlatformPs" + size.ToValue()));
		UiResource value = ConfigUiResourceById.GetConfig(text, true).Value;
		return value.Path;
	}

	public string GetThirdPartyWhiteLogoTexturePath(ELogoSize size)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		if (!Info.Instance.IsHomeConsolePlatform())
		{
			return "";
		}
		text = ((!Info.Instance.IsPs5Platform()) ? ("T_PlatformXboxW" + size.ToValue()) : ("T_PlatformPs" + size.ToValue()));
		UiResource value = ConfigUiResourceById.GetConfig(text, true).Value;
		return value.Path;
	}

	public string GetThirdPartyTextColor(EConsoleColorSet set)
	{
		string result = "ffffffff";
		if (!Info.Instance.IsHomeConsolePlatform())
		{
			return result;
		}
		if (set == EConsoleColorSet.Set1)
		{
			if (Info.Instance.IsPs5Platform())
			{
				return "0092D4FF";
			}
			return "379337FF";
		}
		if (Info.Instance.IsPs5Platform())
		{
			return "0049A8FF";
		}
		return "107C10ff";
	}

	public string GetThirdPartySearchColor(EThirdPartySearchColorSet set)
	{
		string text = "ffffffff";
		if (set == EThirdPartySearchColorSet.Set1)
		{
			if (Info.Instance.IsPs5Platform())
			{
				return "1E7EC5FF";
			}
			return "137E12FF";
		}
		if (Info.Instance.IsPs5Platform())
		{
			return "1E7EC5FF";
		}
		return "137E12FF";
	}

	public static UiResourceConfig GetOrCreateInstance()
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
		_Instance = new UiResourceConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static UiResourceConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
