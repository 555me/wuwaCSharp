using System;

namespace Aki.TDConfigMgr.Component;

public static class ELookAtTargetTypeExtensions
{
	public static string ToEnumString(this ELookAtTargetType value)
	{
		return value switch
		{
			ELookAtTargetType.Entity => "Entity", 
			ELookAtTargetType.Player => "Player", 
			_ => value.ToString(), 
		};
	}

	public static ELookAtTargetType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELookAtTargetType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELookAtTargetType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELookAtTargetType.Entity;
			return false;
		}
		if (!(name == "Entity"))
		{
			if (name == "Player")
			{
				value = ELookAtTargetType.Player;
				return true;
			}
			value = ELookAtTargetType.Entity;
			return false;
		}
		value = ELookAtTargetType.Entity;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Entity", "Player" };
	}

	public static ELookAtTargetType[] GetValues()
	{
		return new ELookAtTargetType[2]
		{
			ELookAtTargetType.Entity,
			ELookAtTargetType.Player
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Entity", "Player" };
	}
}
