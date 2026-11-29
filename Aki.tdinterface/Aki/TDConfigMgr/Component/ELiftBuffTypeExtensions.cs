using System;

namespace Aki.TDConfigMgr.Component;

public static class ELiftBuffTypeExtensions
{
	public static string ToEnumString(this ELiftBuffType value)
	{
		return value switch
		{
			ELiftBuffType.DefaultLiftBuff => "DefaultLiftBuff", 
			ELiftBuffType.AllowJumpDash => "AllowJumpDash", 
			_ => value.ToString(), 
		};
	}

	public static ELiftBuffType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELiftBuffType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELiftBuffType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELiftBuffType.DefaultLiftBuff;
			return false;
		}
		if (!(name == "DefaultLiftBuff"))
		{
			if (name == "AllowJumpDash")
			{
				value = ELiftBuffType.AllowJumpDash;
				return true;
			}
			value = ELiftBuffType.DefaultLiftBuff;
			return false;
		}
		value = ELiftBuffType.DefaultLiftBuff;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "DefaultLiftBuff", "AllowJumpDash" };
	}

	public static ELiftBuffType[] GetValues()
	{
		return new ELiftBuffType[2]
		{
			ELiftBuffType.DefaultLiftBuff,
			ELiftBuffType.AllowJumpDash
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "DefaultLiftBuff", "AllowJumpDash" };
	}
}
