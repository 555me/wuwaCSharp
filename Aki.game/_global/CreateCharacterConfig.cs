using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class CreateCharacterConfig : ConfigBase
{
	private static CreateCharacterConfig? _Instance;

	public static CreateCharacterConfig Instance => _Instance;

	public IReadOnlyList<int> GetInitialRoles()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("initial_role");
		if (intArrayConfig.Count != 2)
		{
			Log.Instance.Error((ELogModule)93, (ELogAuthor)8, "初始化角色数量错误, 应该为2", new ReadOnlySpan<(string, object)>(("count", (object)intArrayConfig.Count)));
		}
		return intArrayConfig;
	}

	public string GetInitName()
	{
		return ConfigCommonParamById.GetStringConfig("default_name_prefix");
	}

	public static CreateCharacterConfig GetOrCreateInstance()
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
		_Instance = new CreateCharacterConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CreateCharacterConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
