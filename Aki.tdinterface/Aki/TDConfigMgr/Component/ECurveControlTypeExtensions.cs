using System;

namespace Aki.TDConfigMgr.Component;

public static class ECurveControlTypeExtensions
{
	public static string ToEnumString(this ECurveControlType value)
	{
		if (value == ECurveControlType.ChargeSlash)
		{
			return "ChargeSlash";
		}
		return value.ToString();
	}

	public static ECurveControlType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECurveControlType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECurveControlType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECurveControlType.ChargeSlash;
			return false;
		}
		if (name == "ChargeSlash")
		{
			value = ECurveControlType.ChargeSlash;
			return true;
		}
		value = ECurveControlType.ChargeSlash;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "ChargeSlash" };
	}

	public static ECurveControlType[] GetValues()
	{
		return new ECurveControlType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "ChargeSlash" };
	}
}
