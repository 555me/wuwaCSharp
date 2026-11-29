using System;

namespace Aki.TDConfigMgr.Action;

public static class EDarkTideMapMarkStateTypeExtensions
{
	public static string ToEnumString(this EDarkTideMapMarkStateType value)
	{
		return value switch
		{
			EDarkTideMapMarkStateType.Hide => "Hide", 
			EDarkTideMapMarkStateType.Show => "Show", 
			EDarkTideMapMarkStateType.Complete => "Complete", 
			_ => value.ToString(), 
		};
	}

	public static EDarkTideMapMarkStateType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDarkTideMapMarkStateType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDarkTideMapMarkStateType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDarkTideMapMarkStateType.Hide;
			return false;
		}
		switch (name)
		{
		case "Hide":
			value = EDarkTideMapMarkStateType.Hide;
			return true;
		case "Show":
			value = EDarkTideMapMarkStateType.Show;
			return true;
		case "Complete":
			value = EDarkTideMapMarkStateType.Complete;
			return true;
		default:
			value = EDarkTideMapMarkStateType.Hide;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Hide", "Show", "Complete" };
	}

	public static EDarkTideMapMarkStateType[] GetValues()
	{
		return new EDarkTideMapMarkStateType[3]
		{
			EDarkTideMapMarkStateType.Hide,
			EDarkTideMapMarkStateType.Show,
			EDarkTideMapMarkStateType.Complete
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Hide", "Show", "Complete" };
	}
}
