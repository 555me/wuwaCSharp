using System;

namespace Aki.TDConfigMgr.Component;

public static class EPasserbyNpcSourceExtensions
{
	public static string ToEnumString(this EPasserbyNpcSource value)
	{
		if (value == EPasserbyNpcSource.Template)
		{
			return "Template";
		}
		return value.ToString();
	}

	public static EPasserbyNpcSource FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPasserbyNpcSource 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPasserbyNpcSource value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPasserbyNpcSource.Template;
			return false;
		}
		if (name == "Template")
		{
			value = EPasserbyNpcSource.Template;
			return true;
		}
		value = EPasserbyNpcSource.Template;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Template" };
	}

	public static EPasserbyNpcSource[] GetValues()
	{
		return new EPasserbyNpcSource[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Template" };
	}
}
