using System;

namespace Aki.TDConfigMgr.Quest;

public static class EQuestOnlineTypeExtensions
{
	public static string ToEnumString(this EQuestOnlineType value)
	{
		return value switch
		{
			EQuestOnlineType.SingleHangUpOnline => "SingleHangUpOnline", 
			EQuestOnlineType.SingleNotHangUpOnline => "SingleNotHangUpOnline", 
			_ => value.ToString(), 
		};
	}

	public static EQuestOnlineType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EQuestOnlineType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EQuestOnlineType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EQuestOnlineType.SingleHangUpOnline;
			return false;
		}
		if (!(name == "SingleHangUpOnline"))
		{
			if (name == "SingleNotHangUpOnline")
			{
				value = EQuestOnlineType.SingleNotHangUpOnline;
				return true;
			}
			value = EQuestOnlineType.SingleHangUpOnline;
			return false;
		}
		value = EQuestOnlineType.SingleHangUpOnline;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "SingleHangUpOnline", "SingleNotHangUpOnline" };
	}

	public static EQuestOnlineType[] GetValues()
	{
		return new EQuestOnlineType[2]
		{
			EQuestOnlineType.SingleHangUpOnline,
			EQuestOnlineType.SingleNotHangUpOnline
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "SingleHangUpOnline", "SingleNotHangUpOnline" };
	}
}
