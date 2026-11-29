using System;

namespace Aki.TDConfigMgr.Quest;

public static class ERecallConditionTypeExtensions
{
	public static string ToEnumString(this ERecallConditionType value)
	{
		return value switch
		{
			ERecallConditionType.ByEntityType => "ByEntityType", 
			ERecallConditionType.ByTemplate => "ByTemplate", 
			ERecallConditionType.ByGroup => "ByGroup", 
			_ => value.ToString(), 
		};
	}

	public static ERecallConditionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERecallConditionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERecallConditionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERecallConditionType.ByEntityType;
			return false;
		}
		switch (name)
		{
		case "ByEntityType":
			value = ERecallConditionType.ByEntityType;
			return true;
		case "ByTemplate":
			value = ERecallConditionType.ByTemplate;
			return true;
		case "ByGroup":
			value = ERecallConditionType.ByGroup;
			return true;
		default:
			value = ERecallConditionType.ByEntityType;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "ByEntityType", "ByTemplate", "ByGroup" };
	}

	public static ERecallConditionType[] GetValues()
	{
		return new ERecallConditionType[3]
		{
			ERecallConditionType.ByEntityType,
			ERecallConditionType.ByTemplate,
			ERecallConditionType.ByGroup
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "ByEntityType", "ByTemplate", "ByGroup" };
	}
}
