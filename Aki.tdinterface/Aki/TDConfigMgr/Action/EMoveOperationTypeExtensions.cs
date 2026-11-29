using System;

namespace Aki.TDConfigMgr.Action;

public static class EMoveOperationTypeExtensions
{
	public static string ToEnumString(this EMoveOperationType value)
	{
		return value switch
		{
			EMoveOperationType.Enable => "Enable", 
			EMoveOperationType.Disable => "Disable", 
			_ => value.ToString(), 
		};
	}

	public static EMoveOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMoveOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMoveOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMoveOperationType.Enable;
			return false;
		}
		if (!(name == "Enable"))
		{
			if (name == "Disable")
			{
				value = EMoveOperationType.Disable;
				return true;
			}
			value = EMoveOperationType.Enable;
			return false;
		}
		value = EMoveOperationType.Enable;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Enable", "Disable" };
	}

	public static EMoveOperationType[] GetValues()
	{
		return new EMoveOperationType[2]
		{
			EMoveOperationType.Enable,
			EMoveOperationType.Disable
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Enable", "Disable" };
	}
}
