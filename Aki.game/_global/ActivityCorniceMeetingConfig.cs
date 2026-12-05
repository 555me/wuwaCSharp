using System;
using Aki.Config;

[Config(0)]
public class ActivityCorniceMeetingConfig : ConfigBase
{
	private static ActivityCorniceMeetingConfig? _Instance;

	public static ActivityCorniceMeetingConfig Instance => _Instance;

	public Nullable GetCorniceMeetingChallengeConfig(int levelPlayId)
	{
		return ConfigCorniceChallengeById.GetConfig(levelPlayId, true);
	}

	public Nullable GetCorniceMeetingQuest(int levelPlayId)
	{
		return ConfigCorniceQuestById.GetConfig(levelPlayId, true);
	}

	public Nullable GetCorniceMeetingChallengeByMarkId(int markId)
	{
		return ConfigCorniceChallengeByMarkId.GetConfig(markId, true);
	}

	public static ActivityCorniceMeetingConfig GetOrCreateInstance()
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
		_Instance = new ActivityCorniceMeetingConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityCorniceMeetingConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
