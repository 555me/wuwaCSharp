using System;

namespace Aki.TDConfigMgr.Action;

public static class EPhoneMessageTypeExtensions
{
	public static string ToEnumString(this EPhoneMessageType value)
	{
		return value switch
		{
			EPhoneMessageType.Voice => "Voice", 
			EPhoneMessageType.Emoji => "Emoji", 
			EPhoneMessageType.Attachment => "Attachment", 
			EPhoneMessageType.SystemTip => "SystemTip", 
			_ => value.ToString(), 
		};
	}

	public static EPhoneMessageType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPhoneMessageType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPhoneMessageType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPhoneMessageType.Voice;
			return false;
		}
		switch (name)
		{
		case "Voice":
			value = EPhoneMessageType.Voice;
			return true;
		case "Emoji":
			value = EPhoneMessageType.Emoji;
			return true;
		case "Attachment":
			value = EPhoneMessageType.Attachment;
			return true;
		case "SystemTip":
			value = EPhoneMessageType.SystemTip;
			return true;
		default:
			value = EPhoneMessageType.Voice;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Voice", "Emoji", "Attachment", "SystemTip" };
	}

	public static EPhoneMessageType[] GetValues()
	{
		return new EPhoneMessageType[4]
		{
			EPhoneMessageType.Voice,
			EPhoneMessageType.Emoji,
			EPhoneMessageType.Attachment,
			EPhoneMessageType.SystemTip
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Voice", "Emoji", "Attachment", "SystemTip" };
	}
}
