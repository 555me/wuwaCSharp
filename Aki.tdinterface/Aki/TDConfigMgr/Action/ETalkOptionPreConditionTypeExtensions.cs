using System;

namespace Aki.TDConfigMgr.Action;

public static class ETalkOptionPreConditionTypeExtensions
{
	public static string ToEnumString(this ETalkOptionPreConditionType value)
	{
		return value switch
		{
			ETalkOptionPreConditionType.PreOption => "PreOption", 
			ETalkOptionPreConditionType.Condition => "Condition", 
			ETalkOptionPreConditionType.FirstSelect => "FirstAppear", 
			ETalkOptionPreConditionType.SystemCondition => "SystemCondition", 
			_ => value.ToString(), 
		};
	}

	public static ETalkOptionPreConditionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETalkOptionPreConditionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETalkOptionPreConditionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETalkOptionPreConditionType.PreOption;
			return false;
		}
		switch (name)
		{
		case "PreOption":
			value = ETalkOptionPreConditionType.PreOption;
			return true;
		case "Condition":
			value = ETalkOptionPreConditionType.Condition;
			return true;
		case "FirstAppear":
			value = ETalkOptionPreConditionType.FirstSelect;
			return true;
		case "SystemCondition":
			value = ETalkOptionPreConditionType.SystemCondition;
			return true;
		default:
			value = ETalkOptionPreConditionType.PreOption;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "PreOption", "Condition", "FirstAppear", "SystemCondition" };
	}

	public static ETalkOptionPreConditionType[] GetValues()
	{
		return new ETalkOptionPreConditionType[4]
		{
			ETalkOptionPreConditionType.PreOption,
			ETalkOptionPreConditionType.Condition,
			ETalkOptionPreConditionType.FirstSelect,
			ETalkOptionPreConditionType.SystemCondition
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "PreOption", "Condition", "FirstSelect", "SystemCondition" };
	}
}
