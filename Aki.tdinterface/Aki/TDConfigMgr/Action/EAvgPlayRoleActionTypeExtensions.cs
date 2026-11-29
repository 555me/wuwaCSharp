using System;

namespace Aki.TDConfigMgr.Action;

public static class EAvgPlayRoleActionTypeExtensions
{
	public static string ToEnumString(this EAvgPlayRoleActionType value)
	{
		return value switch
		{
			EAvgPlayRoleActionType.Enter => "Enter", 
			EAvgPlayRoleActionType.GroupDialog => "GroupDialog", 
			EAvgPlayRoleActionType.Exit => "Exit", 
			_ => value.ToString(), 
		};
	}

	public static EAvgPlayRoleActionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAvgPlayRoleActionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAvgPlayRoleActionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAvgPlayRoleActionType.Enter;
			return false;
		}
		switch (name)
		{
		case "Enter":
			value = EAvgPlayRoleActionType.Enter;
			return true;
		case "GroupDialog":
			value = EAvgPlayRoleActionType.GroupDialog;
			return true;
		case "Exit":
			value = EAvgPlayRoleActionType.Exit;
			return true;
		default:
			value = EAvgPlayRoleActionType.Enter;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Enter", "GroupDialog", "Exit" };
	}

	public static EAvgPlayRoleActionType[] GetValues()
	{
		return new EAvgPlayRoleActionType[3]
		{
			EAvgPlayRoleActionType.Enter,
			EAvgPlayRoleActionType.GroupDialog,
			EAvgPlayRoleActionType.Exit
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Enter", "GroupDialog", "Exit" };
	}
}
