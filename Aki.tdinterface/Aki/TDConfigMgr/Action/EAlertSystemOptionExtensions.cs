using System;

namespace Aki.TDConfigMgr.Action;

public static class EAlertSystemOptionExtensions
{
	public static string ToEnumString(this EAlertSystemOption value)
	{
		return value switch
		{
			EAlertSystemOption.EnableAlertArea => "EnableAlertArea", 
			EAlertSystemOption.ModifyAlertValue => "ModifyAlertValue", 
			EAlertSystemOption.EnableAlertUi => "EnableAlertUi", 
			EAlertSystemOption.SetAlertUiVisible => "SetAlertUiVisible", 
			_ => value.ToString(), 
		};
	}

	public static EAlertSystemOption FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAlertSystemOption 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAlertSystemOption value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAlertSystemOption.EnableAlertArea;
			return false;
		}
		switch (name)
		{
		case "EnableAlertArea":
			value = EAlertSystemOption.EnableAlertArea;
			return true;
		case "ModifyAlertValue":
			value = EAlertSystemOption.ModifyAlertValue;
			return true;
		case "EnableAlertUi":
			value = EAlertSystemOption.EnableAlertUi;
			return true;
		case "SetAlertUiVisible":
			value = EAlertSystemOption.SetAlertUiVisible;
			return true;
		default:
			value = EAlertSystemOption.EnableAlertArea;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "EnableAlertArea", "ModifyAlertValue", "EnableAlertUi", "SetAlertUiVisible" };
	}

	public static EAlertSystemOption[] GetValues()
	{
		return new EAlertSystemOption[4]
		{
			EAlertSystemOption.EnableAlertArea,
			EAlertSystemOption.ModifyAlertValue,
			EAlertSystemOption.EnableAlertUi,
			EAlertSystemOption.SetAlertUiVisible
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "EnableAlertArea", "ModifyAlertValue", "EnableAlertUi", "SetAlertUiVisible" };
	}
}
