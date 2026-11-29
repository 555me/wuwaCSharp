using System;

namespace Aki.TDConfigMgr.Component;

public static class EAffectionDegreeSourceTypeExtensions
{
	public static string ToEnumString(this EAffectionDegreeSourceType value)
	{
		if (value == EAffectionDegreeSourceType.CyberpunkCollaboration)
		{
			return "CyberpunkCollaboration";
		}
		return value.ToString();
	}

	public static EAffectionDegreeSourceType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAffectionDegreeSourceType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAffectionDegreeSourceType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAffectionDegreeSourceType.CyberpunkCollaboration;
			return false;
		}
		if (name == "CyberpunkCollaboration")
		{
			value = EAffectionDegreeSourceType.CyberpunkCollaboration;
			return true;
		}
		value = EAffectionDegreeSourceType.CyberpunkCollaboration;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "CyberpunkCollaboration" };
	}

	public static EAffectionDegreeSourceType[] GetValues()
	{
		return new EAffectionDegreeSourceType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "CyberpunkCollaboration" };
	}
}
