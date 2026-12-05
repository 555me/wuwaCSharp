using System;

namespace Aki.TDConfigMgr.Action;

public static class ESetJigsawItemTypeExtensions
{
	public static string ToEnumString(this ESetJigsawItemType value)
	{
		if (value == ESetJigsawItemType.MoveJigsawItem)
		{
			return "MoveJigsawItem";
		}
		return value.ToString();
	}

	public static ESetJigsawItemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESetJigsawItemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESetJigsawItemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESetJigsawItemType.MoveJigsawItem;
			return false;
		}
		if (name == "MoveJigsawItem")
		{
			value = ESetJigsawItemType.MoveJigsawItem;
			return true;
		}
		value = ESetJigsawItemType.MoveJigsawItem;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "MoveJigsawItem" };
	}

	public static ESetJigsawItemType[] GetValues()
	{
		return new ESetJigsawItemType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "MoveJigsawItem" };
	}
}
