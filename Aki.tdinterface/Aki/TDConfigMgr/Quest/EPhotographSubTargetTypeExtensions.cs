using System;

namespace Aki.TDConfigMgr.Quest;

public static class EPhotographSubTargetTypeExtensions
{
	public static string ToEnumString(this EPhotographSubTargetType value)
	{
		return value switch
		{
			EPhotographSubTargetType.SpecificRole => "SpecificRole", 
			EPhotographSubTargetType.AnyRole => "AnyRole", 
			_ => value.ToString(), 
		};
	}

	public static EPhotographSubTargetType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPhotographSubTargetType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPhotographSubTargetType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPhotographSubTargetType.SpecificRole;
			return false;
		}
		if (!(name == "SpecificRole"))
		{
			if (name == "AnyRole")
			{
				value = EPhotographSubTargetType.AnyRole;
				return true;
			}
			value = EPhotographSubTargetType.SpecificRole;
			return false;
		}
		value = EPhotographSubTargetType.SpecificRole;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "SpecificRole", "AnyRole" };
	}

	public static EPhotographSubTargetType[] GetValues()
	{
		return new EPhotographSubTargetType[2]
		{
			EPhotographSubTargetType.SpecificRole,
			EPhotographSubTargetType.AnyRole
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "SpecificRole", "AnyRole" };
	}
}
