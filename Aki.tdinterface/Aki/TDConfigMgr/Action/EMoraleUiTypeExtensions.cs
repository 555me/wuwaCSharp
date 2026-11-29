using System;

namespace Aki.TDConfigMgr.Action;

public static class EMoraleUiTypeExtensions
{
	public static string ToEnumString(this EMoraleUiType value)
	{
		return value switch
		{
			EMoraleUiType.MoraleUi24 => "MoraleUi2_4", 
			EMoraleUiType.MoraleUi32 => "MoraleUi3_2", 
			_ => value.ToString(), 
		};
	}

	public static EMoraleUiType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMoraleUiType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMoraleUiType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMoraleUiType.MoraleUi24;
			return false;
		}
		if (!(name == "MoraleUi2_4"))
		{
			if (name == "MoraleUi3_2")
			{
				value = EMoraleUiType.MoraleUi32;
				return true;
			}
			value = EMoraleUiType.MoraleUi24;
			return false;
		}
		value = EMoraleUiType.MoraleUi24;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "MoraleUi2_4", "MoraleUi3_2" };
	}

	public static EMoraleUiType[] GetValues()
	{
		return new EMoraleUiType[2]
		{
			EMoraleUiType.MoraleUi24,
			EMoraleUiType.MoraleUi32
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "MoraleUi24", "MoraleUi32" };
	}
}
