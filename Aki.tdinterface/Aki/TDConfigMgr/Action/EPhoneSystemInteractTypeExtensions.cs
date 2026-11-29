using System;

namespace Aki.TDConfigMgr.Action;

public static class EPhoneSystemInteractTypeExtensions
{
	public static string ToEnumString(this EPhoneSystemInteractType value)
	{
		return value switch
		{
			EPhoneSystemInteractType.SendPhoneMessage => "SendPhoneMessage", 
			EPhoneSystemInteractType.DeletePhoneMessage => "DeletePhoneMessage", 
			EPhoneSystemInteractType.OpenPhoneMessageBoard => "OpenPhoneMessageBoard", 
			EPhoneSystemInteractType.FlowOpenPhoneMessage => "FlowOpenPhoneMessage", 
			_ => value.ToString(), 
		};
	}

	public static EPhoneSystemInteractType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPhoneSystemInteractType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPhoneSystemInteractType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPhoneSystemInteractType.SendPhoneMessage;
			return false;
		}
		switch (name)
		{
		case "SendPhoneMessage":
			value = EPhoneSystemInteractType.SendPhoneMessage;
			return true;
		case "DeletePhoneMessage":
			value = EPhoneSystemInteractType.DeletePhoneMessage;
			return true;
		case "OpenPhoneMessageBoard":
			value = EPhoneSystemInteractType.OpenPhoneMessageBoard;
			return true;
		case "FlowOpenPhoneMessage":
			value = EPhoneSystemInteractType.FlowOpenPhoneMessage;
			return true;
		default:
			value = EPhoneSystemInteractType.SendPhoneMessage;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "SendPhoneMessage", "DeletePhoneMessage", "OpenPhoneMessageBoard", "FlowOpenPhoneMessage" };
	}

	public static EPhoneSystemInteractType[] GetValues()
	{
		return new EPhoneSystemInteractType[4]
		{
			EPhoneSystemInteractType.SendPhoneMessage,
			EPhoneSystemInteractType.DeletePhoneMessage,
			EPhoneSystemInteractType.OpenPhoneMessageBoard,
			EPhoneSystemInteractType.FlowOpenPhoneMessage
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "SendPhoneMessage", "DeletePhoneMessage", "OpenPhoneMessageBoard", "FlowOpenPhoneMessage" };
	}
}
