using System;

namespace Aki.TDConfigMgr.Action;

public static class ETalkItemTypeExtensions
{
	public static string ToEnumString(this ETalkItemType value)
	{
		return value switch
		{
			ETalkItemType.Talk => "Talk", 
			ETalkItemType.Option => "Option", 
			ETalkItemType.CenterText => "CenterText", 
			ETalkItemType.SystemOption => "SystemOption", 
			ETalkItemType.QTE => "QTE", 
			ETalkItemType.NoTextItem => "NoTextItem", 
			ETalkItemType.PhoneMessage => "PhoneMessage", 
			ETalkItemType.AvgTalk => "AvgTalk", 
			ETalkItemType.AvgEnter => "AvgEnter", 
			ETalkItemType.AvgExit => "AvgExit", 
			ETalkItemType.AvgOption => "AvgOption", 
			ETalkItemType.AvgNarration => "AvgNarration", 
			ETalkItemType.AvgCenterText => "AvgCenterText", 
			ETalkItemType.VisualNovelTalk => "VisualNovelTalk", 
			ETalkItemType.VisualNovelNoTextItem => "VisualNovelNoTextItem", 
			ETalkItemType.VisualNovelNarration => "VisualNovelNarration", 
			ETalkItemType.VisualNovelOption => "VisualNovelOption", 
			ETalkItemType.VisualNovelCenterText => "VisualNovelCenterText", 
			_ => value.ToString(), 
		};
	}

	public static ETalkItemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETalkItemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETalkItemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETalkItemType.Talk;
			return false;
		}
		switch (name)
		{
		case "Talk":
			value = ETalkItemType.Talk;
			return true;
		case "Option":
			value = ETalkItemType.Option;
			return true;
		case "CenterText":
			value = ETalkItemType.CenterText;
			return true;
		case "SystemOption":
			value = ETalkItemType.SystemOption;
			return true;
		case "QTE":
			value = ETalkItemType.QTE;
			return true;
		case "NoTextItem":
			value = ETalkItemType.NoTextItem;
			return true;
		case "PhoneMessage":
			value = ETalkItemType.PhoneMessage;
			return true;
		case "AvgTalk":
			value = ETalkItemType.AvgTalk;
			return true;
		case "AvgEnter":
			value = ETalkItemType.AvgEnter;
			return true;
		case "AvgExit":
			value = ETalkItemType.AvgExit;
			return true;
		case "AvgOption":
			value = ETalkItemType.AvgOption;
			return true;
		case "AvgNarration":
			value = ETalkItemType.AvgNarration;
			return true;
		case "AvgCenterText":
			value = ETalkItemType.AvgCenterText;
			return true;
		case "VisualNovelTalk":
			value = ETalkItemType.VisualNovelTalk;
			return true;
		case "VisualNovelNoTextItem":
			value = ETalkItemType.VisualNovelNoTextItem;
			return true;
		case "VisualNovelNarration":
			value = ETalkItemType.VisualNovelNarration;
			return true;
		case "VisualNovelOption":
			value = ETalkItemType.VisualNovelOption;
			return true;
		case "VisualNovelCenterText":
			value = ETalkItemType.VisualNovelCenterText;
			return true;
		default:
			value = ETalkItemType.Talk;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[18]
		{
			"Talk", "Option", "CenterText", "SystemOption", "QTE", "NoTextItem", "PhoneMessage", "AvgTalk", "AvgEnter", "AvgExit",
			"AvgOption", "AvgNarration", "AvgCenterText", "VisualNovelTalk", "VisualNovelNoTextItem", "VisualNovelNarration", "VisualNovelOption", "VisualNovelCenterText"
		};
	}

	public static ETalkItemType[] GetValues()
	{
		return new ETalkItemType[18]
		{
			ETalkItemType.Talk,
			ETalkItemType.Option,
			ETalkItemType.CenterText,
			ETalkItemType.SystemOption,
			ETalkItemType.QTE,
			ETalkItemType.NoTextItem,
			ETalkItemType.PhoneMessage,
			ETalkItemType.AvgTalk,
			ETalkItemType.AvgEnter,
			ETalkItemType.AvgExit,
			ETalkItemType.AvgOption,
			ETalkItemType.AvgNarration,
			ETalkItemType.AvgCenterText,
			ETalkItemType.VisualNovelTalk,
			ETalkItemType.VisualNovelNoTextItem,
			ETalkItemType.VisualNovelNarration,
			ETalkItemType.VisualNovelOption,
			ETalkItemType.VisualNovelCenterText
		};
	}

	public static string[] GetNames()
	{
		return new string[18]
		{
			"Talk", "Option", "CenterText", "SystemOption", "QTE", "NoTextItem", "PhoneMessage", "AvgTalk", "AvgEnter", "AvgExit",
			"AvgOption", "AvgNarration", "AvgCenterText", "VisualNovelTalk", "VisualNovelNoTextItem", "VisualNovelNarration", "VisualNovelOption", "VisualNovelCenterText"
		};
	}
}
