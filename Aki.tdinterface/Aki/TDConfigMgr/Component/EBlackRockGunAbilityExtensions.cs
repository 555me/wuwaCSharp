using System;

namespace Aki.TDConfigMgr.Component;

public static class EBlackRockGunAbilityExtensions
{
	public static string ToEnumString(this EBlackRockGunAbility value)
	{
		return value switch
		{
			EBlackRockGunAbility.Move => "Move", 
			EBlackRockGunAbility.Rotate => "Rotate", 
			EBlackRockGunAbility.Mist => "Mist", 
			EBlackRockGunAbility.Bounce => "Bounce", 
			_ => value.ToString(), 
		};
	}

	public static EBlackRockGunAbility FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBlackRockGunAbility 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBlackRockGunAbility value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBlackRockGunAbility.Move;
			return false;
		}
		switch (name)
		{
		case "Move":
			value = EBlackRockGunAbility.Move;
			return true;
		case "Rotate":
			value = EBlackRockGunAbility.Rotate;
			return true;
		case "Mist":
			value = EBlackRockGunAbility.Mist;
			return true;
		case "Bounce":
			value = EBlackRockGunAbility.Bounce;
			return true;
		default:
			value = EBlackRockGunAbility.Move;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Move", "Rotate", "Mist", "Bounce" };
	}

	public static EBlackRockGunAbility[] GetValues()
	{
		return new EBlackRockGunAbility[4]
		{
			EBlackRockGunAbility.Move,
			EBlackRockGunAbility.Rotate,
			EBlackRockGunAbility.Mist,
			EBlackRockGunAbility.Bounce
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Move", "Rotate", "Mist", "Bounce" };
	}
}
