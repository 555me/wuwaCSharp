using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityConfig : ConfigBase
{
	private static ActivityConfig? _Instance;

	public static ActivityConfig Instance => _Instance;

	public Nullable GetActivityConfig(int id)
	{
		return ConfigActivityById.GetConfig(id, true);
	}

	public Nullable GetActivityFilter(int id)
	{
		return ConfigActivityFilterById.GetConfig(id, true);
	}

	public IReadOnlyList<ActivityFilter>? GetAllActivityFilter()
	{
		return ConfigActivityFilterAll.GetConfigList(true);
	}

	public IReadOnlyList<ActivityPermanentFilter>? GetAllActivityPermanentFilter()
	{
		return ConfigActivityPermanentFilterAll.GetConfigList(true);
	}

	public Nullable GetActivityTitleTags(int id)
	{
		return ConfigActivityTitleTagsById.GetConfig(id, true);
	}

	public Nullable GetActivityTimeShow(int id)
	{
		return ConfigActivityTimeShowById.GetConfig(id, true);
	}

	public IReadOnlyList<ActivitySplitPak>? GetActivitySplitPakAll()
	{
		return ConfigActivitySplitPakAll.GetConfigList(true);
	}

	public Dictionary<int, string> GetActivityTypeStringMap()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		IReadOnlyList<ActivitySplitPak> configList = ConfigActivitySplitPakAll.GetConfigList(true);
		if (configList != null)
		{
			foreach (ActivitySplitPak item in configList)
			{
				ActivitySplitPak current = item;
				if (current.ActivityTypeString != null)
				{
					dictionary[current.ActivityType] = current.ActivityTypeString;
				}
			}
		}
		return dictionary;
	}

	public static ActivityConfig GetOrCreateInstance()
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
		_Instance = new ActivityConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
