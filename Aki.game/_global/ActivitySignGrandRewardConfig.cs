using System;
using Aki.Config;

[Config(0)]
public class ActivitySignGrandRewardConfig : ConfigBase
{
	private static ActivitySignGrandRewardConfig? _Instance;

	public static ActivitySignGrandRewardConfig Instance => _Instance;

	public Nullable GetById(int actId)
	{
		return ConfigActivitySignGrandRewardById.GetConfig(actId, true);
	}

	public static ActivitySignGrandRewardConfig GetOrCreateInstance()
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
		_Instance = new ActivitySignGrandRewardConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivitySignGrandRewardConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
