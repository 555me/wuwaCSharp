using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class VisionRecommendConfig : ConfigBase
{
	private static VisionRecommendConfig? _Instance;

	public static VisionRecommendConfig Instance => _Instance;

	public IReadOnlyList<PhantomOneKeyEquip>? GetAllVisionEquipPlanConfig()
	{
		return ConfigPhantomOneKeyEquipAll.GetConfigList(true);
	}

	public static VisionRecommendConfig GetOrCreateInstance()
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
		_Instance = new VisionRecommendConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static VisionRecommendConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
