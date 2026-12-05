using System;
using Aki.Config;

[Config(0)]
public class ActivityPhantomCollectConfig : ConfigBase
{
	private static ActivityPhantomCollectConfig? _Instance;

	public static ActivityPhantomCollectConfig Instance => _Instance;

	public Nullable GetPhantomCollectConfig(int activityId)
	{
		return ConfigPhantomCollectActivityById.GetConfig(activityId, true);
	}

	public Nullable GetPhantomCollectTaskDesc(int taskType)
	{
		return ConfigPhantomCollectTaskDescById.GetConfig(taskType, true);
	}

	public static ActivityPhantomCollectConfig GetOrCreateInstance()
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
		_Instance = new ActivityPhantomCollectConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityPhantomCollectConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
