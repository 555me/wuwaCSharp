using System;

namespace Aki.TDConfigMgr.Component;

public static class EPointGroupGenerateTypeExtensions
{
	public static string ToEnumString(this EPointGroupGenerateType value)
	{
		if (value == EPointGroupGenerateType.Layer)
		{
			return "Layer";
		}
		return value.ToString();
	}

	public static EPointGroupGenerateType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPointGroupGenerateType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPointGroupGenerateType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPointGroupGenerateType.Layer;
			return false;
		}
		if (name == "Layer")
		{
			value = EPointGroupGenerateType.Layer;
			return true;
		}
		value = EPointGroupGenerateType.Layer;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Layer" };
	}

	public static EPointGroupGenerateType[] GetValues()
	{
		return new EPointGroupGenerateType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Layer" };
	}
}
