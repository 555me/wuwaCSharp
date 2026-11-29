using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class DamageUiConfig : ConfigBase
{
	private static DamageUiConfig? _Instance;

	public static DamageUiConfig Instance => _Instance;

	public IReadOnlyList<DamageText>? GetAllDamageTextConfig()
	{
		return ConfigDamageTextAll.GetConfigList(true);
	}

	public IReadOnlyList<DamageTextArea>? GetAllDamageTextArea()
	{
		return ConfigDamageTextAreaAll.GetConfigList(true);
	}

	public static DamageUiConfig GetOrCreateInstance()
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
		_Instance = new DamageUiConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DamageUiConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
