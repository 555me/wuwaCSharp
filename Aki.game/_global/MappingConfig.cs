using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class MappingConfig : ConfigBase
{
	private static MappingConfig? _Instance;

	public static MappingConfig Instance => _Instance;

	public string GetWeaponConfComment(string name)
	{
		return ConfigMultiTextLang.GetLocalTextNew(name, (string)null) ?? "";
	}

	public IReadOnlyList<Mapping> GetWeaponConfList()
	{
		return ConfigMappingBySheetNameAndFieldName.GetConfigList("WeaponConf", "WeaponType", true);
	}

	public static MappingConfig GetOrCreateInstance()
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
		_Instance = new MappingConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MappingConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
