using System;
using Aki.Config;

namespace CSharpScript.Game.Module.ActivityCondition;

[Config(0)]
public class ActivityConditionConfig : ConfigBase
{
	private static ActivityConditionConfig? _Instance;

	public static ActivityConditionConfig Instance => _Instance;

	public Nullable GetConditionConfig(int conditionId)
	{
		Nullable config = ConfigActivityConditionById.GetConfig(conditionId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)124, (ELogAuthor)79, "[ActivityCondition] 获取条件配置失败", new ReadOnlySpan<(string, object)>(("conditionId", (object)conditionId)));
			return null;
		}
		return config;
	}

	public Nullable GetConditionGroupConfig(int groupId)
	{
		Nullable config = ConfigActivityConditionGroupById.GetConfig(groupId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)124, (ELogAuthor)79, "[ActivityCondition] 获取条件组配置失败", new ReadOnlySpan<(string, object)>(("groupId", (object)groupId)));
			return null;
		}
		return config;
	}

	public static ActivityConditionConfig GetOrCreateInstance()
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
		_Instance = new ActivityConditionConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityConditionConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
