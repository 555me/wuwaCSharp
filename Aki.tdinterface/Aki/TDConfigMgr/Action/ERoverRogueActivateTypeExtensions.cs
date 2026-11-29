using System;

namespace Aki.TDConfigMgr.Action;

public static class ERoverRogueActivateTypeExtensions
{
	public static string ToEnumString(this ERoverRogueActivateType value)
	{
		return value switch
		{
			ERoverRogueActivateType.Shop => "Shop", 
			ERoverRogueActivateType.Event => "Event", 
			ERoverRogueActivateType.BlessGroup => "BlessGroup", 
			ERoverRogueActivateType.Loot => "Loot", 
			_ => value.ToString(), 
		};
	}

	public static ERoverRogueActivateType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERoverRogueActivateType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERoverRogueActivateType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERoverRogueActivateType.Shop;
			return false;
		}
		switch (name)
		{
		case "Shop":
			value = ERoverRogueActivateType.Shop;
			return true;
		case "Event":
			value = ERoverRogueActivateType.Event;
			return true;
		case "BlessGroup":
			value = ERoverRogueActivateType.BlessGroup;
			return true;
		case "Loot":
			value = ERoverRogueActivateType.Loot;
			return true;
		default:
			value = ERoverRogueActivateType.Shop;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Shop", "Event", "BlessGroup", "Loot" };
	}

	public static ERoverRogueActivateType[] GetValues()
	{
		return new ERoverRogueActivateType[4]
		{
			ERoverRogueActivateType.Shop,
			ERoverRogueActivateType.Event,
			ERoverRogueActivateType.BlessGroup,
			ERoverRogueActivateType.Loot
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Shop", "Event", "BlessGroup", "Loot" };
	}
}
