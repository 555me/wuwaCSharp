using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityMapExploreConfig : ConfigBase
{
	private static ActivityMapExploreConfig? _Instance;

	public static ActivityMapExploreConfig Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public IReadOnlyList<ExploreActivityTask> GetExploreTaskList(int activityId)
	{
		IReadOnlyList<ExploreActivityTask> configList = ConfigExploreActivityTaskByActivityId.GetConfigList(activityId, true);
		return configList ?? new List<ExploreActivityTask>();
	}

	public Nullable GetActivityInfo(int activityId)
	{
		return ConfigExploreActivityById.GetConfig(activityId, true);
	}

	public static ActivityMapExploreConfig GetOrCreateInstance()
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
		_Instance = new ActivityMapExploreConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMapExploreConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
