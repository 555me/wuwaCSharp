using System;

namespace Aki.TDConfigMgr.Component;

public static class EInteractStyleTypeExtensions
{
	public static string ToEnumString(this EInteractStyleType value)
	{
		return value switch
		{
			EInteractStyleType.Panorama => "Panorama", 
			EInteractStyleType.DarkTideDropItem => "DarkTideDropItem", 
			EInteractStyleType.EntityPart => "EntityPart", 
			_ => value.ToString(), 
		};
	}

	public static EInteractStyleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInteractStyleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInteractStyleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInteractStyleType.Panorama;
			return false;
		}
		switch (name)
		{
		case "Panorama":
			value = EInteractStyleType.Panorama;
			return true;
		case "DarkTideDropItem":
			value = EInteractStyleType.DarkTideDropItem;
			return true;
		case "EntityPart":
			value = EInteractStyleType.EntityPart;
			return true;
		default:
			value = EInteractStyleType.Panorama;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Panorama", "DarkTideDropItem", "EntityPart" };
	}

	public static EInteractStyleType[] GetValues()
	{
		return new EInteractStyleType[3]
		{
			EInteractStyleType.Panorama,
			EInteractStyleType.DarkTideDropItem,
			EInteractStyleType.EntityPart
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Panorama", "DarkTideDropItem", "EntityPart" };
	}
}
