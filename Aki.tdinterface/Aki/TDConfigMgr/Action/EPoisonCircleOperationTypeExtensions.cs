using System;

namespace Aki.TDConfigMgr.Action;

public static class EPoisonCircleOperationTypeExtensions
{
	public static string ToEnumString(this EPoisonCircleOperationType value)
	{
		return value switch
		{
			EPoisonCircleOperationType.Start => "Start", 
			EPoisonCircleOperationType.Reset => "Reset", 
			EPoisonCircleOperationType.PushNext => "PushNext", 
			_ => value.ToString(), 
		};
	}

	public static EPoisonCircleOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPoisonCircleOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPoisonCircleOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPoisonCircleOperationType.Start;
			return false;
		}
		switch (name)
		{
		case "Start":
			value = EPoisonCircleOperationType.Start;
			return true;
		case "Reset":
			value = EPoisonCircleOperationType.Reset;
			return true;
		case "PushNext":
			value = EPoisonCircleOperationType.PushNext;
			return true;
		default:
			value = EPoisonCircleOperationType.Start;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Start", "Reset", "PushNext" };
	}

	public static EPoisonCircleOperationType[] GetValues()
	{
		return new EPoisonCircleOperationType[3]
		{
			EPoisonCircleOperationType.Start,
			EPoisonCircleOperationType.Reset,
			EPoisonCircleOperationType.PushNext
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Start", "Reset", "PushNext" };
	}
}
