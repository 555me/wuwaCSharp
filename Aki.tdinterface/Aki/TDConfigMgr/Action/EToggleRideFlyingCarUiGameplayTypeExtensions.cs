using System;

namespace Aki.TDConfigMgr.Action;

public static class EToggleRideFlyingCarUiGameplayTypeExtensions
{
	public static string ToEnumString(this EToggleRideFlyingCarUiGameplayType value)
	{
		return value switch
		{
			EToggleRideFlyingCarUiGameplayType.Enable => "Enable", 
			EToggleRideFlyingCarUiGameplayType.Disable => "Disable", 
			_ => value.ToString(), 
		};
	}

	public static EToggleRideFlyingCarUiGameplayType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EToggleRideFlyingCarUiGameplayType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EToggleRideFlyingCarUiGameplayType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EToggleRideFlyingCarUiGameplayType.Enable;
			return false;
		}
		if (!(name == "Enable"))
		{
			if (name == "Disable")
			{
				value = EToggleRideFlyingCarUiGameplayType.Disable;
				return true;
			}
			value = EToggleRideFlyingCarUiGameplayType.Enable;
			return false;
		}
		value = EToggleRideFlyingCarUiGameplayType.Enable;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Enable", "Disable" };
	}

	public static EToggleRideFlyingCarUiGameplayType[] GetValues()
	{
		return new EToggleRideFlyingCarUiGameplayType[2]
		{
			EToggleRideFlyingCarUiGameplayType.Enable,
			EToggleRideFlyingCarUiGameplayType.Disable
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Enable", "Disable" };
	}
}
