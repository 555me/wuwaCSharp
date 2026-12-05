using System;

namespace Aki.TDConfigMgr.Action;

public static class EResetPresentationTypeExtensions
{
	public static string ToEnumString(this EResetPresentationType value)
	{
		if (value == EResetPresentationType.Failure)
		{
			return "Failure";
		}
		return value.ToString();
	}

	public static EResetPresentationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EResetPresentationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EResetPresentationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EResetPresentationType.Failure;
			return false;
		}
		if (name == "Failure")
		{
			value = EResetPresentationType.Failure;
			return true;
		}
		value = EResetPresentationType.Failure;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Failure" };
	}

	public static EResetPresentationType[] GetValues()
	{
		return new EResetPresentationType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Failure" };
	}
}
