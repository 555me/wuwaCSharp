using System;

namespace Aki.TDConfigMgr.Action;

public static class ESubScreenOperationTypeExtensions
{
	public static string ToEnumString(this ESubScreenOperationType value)
	{
		return value switch
		{
			ESubScreenOperationType.Init => "Init", 
			ESubScreenOperationType.Adjust => "Adjust", 
			ESubScreenOperationType.Exit => "Exit", 
			_ => value.ToString(), 
		};
	}

	public static ESubScreenOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESubScreenOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESubScreenOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESubScreenOperationType.Init;
			return false;
		}
		switch (name)
		{
		case "Init":
			value = ESubScreenOperationType.Init;
			return true;
		case "Adjust":
			value = ESubScreenOperationType.Adjust;
			return true;
		case "Exit":
			value = ESubScreenOperationType.Exit;
			return true;
		default:
			value = ESubScreenOperationType.Init;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Init", "Adjust", "Exit" };
	}

	public static ESubScreenOperationType[] GetValues()
	{
		return new ESubScreenOperationType[3]
		{
			ESubScreenOperationType.Init,
			ESubScreenOperationType.Adjust,
			ESubScreenOperationType.Exit
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Init", "Adjust", "Exit" };
	}
}
