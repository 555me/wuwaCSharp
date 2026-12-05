using System;

namespace Aki.TDConfigMgr.Action;

public static class ECustomScreenTypeExtensions
{
	public static string ToEnumString(this ECustomScreenType value)
	{
		return value switch
		{
			ECustomScreenType.Spine => "Spine", 
			ECustomScreenType.BackgroundImage => "BackgroundImage", 
			ECustomScreenType.Loading => "Loading", 
			_ => value.ToString(), 
		};
	}

	public static ECustomScreenType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECustomScreenType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECustomScreenType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECustomScreenType.Spine;
			return false;
		}
		switch (name)
		{
		case "Spine":
			value = ECustomScreenType.Spine;
			return true;
		case "BackgroundImage":
			value = ECustomScreenType.BackgroundImage;
			return true;
		case "Loading":
			value = ECustomScreenType.Loading;
			return true;
		default:
			value = ECustomScreenType.Spine;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Spine", "BackgroundImage", "Loading" };
	}

	public static ECustomScreenType[] GetValues()
	{
		return new ECustomScreenType[3]
		{
			ECustomScreenType.Spine,
			ECustomScreenType.BackgroundImage,
			ECustomScreenType.Loading
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Spine", "BackgroundImage", "Loading" };
	}
}
