using System;

namespace Aki.TDConfigMgr.Component;

public static class EBossStateViewStyleExtensions
{
	public static string ToEnumString(this EBossStateViewStyle value)
	{
		if (value == EBossStateViewStyle.DoubleView)
		{
			return "DoubleView";
		}
		return value.ToString();
	}

	public static EBossStateViewStyle FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBossStateViewStyle 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBossStateViewStyle value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBossStateViewStyle.DoubleView;
			return false;
		}
		if (name == "DoubleView")
		{
			value = EBossStateViewStyle.DoubleView;
			return true;
		}
		value = EBossStateViewStyle.DoubleView;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "DoubleView" };
	}

	public static EBossStateViewStyle[] GetValues()
	{
		return new EBossStateViewStyle[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "DoubleView" };
	}
}
