using System;

namespace Aki.TDConfigMgr.Action;

public static class EFadeBackgroundTypeExtensions
{
	public static string ToEnumString(this EFadeBackgroundType value)
	{
		return value switch
		{
			EFadeBackgroundType.Spine => "Spine", 
			EFadeBackgroundType.BackgroundImage => "BackgroundImage", 
			EFadeBackgroundType.UiPrefab => "UiPrefab", 
			_ => value.ToString(), 
		};
	}

	public static EFadeBackgroundType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFadeBackgroundType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFadeBackgroundType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFadeBackgroundType.Spine;
			return false;
		}
		switch (name)
		{
		case "Spine":
			value = EFadeBackgroundType.Spine;
			return true;
		case "BackgroundImage":
			value = EFadeBackgroundType.BackgroundImage;
			return true;
		case "UiPrefab":
			value = EFadeBackgroundType.UiPrefab;
			return true;
		default:
			value = EFadeBackgroundType.Spine;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Spine", "BackgroundImage", "UiPrefab" };
	}

	public static EFadeBackgroundType[] GetValues()
	{
		return new EFadeBackgroundType[3]
		{
			EFadeBackgroundType.Spine,
			EFadeBackgroundType.BackgroundImage,
			EFadeBackgroundType.UiPrefab
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Spine", "BackgroundImage", "UiPrefab" };
	}
}
