using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelCgTypeExtensions
{
	public static string ToEnumString(this EVisualNovelCgType value)
	{
		return value switch
		{
			EVisualNovelCgType.LoadPrefab => "LoadPrefab", 
			EVisualNovelCgType.LoadImage => "LoadImage", 
			EVisualNovelCgType.Clean => "Clean", 
			_ => value.ToString(), 
		};
	}

	public static EVisualNovelCgType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelCgType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelCgType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelCgType.LoadPrefab;
			return false;
		}
		switch (name)
		{
		case "LoadPrefab":
			value = EVisualNovelCgType.LoadPrefab;
			return true;
		case "LoadImage":
			value = EVisualNovelCgType.LoadImage;
			return true;
		case "Clean":
			value = EVisualNovelCgType.Clean;
			return true;
		default:
			value = EVisualNovelCgType.LoadPrefab;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "LoadPrefab", "LoadImage", "Clean" };
	}

	public static EVisualNovelCgType[] GetValues()
	{
		return new EVisualNovelCgType[3]
		{
			EVisualNovelCgType.LoadPrefab,
			EVisualNovelCgType.LoadImage,
			EVisualNovelCgType.Clean
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "LoadPrefab", "LoadImage", "Clean" };
	}
}
