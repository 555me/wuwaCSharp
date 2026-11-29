using System;

namespace Aki.TDConfigMgr.Action;

public static class ETalkOptionParamTypeExtensions
{
	public static string ToEnumString(this ETalkOptionParamType value)
	{
		return value switch
		{
			ETalkOptionParamType.QteSucceed => "QteSucceed", 
			ETalkOptionParamType.QteFailed => "QteFailed", 
			ETalkOptionParamType.QteSucceedDelayExec => "QteSucceedDelayExec", 
			ETalkOptionParamType.QteFailedDelayExec => "QteFailedDelayExec", 
			ETalkOptionParamType.RogueRandomEvent => "RogueRandomEvent", 
			ETalkOptionParamType.PhoneMessageEmoji => "PhoneMessageEmoji", 
			ETalkOptionParamType.VisualNovel => "VisualNovel", 
			_ => value.ToString(), 
		};
	}

	public static ETalkOptionParamType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETalkOptionParamType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETalkOptionParamType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETalkOptionParamType.QteSucceed;
			return false;
		}
		switch (name)
		{
		case "QteSucceed":
			value = ETalkOptionParamType.QteSucceed;
			return true;
		case "QteFailed":
			value = ETalkOptionParamType.QteFailed;
			return true;
		case "QteSucceedDelayExec":
			value = ETalkOptionParamType.QteSucceedDelayExec;
			return true;
		case "QteFailedDelayExec":
			value = ETalkOptionParamType.QteFailedDelayExec;
			return true;
		case "RogueRandomEvent":
			value = ETalkOptionParamType.RogueRandomEvent;
			return true;
		case "PhoneMessageEmoji":
			value = ETalkOptionParamType.PhoneMessageEmoji;
			return true;
		case "VisualNovel":
			value = ETalkOptionParamType.VisualNovel;
			return true;
		default:
			value = ETalkOptionParamType.QteSucceed;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[7] { "QteSucceed", "QteFailed", "QteSucceedDelayExec", "QteFailedDelayExec", "RogueRandomEvent", "PhoneMessageEmoji", "VisualNovel" };
	}

	public static ETalkOptionParamType[] GetValues()
	{
		return new ETalkOptionParamType[7]
		{
			ETalkOptionParamType.QteSucceed,
			ETalkOptionParamType.QteFailed,
			ETalkOptionParamType.QteSucceedDelayExec,
			ETalkOptionParamType.QteFailedDelayExec,
			ETalkOptionParamType.RogueRandomEvent,
			ETalkOptionParamType.PhoneMessageEmoji,
			ETalkOptionParamType.VisualNovel
		};
	}

	public static string[] GetNames()
	{
		return new string[7] { "QteSucceed", "QteFailed", "QteSucceedDelayExec", "QteFailedDelayExec", "RogueRandomEvent", "PhoneMessageEmoji", "VisualNovel" };
	}
}
