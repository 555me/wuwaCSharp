using System;
using Aki.Config;

[Config(0)]
public class LanguageConfig : ConfigBase
{
	private static LanguageConfig? _Instance;

	public static LanguageConfig Instance => _Instance;

	public Nullable GetLanguageDefineByLanguageCode(string code)
	{
		return ConfigLanguageDefineByLanguageCode.GetConfig(code, true);
	}

	public Nullable GetLanguageDefineById(int id)
	{
		return ConfigLanguageDefineByLanguageType.GetConfig(id, true);
	}

	public static LanguageConfig GetOrCreateInstance()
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
		_Instance = new LanguageConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LanguageConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
