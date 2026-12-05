using System;

namespace Aki.TDConfigMgr.Component;

public static class EEntityCategoryExtensions
{
	public static string ToEnumString(this EEntityCategory value)
	{
		return value switch
		{
			EEntityCategory.MonsterMatchType => "MonsterMatchType", 
			EEntityCategory.ControlMatchType => "ControlMatchType", 
			EEntityCategory.ItemFoundation => "ItemFoundation", 
			EEntityCategory.DestructibleType => "DestructibleType", 
			_ => value.ToString(), 
		};
	}

	public static EEntityCategory FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEntityCategory 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEntityCategory value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEntityCategory.MonsterMatchType;
			return false;
		}
		switch (name)
		{
		case "MonsterMatchType":
			value = EEntityCategory.MonsterMatchType;
			return true;
		case "ControlMatchType":
			value = EEntityCategory.ControlMatchType;
			return true;
		case "ItemFoundation":
			value = EEntityCategory.ItemFoundation;
			return true;
		case "DestructibleType":
			value = EEntityCategory.DestructibleType;
			return true;
		default:
			value = EEntityCategory.MonsterMatchType;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "MonsterMatchType", "ControlMatchType", "ItemFoundation", "DestructibleType" };
	}

	public static EEntityCategory[] GetValues()
	{
		return new EEntityCategory[4]
		{
			EEntityCategory.MonsterMatchType,
			EEntityCategory.ControlMatchType,
			EEntityCategory.ItemFoundation,
			EEntityCategory.DestructibleType
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "MonsterMatchType", "ControlMatchType", "ItemFoundation", "DestructibleType" };
	}
}
