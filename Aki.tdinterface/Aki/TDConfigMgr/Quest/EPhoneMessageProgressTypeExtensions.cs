using System;

namespace Aki.TDConfigMgr.Quest;

public static class EPhoneMessageProgressTypeExtensions
{
	public static string ToEnumString(this EPhoneMessageProgressType value)
	{
		if (value == EPhoneMessageProgressType.CompleteMessage)
		{
			return "CompleteMessage";
		}
		return value.ToString();
	}

	public static EPhoneMessageProgressType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPhoneMessageProgressType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPhoneMessageProgressType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPhoneMessageProgressType.CompleteMessage;
			return false;
		}
		if (name == "CompleteMessage")
		{
			value = EPhoneMessageProgressType.CompleteMessage;
			return true;
		}
		value = EPhoneMessageProgressType.CompleteMessage;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "CompleteMessage" };
	}

	public static EPhoneMessageProgressType[] GetValues()
	{
		return new EPhoneMessageProgressType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "CompleteMessage" };
	}
}
