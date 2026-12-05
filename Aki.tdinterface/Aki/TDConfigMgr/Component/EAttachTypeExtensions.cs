using System;

namespace Aki.TDConfigMgr.Component;

public static class EAttachTypeExtensions
{
	public static string ToEnumString(this EAttachType value)
	{
		return value switch
		{
			EAttachType.Actor => "Actor", 
			EAttachType.Entity => "Entity", 
			EAttachType.Dynamic => "Dynamic", 
			EAttachType.RelativePoint => "RelativePoint", 
			EAttachType.Player => "Player", 
			_ => value.ToString(), 
		};
	}

	public static EAttachType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAttachType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAttachType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAttachType.Actor;
			return false;
		}
		switch (name)
		{
		case "Actor":
			value = EAttachType.Actor;
			return true;
		case "Entity":
			value = EAttachType.Entity;
			return true;
		case "Dynamic":
			value = EAttachType.Dynamic;
			return true;
		case "RelativePoint":
			value = EAttachType.RelativePoint;
			return true;
		case "Player":
			value = EAttachType.Player;
			return true;
		default:
			value = EAttachType.Actor;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Actor", "Entity", "Dynamic", "RelativePoint", "Player" };
	}

	public static EAttachType[] GetValues()
	{
		return new EAttachType[5]
		{
			EAttachType.Actor,
			EAttachType.Entity,
			EAttachType.Dynamic,
			EAttachType.RelativePoint,
			EAttachType.Player
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Actor", "Entity", "Dynamic", "RelativePoint", "Player" };
	}
}
