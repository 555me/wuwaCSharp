using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Personal;

[Config(0)]
public class PersonalConfig : ConfigBase
{
	private static PersonalConfig? _Instance;

	public static PersonalConfig Instance => _Instance;

	public Nullable GetPlayerHeadConfig(int id)
	{
		return ConfigPlayerHeadReById.GetConfig(id, true);
	}

	public IReadOnlyList<PlayerHeadRe>? GetAllPlayerHeadConfig()
	{
		return ConfigPlayerHeadReAll.GetConfigList(true);
	}

	public string GetBirthLocalText(int date, EBirthDateType dateType)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigBirthDayTextByDateAndType.GetConfig(date, (int)dateType, true);
		string text = "";
		if (config.HasValue)
		{
			BirthDayText value = config.Value;
			text = ConfigMultiTextLang.GetLocalTextNew(value.TextId, (string)null) ?? "";
		}
		if (text == "")
		{
			text = date.ToString();
		}
		return text;
	}

	public static PersonalConfig GetOrCreateInstance()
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
		_Instance = new PersonalConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PersonalConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
