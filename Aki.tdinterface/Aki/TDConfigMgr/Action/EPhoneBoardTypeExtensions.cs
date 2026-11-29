using System;

namespace Aki.TDConfigMgr.Action;

public static class EPhoneBoardTypeExtensions
{
	public static string ToEnumString(this EPhoneBoardType value)
	{
		if (value == EPhoneBoardType.MessageBoard)
		{
			return "MessageBoard";
		}
		return value.ToString();
	}

	public static EPhoneBoardType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPhoneBoardType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPhoneBoardType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPhoneBoardType.MessageBoard;
			return false;
		}
		if (name == "MessageBoard")
		{
			value = EPhoneBoardType.MessageBoard;
			return true;
		}
		value = EPhoneBoardType.MessageBoard;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "MessageBoard" };
	}

	public static EPhoneBoardType[] GetValues()
	{
		return new EPhoneBoardType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "MessageBoard" };
	}
}
