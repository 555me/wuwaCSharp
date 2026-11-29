using System;

namespace Aki.TDConfigMgr.Action;

public static class EResetEntityTypeExtensions
{
	public static string ToEnumString(this EResetEntityType value)
	{
		return value switch
		{
			EResetEntityType.TeleControl => "TeleControl", 
			EResetEntityType.JigsawItem => "JigsawItem", 
			_ => value.ToString(), 
		};
	}

	public static EResetEntityType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EResetEntityType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EResetEntityType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EResetEntityType.TeleControl;
			return false;
		}
		if (!(name == "TeleControl"))
		{
			if (name == "JigsawItem")
			{
				value = EResetEntityType.JigsawItem;
				return true;
			}
			value = EResetEntityType.TeleControl;
			return false;
		}
		value = EResetEntityType.TeleControl;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "TeleControl", "JigsawItem" };
	}

	public static EResetEntityType[] GetValues()
	{
		return new EResetEntityType[2]
		{
			EResetEntityType.TeleControl,
			EResetEntityType.JigsawItem
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "TeleControl", "JigsawItem" };
	}
}
