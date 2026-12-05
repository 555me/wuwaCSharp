using System;

namespace Aki.TDConfigMgr.Quest;

public static class ERollBlockInteractTypeExtensions
{
	public static string ToEnumString(this ERollBlockInteractType value)
	{
		return value switch
		{
			ERollBlockInteractType.Normal => "Normal", 
			ERollBlockInteractType.Attack => "Attack", 
			ERollBlockInteractType.Trigger => "Trigger", 
			_ => value.ToString(), 
		};
	}

	public static ERollBlockInteractType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERollBlockInteractType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERollBlockInteractType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERollBlockInteractType.Normal;
			return false;
		}
		switch (name)
		{
		case "Normal":
			value = ERollBlockInteractType.Normal;
			return true;
		case "Attack":
			value = ERollBlockInteractType.Attack;
			return true;
		case "Trigger":
			value = ERollBlockInteractType.Trigger;
			return true;
		default:
			value = ERollBlockInteractType.Normal;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Normal", "Attack", "Trigger" };
	}

	public static ERollBlockInteractType[] GetValues()
	{
		return new ERollBlockInteractType[3]
		{
			ERollBlockInteractType.Normal,
			ERollBlockInteractType.Attack,
			ERollBlockInteractType.Trigger
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Normal", "Attack", "Trigger" };
	}
}
