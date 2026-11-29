using System;

namespace Aki.TDConfigMgr.Action;

public static class EPlayerOperationTypeExtensions
{
	public static string ToEnumString(this EPlayerOperationType value)
	{
		return value switch
		{
			EPlayerOperationType.EnableAll => "EnableAll", 
			EPlayerOperationType.DisableAll => "DisableAll", 
			EPlayerOperationType.DisableModule => "DisableModule", 
			_ => value.ToString(), 
		};
	}

	public static EPlayerOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayerOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayerOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayerOperationType.EnableAll;
			return false;
		}
		switch (name)
		{
		case "EnableAll":
			value = EPlayerOperationType.EnableAll;
			return true;
		case "DisableAll":
			value = EPlayerOperationType.DisableAll;
			return true;
		case "DisableModule":
			value = EPlayerOperationType.DisableModule;
			return true;
		default:
			value = EPlayerOperationType.EnableAll;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "EnableAll", "DisableAll", "DisableModule" };
	}

	public static EPlayerOperationType[] GetValues()
	{
		return new EPlayerOperationType[3]
		{
			EPlayerOperationType.EnableAll,
			EPlayerOperationType.DisableAll,
			EPlayerOperationType.DisableModule
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "EnableAll", "DisableAll", "DisableModule" };
	}
}
