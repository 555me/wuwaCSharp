using System;
using Aki.Config;

[Config(0)]
public class ConfirmBoxConfig : ConfigBase
{
	private static ConfirmBoxConfig? _Instance;

	public static ConfirmBoxConfig Instance => _Instance;

	public Nullable GetConfirmBoxConfig(int configId)
	{
		Nullable config = ConfigConfirmBoxById.GetConfig(configId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)41, (ELogAuthor)10, "原因:确认框.xlsx表格查找不到对应的配置id 解决:策划查看是否有配置对应的id", new ReadOnlySpan<(string, object)>(("配置id", (object)configId)));
		}
		return config;
	}

	public string GetTitle(string titleId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(titleId, (string)null);
	}

	public string GetContent(string contentId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(contentId, (string)null);
	}

	public string GetSecondaryContent(string secondaryContentId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(secondaryContentId, (string)null);
	}

	public string GetButtonText(string textId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(textId, (string)null);
	}

	public int? GetUiShowType(int configId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable confirmBoxConfig = GetConfirmBoxConfig(configId);
		if (!confirmBoxConfig.HasValue)
		{
			return null;
		}
		ConfirmBox valueOrDefault = confirmBoxConfig.GetValueOrDefault();
		return valueOrDefault.UiShowType;
	}

	public static ConfirmBoxConfig GetOrCreateInstance()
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
		_Instance = new ConfirmBoxConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ConfirmBoxConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
