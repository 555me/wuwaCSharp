using System;

namespace Aki.TDConfigMgr.Action;

public static class ECommonBtPlaceholderTargetTypeExtensions
{
	public static string ToEnumString(this ECommonBtPlaceholderTargetType value)
	{
		return value switch
		{
			ECommonBtPlaceholderTargetType.Action => "Action", 
			ECommonBtPlaceholderTargetType.Condition => "Condition", 
			_ => value.ToString(), 
		};
	}

	public static ECommonBtPlaceholderTargetType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECommonBtPlaceholderTargetType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECommonBtPlaceholderTargetType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECommonBtPlaceholderTargetType.Action;
			return false;
		}
		if (!(name == "Action"))
		{
			if (name == "Condition")
			{
				value = ECommonBtPlaceholderTargetType.Condition;
				return true;
			}
			value = ECommonBtPlaceholderTargetType.Action;
			return false;
		}
		value = ECommonBtPlaceholderTargetType.Action;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Action", "Condition" };
	}

	public static ECommonBtPlaceholderTargetType[] GetValues()
	{
		return new ECommonBtPlaceholderTargetType[2]
		{
			ECommonBtPlaceholderTargetType.Action,
			ECommonBtPlaceholderTargetType.Condition
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Action", "Condition" };
	}
}
