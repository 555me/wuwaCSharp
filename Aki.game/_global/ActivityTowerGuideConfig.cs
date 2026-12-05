using System;
using Aki.Config;

[Config(0)]
public class ActivityTowerGuideConfig : ConfigBase
{
	private static ActivityTowerGuideConfig? _Instance;

	public static ActivityTowerGuideConfig Instance => _Instance;

	public Nullable GetTowerGuideById(int id)
	{
		return ConfigTowerGuideById.GetConfig(id, true);
	}

	public static ActivityTowerGuideConfig GetOrCreateInstance()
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
		_Instance = new ActivityTowerGuideConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityTowerGuideConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
