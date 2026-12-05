using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelDisplayItemTypeExtensions
{
	public static string ToEnumString(this EVisualNovelDisplayItemType value)
	{
		return value switch
		{
			EVisualNovelDisplayItemType.Image => "Image", 
			EVisualNovelDisplayItemType.Prefab => "Prefab", 
			EVisualNovelDisplayItemType.Close => "Close", 
			_ => value.ToString(), 
		};
	}

	public static EVisualNovelDisplayItemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelDisplayItemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelDisplayItemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelDisplayItemType.Image;
			return false;
		}
		switch (name)
		{
		case "Image":
			value = EVisualNovelDisplayItemType.Image;
			return true;
		case "Prefab":
			value = EVisualNovelDisplayItemType.Prefab;
			return true;
		case "Close":
			value = EVisualNovelDisplayItemType.Close;
			return true;
		default:
			value = EVisualNovelDisplayItemType.Image;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Image", "Prefab", "Close" };
	}

	public static EVisualNovelDisplayItemType[] GetValues()
	{
		return new EVisualNovelDisplayItemType[3]
		{
			EVisualNovelDisplayItemType.Image,
			EVisualNovelDisplayItemType.Prefab,
			EVisualNovelDisplayItemType.Close
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Image", "Prefab", "Close" };
	}
}
