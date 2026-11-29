using System;

namespace Aki.TDConfigMgr.Action;

public static class ECameraOperationTypeExtensions
{
	public static string ToEnumString(this ECameraOperationType value)
	{
		return value switch
		{
			ECameraOperationType.Enable => "Enable", 
			ECameraOperationType.EnableSection => "EnableSection", 
			ECameraOperationType.Disable => "Disable", 
			_ => value.ToString(), 
		};
	}

	public static ECameraOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECameraOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECameraOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECameraOperationType.Enable;
			return false;
		}
		switch (name)
		{
		case "Enable":
			value = ECameraOperationType.Enable;
			return true;
		case "EnableSection":
			value = ECameraOperationType.EnableSection;
			return true;
		case "Disable":
			value = ECameraOperationType.Disable;
			return true;
		default:
			value = ECameraOperationType.Enable;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Enable", "EnableSection", "Disable" };
	}

	public static ECameraOperationType[] GetValues()
	{
		return new ECameraOperationType[3]
		{
			ECameraOperationType.Enable,
			ECameraOperationType.EnableSection,
			ECameraOperationType.Disable
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Enable", "EnableSection", "Disable" };
	}
}
