using System;

namespace Aki.TDConfigMgr.Action;

public static class ELiveScOperationTypeExtensions
{
	public static string ToEnumString(this ELiveScOperationType value)
	{
		return value switch
		{
			ELiveScOperationType.Send => "Send", 
			ELiveScOperationType.Clear => "Clear", 
			_ => value.ToString(), 
		};
	}

	public static ELiveScOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELiveScOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELiveScOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELiveScOperationType.Send;
			return false;
		}
		if (!(name == "Send"))
		{
			if (name == "Clear")
			{
				value = ELiveScOperationType.Clear;
				return true;
			}
			value = ELiveScOperationType.Send;
			return false;
		}
		value = ELiveScOperationType.Send;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Send", "Clear" };
	}

	public static ELiveScOperationType[] GetValues()
	{
		return new ELiveScOperationType[2]
		{
			ELiveScOperationType.Send,
			ELiveScOperationType.Clear
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Send", "Clear" };
	}
}
