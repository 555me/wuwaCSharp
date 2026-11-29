using System;

namespace Aki.TDConfigMgr.Component;

public static class EGroupAiEcologyGameplayTypeExtensions
{
	public static string ToEnumString(this EGroupAiEcologyGameplayType value)
	{
		if (value == EGroupAiEcologyGameplayType.FloatParade)
		{
			return "FloatParade";
		}
		return value.ToString();
	}

	public static EGroupAiEcologyGameplayType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGroupAiEcologyGameplayType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGroupAiEcologyGameplayType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGroupAiEcologyGameplayType.FloatParade;
			return false;
		}
		if (name == "FloatParade")
		{
			value = EGroupAiEcologyGameplayType.FloatParade;
			return true;
		}
		value = EGroupAiEcologyGameplayType.FloatParade;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "FloatParade" };
	}

	public static EGroupAiEcologyGameplayType[] GetValues()
	{
		return new EGroupAiEcologyGameplayType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "FloatParade" };
	}
}
