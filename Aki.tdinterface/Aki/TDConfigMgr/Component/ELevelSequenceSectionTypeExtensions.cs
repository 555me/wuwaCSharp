using System;

namespace Aki.TDConfigMgr.Component;

public static class ELevelSequenceSectionTypeExtensions
{
	public static string ToEnumString(this ELevelSequenceSectionType value)
	{
		return value switch
		{
			ELevelSequenceSectionType.Mark => "Mark", 
			ELevelSequenceSectionType.EventMark => "EventMark", 
			_ => value.ToString(), 
		};
	}

	public static ELevelSequenceSectionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELevelSequenceSectionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELevelSequenceSectionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELevelSequenceSectionType.Mark;
			return false;
		}
		if (!(name == "Mark"))
		{
			if (name == "EventMark")
			{
				value = ELevelSequenceSectionType.EventMark;
				return true;
			}
			value = ELevelSequenceSectionType.Mark;
			return false;
		}
		value = ELevelSequenceSectionType.Mark;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Mark", "EventMark" };
	}

	public static ELevelSequenceSectionType[] GetValues()
	{
		return new ELevelSequenceSectionType[2]
		{
			ELevelSequenceSectionType.Mark,
			ELevelSequenceSectionType.EventMark
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Mark", "EventMark" };
	}
}
