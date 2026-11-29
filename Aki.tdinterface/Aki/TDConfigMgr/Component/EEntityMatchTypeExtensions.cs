using System;

namespace Aki.TDConfigMgr.Component;

public static class EEntityMatchTypeExtensions
{
	public static string ToEnumString(this EEntityMatchType value)
	{
		return value switch
		{
			EEntityMatchType.Player => "Player", 
			EEntityMatchType.AllCharacter => "AllCharacter", 
			EEntityMatchType.DynamicEntityMatch => "DynamicEntityMatch", 
			EEntityMatchType.SpecificBp => "SpecificBp", 
			_ => value.ToString(), 
		};
	}

	public static EEntityMatchType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEntityMatchType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEntityMatchType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEntityMatchType.Player;
			return false;
		}
		switch (name)
		{
		case "Player":
			value = EEntityMatchType.Player;
			return true;
		case "AllCharacter":
			value = EEntityMatchType.AllCharacter;
			return true;
		case "DynamicEntityMatch":
			value = EEntityMatchType.DynamicEntityMatch;
			return true;
		case "SpecificBp":
			value = EEntityMatchType.SpecificBp;
			return true;
		default:
			value = EEntityMatchType.Player;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Player", "AllCharacter", "DynamicEntityMatch", "SpecificBp" };
	}

	public static EEntityMatchType[] GetValues()
	{
		return new EEntityMatchType[4]
		{
			EEntityMatchType.Player,
			EEntityMatchType.AllCharacter,
			EEntityMatchType.DynamicEntityMatch,
			EEntityMatchType.SpecificBp
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Player", "AllCharacter", "DynamicEntityMatch", "SpecificBp" };
	}
}
