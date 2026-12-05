using System;

namespace Aki.TDConfigMgr.Action;

public static class ESlideRailEndTypeExtensions
{
	public static string ToEnumString(this ESlideRailEndType value)
	{
		return value switch
		{
			ESlideRailEndType.Player => "Player", 
			ESlideRailEndType.AiFollower => "AiFollower", 
			_ => value.ToString(), 
		};
	}

	public static ESlideRailEndType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESlideRailEndType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESlideRailEndType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESlideRailEndType.Player;
			return false;
		}
		if (!(name == "Player"))
		{
			if (name == "AiFollower")
			{
				value = ESlideRailEndType.AiFollower;
				return true;
			}
			value = ESlideRailEndType.Player;
			return false;
		}
		value = ESlideRailEndType.Player;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Player", "AiFollower" };
	}

	public static ESlideRailEndType[] GetValues()
	{
		return new ESlideRailEndType[2]
		{
			ESlideRailEndType.Player,
			ESlideRailEndType.AiFollower
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Player", "AiFollower" };
	}
}
