using System;

namespace Aki.TDConfigMgr.Action;

public static class ETeleportTransitionTypeExtensions
{
	public static string ToEnumString(this ETeleportTransitionType value)
	{
		return value switch
		{
			ETeleportTransitionType.PlayMp4 => "PlayMp4", 
			ETeleportTransitionType.PlayEffect => "PlayEffect", 
			ETeleportTransitionType.CenterText => "CenterText", 
			ETeleportTransitionType.Seamless => "Seamless", 
			ETeleportTransitionType.FadeInScreen => "FadeInScreen", 
			ETeleportTransitionType.DigitalScreen => "DigitalScreen", 
			ETeleportTransitionType.CharacterDisplay => "CharacterDisplay", 
			ETeleportTransitionType.CustomLoading => "CustomLoading", 
			ETeleportTransitionType.CustomScreen => "CustomScreen", 
			ETeleportTransitionType.SpecialCustomLoading => "SpecialCustomLoading", 
			ETeleportTransitionType.PlayFlow => "PlayFlow", 
			_ => value.ToString(), 
		};
	}

	public static ETeleportTransitionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETeleportTransitionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETeleportTransitionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETeleportTransitionType.PlayMp4;
			return false;
		}
		switch (name)
		{
		case "PlayMp4":
			value = ETeleportTransitionType.PlayMp4;
			return true;
		case "PlayEffect":
			value = ETeleportTransitionType.PlayEffect;
			return true;
		case "CenterText":
			value = ETeleportTransitionType.CenterText;
			return true;
		case "Seamless":
			value = ETeleportTransitionType.Seamless;
			return true;
		case "FadeInScreen":
			value = ETeleportTransitionType.FadeInScreen;
			return true;
		case "DigitalScreen":
			value = ETeleportTransitionType.DigitalScreen;
			return true;
		case "CharacterDisplay":
			value = ETeleportTransitionType.CharacterDisplay;
			return true;
		case "CustomLoading":
			value = ETeleportTransitionType.CustomLoading;
			return true;
		case "CustomScreen":
			value = ETeleportTransitionType.CustomScreen;
			return true;
		case "SpecialCustomLoading":
			value = ETeleportTransitionType.SpecialCustomLoading;
			return true;
		case "PlayFlow":
			value = ETeleportTransitionType.PlayFlow;
			return true;
		default:
			value = ETeleportTransitionType.PlayMp4;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[11]
		{
			"PlayMp4", "PlayEffect", "CenterText", "Seamless", "FadeInScreen", "DigitalScreen", "CharacterDisplay", "CustomLoading", "CustomScreen", "SpecialCustomLoading",
			"PlayFlow"
		};
	}

	public static ETeleportTransitionType[] GetValues()
	{
		return new ETeleportTransitionType[11]
		{
			ETeleportTransitionType.PlayMp4,
			ETeleportTransitionType.PlayEffect,
			ETeleportTransitionType.CenterText,
			ETeleportTransitionType.Seamless,
			ETeleportTransitionType.FadeInScreen,
			ETeleportTransitionType.DigitalScreen,
			ETeleportTransitionType.CharacterDisplay,
			ETeleportTransitionType.CustomLoading,
			ETeleportTransitionType.CustomScreen,
			ETeleportTransitionType.SpecialCustomLoading,
			ETeleportTransitionType.PlayFlow
		};
	}

	public static string[] GetNames()
	{
		return new string[11]
		{
			"PlayMp4", "PlayEffect", "CenterText", "Seamless", "FadeInScreen", "DigitalScreen", "CharacterDisplay", "CustomLoading", "CustomScreen", "SpecialCustomLoading",
			"PlayFlow"
		};
	}
}
