using System;

namespace Aki.TDConfigMgr.Action;

public static class EOccupationActionTypeExtensions
{
	public static string ToEnumString(this EOccupationActionType value)
	{
		return value switch
		{
			EOccupationActionType.Request => "Request", 
			EOccupationActionType.Release => "Release", 
			_ => value.ToString(), 
		};
	}

	public static EOccupationActionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EOccupationActionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EOccupationActionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EOccupationActionType.Request;
			return false;
		}
		if (!(name == "Request"))
		{
			if (name == "Release")
			{
				value = EOccupationActionType.Release;
				return true;
			}
			value = EOccupationActionType.Request;
			return false;
		}
		value = EOccupationActionType.Request;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Request", "Release" };
	}

	public static EOccupationActionType[] GetValues()
	{
		return new EOccupationActionType[2]
		{
			EOccupationActionType.Request,
			EOccupationActionType.Release
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Request", "Release" };
	}
}
