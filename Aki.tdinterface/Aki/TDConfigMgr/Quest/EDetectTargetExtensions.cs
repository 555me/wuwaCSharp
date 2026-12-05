using System;

namespace Aki.TDConfigMgr.Quest;

public static class EDetectTargetExtensions
{
	public static string ToEnumString(this EDetectTarget value)
	{
		if (value == EDetectTarget.ControlledRole)
		{
			return "ControlledRole";
		}
		return value.ToString();
	}

	public static EDetectTarget FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDetectTarget 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDetectTarget value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDetectTarget.ControlledRole;
			return false;
		}
		if (name == "ControlledRole")
		{
			value = EDetectTarget.ControlledRole;
			return true;
		}
		value = EDetectTarget.ControlledRole;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "ControlledRole" };
	}

	public static EDetectTarget[] GetValues()
	{
		return new EDetectTarget[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "ControlledRole" };
	}
}
