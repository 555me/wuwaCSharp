using System;

namespace Aki.TDConfigMgr.Action;

public static class EResetPlayerFocusTypeExtensions
{
	public static string ToEnumString(this EResetPlayerFocusType value)
	{
		return value switch
		{
			EResetPlayerFocusType.ResetToDefaultDirection => "ResetToDefaultDirection", 
			EResetPlayerFocusType.ResetToFixedDirection => "ResetToFixedDirection", 
			_ => value.ToString(), 
		};
	}

	public static EResetPlayerFocusType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EResetPlayerFocusType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EResetPlayerFocusType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EResetPlayerFocusType.ResetToDefaultDirection;
			return false;
		}
		if (!(name == "ResetToDefaultDirection"))
		{
			if (name == "ResetToFixedDirection")
			{
				value = EResetPlayerFocusType.ResetToFixedDirection;
				return true;
			}
			value = EResetPlayerFocusType.ResetToDefaultDirection;
			return false;
		}
		value = EResetPlayerFocusType.ResetToDefaultDirection;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ResetToDefaultDirection", "ResetToFixedDirection" };
	}

	public static EResetPlayerFocusType[] GetValues()
	{
		return new EResetPlayerFocusType[2]
		{
			EResetPlayerFocusType.ResetToDefaultDirection,
			EResetPlayerFocusType.ResetToFixedDirection
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ResetToDefaultDirection", "ResetToFixedDirection" };
	}
}
