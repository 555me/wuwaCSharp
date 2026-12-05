using System;
using Aki.Config;

[Config(0)]
public class LevelUpConfig : ConfigBase
{
	private static LevelUpConfig? _Instance;

	public static LevelUpConfig Instance => _Instance;

	public int? GetExpBarAnimationLength()
	{
		return ConfigCommonParamById.GetIntConfig("LevelUpAnimationLength");
	}

	public int? GetLevelUpViewCloseDelay()
	{
		return ConfigCommonParamById.GetIntConfig("LevelUpViewCloseDelay");
	}

	public int? GetMaxExpCloseDelay()
	{
		return ConfigCommonParamById.GetIntConfig("MaxExpCloseDelay");
	}

	public int? GetHiddenLevelUpLevel()
	{
		return ConfigCommonParamById.GetIntConfig("HiddenLevelUpView");
	}

	public static LevelUpConfig GetOrCreateInstance()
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
		_Instance = new LevelUpConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LevelUpConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
