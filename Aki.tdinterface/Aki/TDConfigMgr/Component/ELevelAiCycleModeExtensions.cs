using System;

namespace Aki.TDConfigMgr.Component;

public static class ELevelAiCycleModeExtensions
{
	public static string ToEnumString(this ELevelAiCycleMode value)
	{
		if (value == ELevelAiCycleMode.Loop)
		{
			return "Loop";
		}
		return value.ToString();
	}

	public static ELevelAiCycleMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELevelAiCycleMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELevelAiCycleMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELevelAiCycleMode.Loop;
			return false;
		}
		if (name == "Loop")
		{
			value = ELevelAiCycleMode.Loop;
			return true;
		}
		value = ELevelAiCycleMode.Loop;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Loop" };
	}

	public static ELevelAiCycleMode[] GetValues()
	{
		return new ELevelAiCycleMode[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Loop" };
	}
}
