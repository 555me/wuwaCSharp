using System;

namespace Aki.TDConfigMgr.Quest;

public static class EFlipperConditionStepExtensions
{
	public static string ToEnumString(this EFlipperConditionStep value)
	{
		if (value == EFlipperConditionStep.Fight)
		{
			return "Fight";
		}
		return value.ToString();
	}

	public static EFlipperConditionStep FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFlipperConditionStep 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFlipperConditionStep value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFlipperConditionStep.Fight;
			return false;
		}
		if (name == "Fight")
		{
			value = EFlipperConditionStep.Fight;
			return true;
		}
		value = EFlipperConditionStep.Fight;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Fight" };
	}

	public static EFlipperConditionStep[] GetValues()
	{
		return new EFlipperConditionStep[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Fight" };
	}
}
