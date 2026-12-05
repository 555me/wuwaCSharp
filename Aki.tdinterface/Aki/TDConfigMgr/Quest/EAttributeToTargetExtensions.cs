using System;

namespace Aki.TDConfigMgr.Quest;

public static class EAttributeToTargetExtensions
{
	public static string ToEnumString(this EAttributeToTarget value)
	{
		if (value == EAttributeToTarget.Health)
		{
			return "Health";
		}
		return value.ToString();
	}

	public static EAttributeToTarget FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAttributeToTarget 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAttributeToTarget value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAttributeToTarget.Health;
			return false;
		}
		if (name == "Health")
		{
			value = EAttributeToTarget.Health;
			return true;
		}
		value = EAttributeToTarget.Health;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Health" };
	}

	public static EAttributeToTarget[] GetValues()
	{
		return new EAttributeToTarget[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Health" };
	}
}
