using System;

namespace Aki.TDConfigMgr.Action;

public static class EGuestUiAnimationTypeExtensions
{
	public static string ToEnumString(this EGuestUiAnimationType value)
	{
		if (value == EGuestUiAnimationType.GuestCartethyia)
		{
			return "GuestCartethyia";
		}
		return value.ToString();
	}

	public static EGuestUiAnimationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGuestUiAnimationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGuestUiAnimationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGuestUiAnimationType.GuestCartethyia;
			return false;
		}
		if (name == "GuestCartethyia")
		{
			value = EGuestUiAnimationType.GuestCartethyia;
			return true;
		}
		value = EGuestUiAnimationType.GuestCartethyia;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "GuestCartethyia" };
	}

	public static EGuestUiAnimationType[] GetValues()
	{
		return new EGuestUiAnimationType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "GuestCartethyia" };
	}
}
