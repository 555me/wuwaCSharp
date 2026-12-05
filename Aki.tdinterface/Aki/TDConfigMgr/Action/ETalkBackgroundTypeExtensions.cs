using System;

namespace Aki.TDConfigMgr.Action;

public static class ETalkBackgroundTypeExtensions
{
	public static string ToEnumString(this ETalkBackgroundType value)
	{
		return value switch
		{
			ETalkBackgroundType.Clean => "Clean", 
			ETalkBackgroundType.Image => "Image", 
			ETalkBackgroundType.ImageByMcGender => "ImageByMcGender", 
			ETalkBackgroundType.Icon => "Icon", 
			ETalkBackgroundType.SpineImage => "SpineImage", 
			_ => value.ToString(), 
		};
	}

	public static ETalkBackgroundType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETalkBackgroundType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETalkBackgroundType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETalkBackgroundType.Clean;
			return false;
		}
		switch (name)
		{
		case "Clean":
			value = ETalkBackgroundType.Clean;
			return true;
		case "Image":
			value = ETalkBackgroundType.Image;
			return true;
		case "ImageByMcGender":
			value = ETalkBackgroundType.ImageByMcGender;
			return true;
		case "Icon":
			value = ETalkBackgroundType.Icon;
			return true;
		case "SpineImage":
			value = ETalkBackgroundType.SpineImage;
			return true;
		default:
			value = ETalkBackgroundType.Clean;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Clean", "Image", "ImageByMcGender", "Icon", "SpineImage" };
	}

	public static ETalkBackgroundType[] GetValues()
	{
		return new ETalkBackgroundType[5]
		{
			ETalkBackgroundType.Clean,
			ETalkBackgroundType.Image,
			ETalkBackgroundType.ImageByMcGender,
			ETalkBackgroundType.Icon,
			ETalkBackgroundType.SpineImage
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Clean", "Image", "ImageByMcGender", "Icon", "SpineImage" };
	}
}
