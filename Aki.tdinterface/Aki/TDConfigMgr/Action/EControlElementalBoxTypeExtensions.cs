using System;

namespace Aki.TDConfigMgr.Action;

public static class EControlElementalBoxTypeExtensions
{
	public static string ToEnumString(this EControlElementalBoxType value)
	{
		return value switch
		{
			EControlElementalBoxType.Capture => "Capture", 
			EControlElementalBoxType.Return => "Return", 
			_ => value.ToString(), 
		};
	}

	public static EControlElementalBoxType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EControlElementalBoxType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EControlElementalBoxType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EControlElementalBoxType.Capture;
			return false;
		}
		if (!(name == "Capture"))
		{
			if (name == "Return")
			{
				value = EControlElementalBoxType.Return;
				return true;
			}
			value = EControlElementalBoxType.Capture;
			return false;
		}
		value = EControlElementalBoxType.Capture;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Capture", "Return" };
	}

	public static EControlElementalBoxType[] GetValues()
	{
		return new EControlElementalBoxType[2]
		{
			EControlElementalBoxType.Capture,
			EControlElementalBoxType.Return
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Capture", "Return" };
	}
}
