using System;

namespace Aki.TDConfigMgr.Component;

public static class EPasserbyNpcGenerateTypeExtensions
{
	public static string ToEnumString(this EPasserbyNpcGenerateType value)
	{
		if (value == EPasserbyNpcGenerateType.RandomStand)
		{
			return "RandomStand";
		}
		return value.ToString();
	}

	public static EPasserbyNpcGenerateType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPasserbyNpcGenerateType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPasserbyNpcGenerateType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPasserbyNpcGenerateType.RandomStand;
			return false;
		}
		if (name == "RandomStand")
		{
			value = EPasserbyNpcGenerateType.RandomStand;
			return true;
		}
		value = EPasserbyNpcGenerateType.RandomStand;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "RandomStand" };
	}

	public static EPasserbyNpcGenerateType[] GetValues()
	{
		return new EPasserbyNpcGenerateType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "RandomStand" };
	}
}
