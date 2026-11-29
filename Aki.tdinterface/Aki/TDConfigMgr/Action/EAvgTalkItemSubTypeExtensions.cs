using System;

namespace Aki.TDConfigMgr.Action;

public static class EAvgTalkItemSubTypeExtensions
{
	public static string ToEnumString(this EAvgTalkItemSubType value)
	{
		return value switch
		{
			EAvgTalkItemSubType.Dialog => "Dialog", 
			EAvgTalkItemSubType.Enter => "Enter", 
			EAvgTalkItemSubType.Exit => "Exit", 
			EAvgTalkItemSubType.Option => "Option", 
			EAvgTalkItemSubType.Narration => "Narration", 
			EAvgTalkItemSubType.CenterText => "CenterText", 
			_ => value.ToString(), 
		};
	}

	public static EAvgTalkItemSubType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAvgTalkItemSubType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAvgTalkItemSubType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAvgTalkItemSubType.Dialog;
			return false;
		}
		switch (name)
		{
		case "Dialog":
			value = EAvgTalkItemSubType.Dialog;
			return true;
		case "Enter":
			value = EAvgTalkItemSubType.Enter;
			return true;
		case "Exit":
			value = EAvgTalkItemSubType.Exit;
			return true;
		case "Option":
			value = EAvgTalkItemSubType.Option;
			return true;
		case "Narration":
			value = EAvgTalkItemSubType.Narration;
			return true;
		case "CenterText":
			value = EAvgTalkItemSubType.CenterText;
			return true;
		default:
			value = EAvgTalkItemSubType.Dialog;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "Dialog", "Enter", "Exit", "Option", "Narration", "CenterText" };
	}

	public static EAvgTalkItemSubType[] GetValues()
	{
		return new EAvgTalkItemSubType[6]
		{
			EAvgTalkItemSubType.Dialog,
			EAvgTalkItemSubType.Enter,
			EAvgTalkItemSubType.Exit,
			EAvgTalkItemSubType.Option,
			EAvgTalkItemSubType.Narration,
			EAvgTalkItemSubType.CenterText
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "Dialog", "Enter", "Exit", "Option", "Narration", "CenterText" };
	}
}
