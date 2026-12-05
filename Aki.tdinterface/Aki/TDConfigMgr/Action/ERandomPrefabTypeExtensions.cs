using System;

namespace Aki.TDConfigMgr.Action;

public static class ERandomPrefabTypeExtensions
{
	public static string ToEnumString(this ERandomPrefabType value)
	{
		if (value == ERandomPrefabType.Rogue)
		{
			return "Rogue";
		}
		return value.ToString();
	}

	public static ERandomPrefabType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERandomPrefabType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERandomPrefabType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERandomPrefabType.Rogue;
			return false;
		}
		if (name == "Rogue")
		{
			value = ERandomPrefabType.Rogue;
			return true;
		}
		value = ERandomPrefabType.Rogue;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Rogue" };
	}

	public static ERandomPrefabType[] GetValues()
	{
		return new ERandomPrefabType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Rogue" };
	}
}
