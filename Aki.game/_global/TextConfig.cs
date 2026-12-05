using System;
using Aki.Config;

public class TextConfig : ConfigBase
{
	private static TextConfig? _Instance;

	public static TextConfig Instance => _Instance;

	public string? GetTextById(string id)
	{
		string textContentIdById = GetTextContentIdById(id);
		if (string.IsNullOrEmpty(textContentIdById))
		{
			return null;
		}
		return GetMultiTextByKey(textContentIdById);
	}

	public string? GetTextContentIdById(string id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTextById.GetConfig(id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			Text valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.TextContent;
		}
		if (obj == null)
		{
			Log.Instance.Error((ELogModule)30, (ELogAuthor)16, "Text表查找不到Id = ", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return (string?)obj;
	}

	public string? GetGenderTextById(string id, bool isMale)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigGenderTextByMaleText.GetConfig(id, true);
		if (config.HasValue)
		{
			Log.Instance.Warn((ELogModule)30, (ELogAuthor)36, "GenderText表查找不到Id = ", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		GenderText value;
		if (!isMale)
		{
			value = config.Value;
			return value.FemaleText;
		}
		value = config.Value;
		return value.MaleText;
	}

	public string? GetMultiTextByKey(string key, string? def)
	{
		return ConfigMultiTextLang.GetLocalTextNew(key, (string)null) ?? def;
	}

	public string? GetMultiTextByKey(string key)
	{
		return GetMultiTextByKey(key, string.Empty);
	}

	public string GetMultiText(string key, params string[] args)
	{
		string multiTextByKey = GetMultiTextByKey(key);
		if (string.IsNullOrEmpty(multiTextByKey))
		{
			return string.Empty;
		}
		return StringUtils.Format(multiTextByKey, args);
	}

	public static TextConfig GetOrCreateInstance()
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
		_Instance = new TextConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TextConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
