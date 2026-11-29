using System;

namespace Aki.TDConfigMgr.Action;

public static class EChangeElementalBoxStateTargetTypeExtensions
{
	public static string ToEnumString(this EChangeElementalBoxStateTargetType value)
	{
		return value switch
		{
			EChangeElementalBoxStateTargetType.Player => "Player", 
			EChangeElementalBoxStateTargetType.TargetBoxId => "TargetBoxId", 
			_ => value.ToString(), 
		};
	}

	public static EChangeElementalBoxStateTargetType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EChangeElementalBoxStateTargetType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EChangeElementalBoxStateTargetType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EChangeElementalBoxStateTargetType.Player;
			return false;
		}
		if (!(name == "Player"))
		{
			if (name == "TargetBoxId")
			{
				value = EChangeElementalBoxStateTargetType.TargetBoxId;
				return true;
			}
			value = EChangeElementalBoxStateTargetType.Player;
			return false;
		}
		value = EChangeElementalBoxStateTargetType.Player;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Player", "TargetBoxId" };
	}

	public static EChangeElementalBoxStateTargetType[] GetValues()
	{
		return new EChangeElementalBoxStateTargetType[2]
		{
			EChangeElementalBoxStateTargetType.Player,
			EChangeElementalBoxStateTargetType.TargetBoxId
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Player", "TargetBoxId" };
	}
}
