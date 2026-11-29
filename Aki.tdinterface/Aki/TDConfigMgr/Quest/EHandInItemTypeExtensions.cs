using System;

namespace Aki.TDConfigMgr.Quest;

public static class EHandInItemTypeExtensions
{
	public static string ToEnumString(this EHandInItemType value)
	{
		return value switch
		{
			EHandInItemType.ItemIds => "ItemIds", 
			EHandInItemType.ItemType => "ItemType", 
			_ => value.ToString(), 
		};
	}

	public static EHandInItemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EHandInItemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EHandInItemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EHandInItemType.ItemIds;
			return false;
		}
		if (!(name == "ItemIds"))
		{
			if (name == "ItemType")
			{
				value = EHandInItemType.ItemType;
				return true;
			}
			value = EHandInItemType.ItemIds;
			return false;
		}
		value = EHandInItemType.ItemIds;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ItemIds", "ItemType" };
	}

	public static EHandInItemType[] GetValues()
	{
		return new EHandInItemType[2]
		{
			EHandInItemType.ItemIds,
			EHandInItemType.ItemType
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ItemIds", "ItemType" };
	}
}
