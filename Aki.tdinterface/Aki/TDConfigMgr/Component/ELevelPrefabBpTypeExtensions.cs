using System;

namespace Aki.TDConfigMgr.Component;

public static class ELevelPrefabBpTypeExtensions
{
	public static string ToEnumString(this ELevelPrefabBpType value)
	{
		return value switch
		{
			ELevelPrefabBpType.Item => "Item", 
			ELevelPrefabBpType.InteractedBox => "InteractedBox", 
			ELevelPrefabBpType.PhysicsItem => "PhysicsItem", 
			_ => value.ToString(), 
		};
	}

	public static ELevelPrefabBpType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELevelPrefabBpType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELevelPrefabBpType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELevelPrefabBpType.Item;
			return false;
		}
		switch (name)
		{
		case "Item":
			value = ELevelPrefabBpType.Item;
			return true;
		case "InteractedBox":
			value = ELevelPrefabBpType.InteractedBox;
			return true;
		case "PhysicsItem":
			value = ELevelPrefabBpType.PhysicsItem;
			return true;
		default:
			value = ELevelPrefabBpType.Item;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Item", "InteractedBox", "PhysicsItem" };
	}

	public static ELevelPrefabBpType[] GetValues()
	{
		return new ELevelPrefabBpType[3]
		{
			ELevelPrefabBpType.Item,
			ELevelPrefabBpType.InteractedBox,
			ELevelPrefabBpType.PhysicsItem
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Item", "InteractedBox", "PhysicsItem" };
	}
}
