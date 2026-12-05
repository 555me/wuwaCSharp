using System;

namespace Aki.TDConfigMgr.Component;

public static class EPullingFoundationExtensions
{
	public static string ToEnumString(this EPullingFoundation value)
	{
		if (value == EPullingFoundation.CategoryMatching)
		{
			return "CategoryMatching";
		}
		return value.ToString();
	}

	public static EPullingFoundation FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPullingFoundation 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPullingFoundation value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPullingFoundation.CategoryMatching;
			return false;
		}
		if (name == "CategoryMatching")
		{
			value = EPullingFoundation.CategoryMatching;
			return true;
		}
		value = EPullingFoundation.CategoryMatching;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "CategoryMatching" };
	}

	public static EPullingFoundation[] GetValues()
	{
		return new EPullingFoundation[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "CategoryMatching" };
	}
}
