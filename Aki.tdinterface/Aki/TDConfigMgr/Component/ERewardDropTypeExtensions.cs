using System;

namespace Aki.TDConfigMgr.Component;

public static class ERewardDropTypeExtensions
{
	public static string ToEnumString(this ERewardDropType value)
	{
		return value switch
		{
			ERewardDropType.Death => "Death", 
			ERewardDropType.HostInteract => "HostInteract", 
			_ => value.ToString(), 
		};
	}

	public static ERewardDropType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERewardDropType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERewardDropType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERewardDropType.Death;
			return false;
		}
		if (!(name == "Death"))
		{
			if (name == "HostInteract")
			{
				value = ERewardDropType.HostInteract;
				return true;
			}
			value = ERewardDropType.Death;
			return false;
		}
		value = ERewardDropType.Death;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Death", "HostInteract" };
	}

	public static ERewardDropType[] GetValues()
	{
		return new ERewardDropType[2]
		{
			ERewardDropType.Death,
			ERewardDropType.HostInteract
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Death", "HostInteract" };
	}
}
