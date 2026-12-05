using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityRecommendConfig : ConfigBase
{
	private static ActivityRecommendConfig? _Instance;

	public static ActivityRecommendConfig Instance => _Instance;

	public Nullable GetRecommend(int id)
	{
		return ConfigActivityRecommendById.GetConfig(id, true);
	}

	public List<ActivityRecommend> GetRecommendByType(EActivityRecommendType type)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ActivityRecommend> obj = ConfigActivityRecommendAll.GetConfigList(true) ?? new List<ActivityRecommend>();
		List<ActivityRecommend> list = new List<ActivityRecommend>();
		foreach (ActivityRecommend item in obj)
		{
			ActivityRecommend current = item;
			if (current.Type == (int)type)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public IReadOnlyList<ActivityRecommend> GetRecommendListByGroup(int groupId)
	{
		return ConfigActivityRecommendByActivityGroup.GetConfigList(groupId, true) ?? new List<ActivityRecommend>();
	}

	public int GetCurrentGroupId()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigActivityRecommendCurrentById.GetConfig(1, true);
		if (!config.HasValue)
		{
			return 0;
		}
		ActivityRecommendCurrent valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.ActivityGroup;
	}

	public Nullable GetCurrentRecord(int id)
	{
		return ConfigActivityRecommendCurrentById.GetConfig(id, true);
	}

	public static ActivityRecommendConfig GetOrCreateInstance()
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
		_Instance = new ActivityRecommendConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRecommendConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
