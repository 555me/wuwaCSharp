using System;
using Aki.Config;

[Config(0)]
public class SortConfig : ConfigBase
{
	private static SortConfig? _Instance;

	public static SortConfig Instance => _Instance;

	public Nullable GetSortConfig(int configId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSortById.GetConfig(configId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public string GetSortRuleName(int ruleId, ESortDataType dataType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSortRuleByIdAndDataId.GetConfig(ruleId, (int)dataType, true);
		if (config.HasValue)
		{
			SortRule value = config.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null) ?? "";
		}
		return "";
	}

	public string GetSortRuleIcon(int ruleId, ESortDataType dataType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSortRuleByIdAndDataId.GetConfig(ruleId, (int)dataType, true);
		if (config.HasValue)
		{
			SortRule value = config.Value;
			return value.Icon;
		}
		return "";
	}

	public int GetSortRuleAddType(int ruleId, ESortDataType dataType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSortRuleByIdAndDataId.GetConfig(ruleId, (int)dataType, true);
		if (config.HasValue)
		{
			SortRule value = config.Value;
			return value.AddType;
		}
		return 0;
	}

	public int GetSortRuleAttributeId(int ruleId, ESortDataType dataType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSortRuleByIdAndDataId.GetConfig(ruleId, (int)dataType, true);
		if (config.HasValue)
		{
			SortRule value = config.Value;
			return value.AttributeId;
		}
		return 0;
	}

	public int GetSortId(EFilterSortGroupId groupId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigFilterSortGroupById.GetConfig((int)groupId, true);
		if (config.HasValue)
		{
			FilterSortGroup value = config.Value;
			return value.SortId;
		}
		return 0;
	}

	public bool IsConfigSortSave(EFilterSortConfigId configId, int groupId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigFilterSortConfigById.GetConfig((int)configId, true);
		if (!config.HasValue)
		{
			return false;
		}
		FilterSortConfig value = config.Value;
		return Array.IndexOf(value.SaveGroupId(), groupId) >= 0;
	}

	public string GetConfigSortFormatId(EFilterSortConfigId configId, int groupId, string extraParam = "")
	{
		int num = (int)configId;
		string text = num + "_" + groupId;
		if (!StringUtils.IsBlank(extraParam))
		{
			text = text + "_" + extraParam;
		}
		return text;
	}

	public FilterSortConfig GetSortFilterConfig(EFilterSortConfigId configId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigFilterSortConfigById.GetConfig((int)configId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return default;
	}

	public static SortConfig GetOrCreateInstance()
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
		_Instance = new SortConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SortConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
