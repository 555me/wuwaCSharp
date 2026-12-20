using System;
using Aki.Config;

[Config(0)]
public class ConditionConfig : ConfigBase
{
	private static ConditionConfig? _Instance;

	public static ConditionConfig Instance => _Instance;

	public Nullable GetConditionGroupConfig(int conditionGroupId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigConditionGroupById.GetConfig(conditionGroupId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "获取条件组配置错误", new ReadOnlySpan<(string, object)>(("conditionGroupId", (object)conditionGroupId)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetConditionConfig(int conditionId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigConditionById.GetConfig(conditionId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)105, (ELogAuthor)16, "获取条件配置错误", new ReadOnlySpan<(string, object)>(("conditionId", (object)conditionId)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetConditionConfigByType(int conditionGroupId, string type)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Nullable conditionGroupConfig = GetConditionGroupConfig(conditionGroupId);
		if (conditionGroupConfig.HasValue)
		{
			ConditionGroup value = conditionGroupConfig.Value;
			int[] array = value.GroupId();
			foreach (int conditionId in array)
			{
				Nullable conditionConfig = GetConditionConfig(conditionId);
				object obj;
				if (!conditionConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					Condition valueOrDefault = conditionConfig.GetValueOrDefault();
					obj = valueOrDefault.Type;
				}
				if (type == (string?)obj)
				{
					return conditionConfig;
				}
			}
		}
		return null;
	}

	public int[] GetGroupConditionIds(int conditionGroupId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable conditionGroupConfig = GetConditionGroupConfig(conditionGroupId);
		if (!conditionGroupConfig.HasValue)
		{
			return new int[0];
		}
		ConditionGroup value = conditionGroupConfig.Value;
		return value.GroupId();
	}

	public static ConditionConfig GetOrCreateInstance()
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
		_Instance = new ConditionConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ConditionConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
