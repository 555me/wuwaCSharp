using System;

namespace Aki.TDConfigMgr.Action;

public static class EUiOperationTypeExtensions
{
	public static string ToEnumString(this EUiOperationType value)
	{
		return value switch
		{
			EUiOperationType.Enable => "Enable", 
			EUiOperationType.EnableSectionalUi => "EnableSectionalUi", 
			EUiOperationType.Disable => "Disable", 
			_ => value.ToString(), 
		};
	}

	public static EUiOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EUiOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EUiOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EUiOperationType.Enable;
			return false;
		}
		switch (name)
		{
		case "Enable":
			value = EUiOperationType.Enable;
			return true;
		case "EnableSectionalUi":
			value = EUiOperationType.EnableSectionalUi;
			return true;
		case "Disable":
			value = EUiOperationType.Disable;
			return true;
		default:
			value = EUiOperationType.Enable;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Enable", "EnableSectionalUi", "Disable" };
	}

	public static EUiOperationType[] GetValues()
	{
		return new EUiOperationType[3]
		{
			EUiOperationType.Enable,
			EUiOperationType.EnableSectionalUi,
			EUiOperationType.Disable
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Enable", "EnableSectionalUi", "Disable" };
	}
}
