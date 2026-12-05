using System;

namespace Aki.TDConfigMgr.Action;

public static class EClientModifyTargetTypeExtensions
{
	public static string ToEnumString(this EClientModifyTargetType value)
	{
		return value switch
		{
			EClientModifyTargetType.Self => "Self", 
			EClientModifyTargetType.Player => "Player", 
			_ => value.ToString(), 
		};
	}

	public static EClientModifyTargetType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EClientModifyTargetType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EClientModifyTargetType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EClientModifyTargetType.Self;
			return false;
		}
		if (!(name == "Self"))
		{
			if (name == "Player")
			{
				value = EClientModifyTargetType.Player;
				return true;
			}
			value = EClientModifyTargetType.Self;
			return false;
		}
		value = EClientModifyTargetType.Self;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Self", "Player" };
	}

	public static EClientModifyTargetType[] GetValues()
	{
		return new EClientModifyTargetType[2]
		{
			EClientModifyTargetType.Self,
			EClientModifyTargetType.Player
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Self", "Player" };
	}
}
