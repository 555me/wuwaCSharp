using System;

namespace Aki.TDConfigMgr.Action;

public static class ETransitionPopupArtTextTypeExtensions
{
	public static string ToEnumString(this ETransitionPopupArtTextType value)
	{
		if (value == ETransitionPopupArtTextType.YuanCheng)
		{
			return "YuanCheng";
		}
		return value.ToString();
	}

	public static ETransitionPopupArtTextType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETransitionPopupArtTextType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETransitionPopupArtTextType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETransitionPopupArtTextType.YuanCheng;
			return false;
		}
		if (name == "YuanCheng")
		{
			value = ETransitionPopupArtTextType.YuanCheng;
			return true;
		}
		value = ETransitionPopupArtTextType.YuanCheng;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "YuanCheng" };
	}

	public static ETransitionPopupArtTextType[] GetValues()
	{
		return new ETransitionPopupArtTextType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "YuanCheng" };
	}
}
