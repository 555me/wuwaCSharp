using System;

namespace Aki.TDConfigMgr.Quest;

public static class EBudgetCameraTypeExtensions
{
	public static string ToEnumString(this EBudgetCameraType value)
	{
		if (value == EBudgetCameraType.Role)
		{
			return "Role";
		}
		return value.ToString();
	}

	public static EBudgetCameraType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBudgetCameraType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBudgetCameraType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBudgetCameraType.Role;
			return false;
		}
		if (name == "Role")
		{
			value = EBudgetCameraType.Role;
			return true;
		}
		value = EBudgetCameraType.Role;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Role" };
	}

	public static EBudgetCameraType[] GetValues()
	{
		return new EBudgetCameraType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Role" };
	}
}
