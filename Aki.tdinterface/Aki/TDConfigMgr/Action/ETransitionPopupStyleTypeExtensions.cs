using System;

namespace Aki.TDConfigMgr.Action;

public static class ETransitionPopupStyleTypeExtensions
{
	public static string ToEnumString(this ETransitionPopupStyleType value)
	{
		return value switch
		{
			ETransitionPopupStyleType.LeftTopTip => "LeftTopTip", 
			ETransitionPopupStyleType.LeftBottomTransition => "LeftBottomTransition", 
			ETransitionPopupStyleType.ArtText => "ArtText", 
			_ => value.ToString(), 
		};
	}

	public static ETransitionPopupStyleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETransitionPopupStyleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETransitionPopupStyleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETransitionPopupStyleType.LeftTopTip;
			return false;
		}
		switch (name)
		{
		case "LeftTopTip":
			value = ETransitionPopupStyleType.LeftTopTip;
			return true;
		case "LeftBottomTransition":
			value = ETransitionPopupStyleType.LeftBottomTransition;
			return true;
		case "ArtText":
			value = ETransitionPopupStyleType.ArtText;
			return true;
		default:
			value = ETransitionPopupStyleType.LeftTopTip;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "LeftTopTip", "LeftBottomTransition", "ArtText" };
	}

	public static ETransitionPopupStyleType[] GetValues()
	{
		return new ETransitionPopupStyleType[3]
		{
			ETransitionPopupStyleType.LeftTopTip,
			ETransitionPopupStyleType.LeftBottomTransition,
			ETransitionPopupStyleType.ArtText
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "LeftTopTip", "LeftBottomTransition", "ArtText" };
	}
}
