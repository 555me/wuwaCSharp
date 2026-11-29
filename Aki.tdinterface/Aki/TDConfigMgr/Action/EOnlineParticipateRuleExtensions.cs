using System;

namespace Aki.TDConfigMgr.Action;

public static class EOnlineParticipateRuleExtensions
{
	public static string ToEnumString(this EOnlineParticipateRule value)
	{
		return value switch
		{
			EOnlineParticipateRule.AnyPlayer => "AnyPlayer", 
			EOnlineParticipateRule.AllPlayers => "AllPlayers", 
			_ => value.ToString(), 
		};
	}

	public static EOnlineParticipateRule FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EOnlineParticipateRule 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EOnlineParticipateRule value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EOnlineParticipateRule.AnyPlayer;
			return false;
		}
		if (!(name == "AnyPlayer"))
		{
			if (name == "AllPlayers")
			{
				value = EOnlineParticipateRule.AllPlayers;
				return true;
			}
			value = EOnlineParticipateRule.AnyPlayer;
			return false;
		}
		value = EOnlineParticipateRule.AnyPlayer;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "AnyPlayer", "AllPlayers" };
	}

	public static EOnlineParticipateRule[] GetValues()
	{
		return new EOnlineParticipateRule[2]
		{
			EOnlineParticipateRule.AnyPlayer,
			EOnlineParticipateRule.AllPlayers
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "AnyPlayer", "AllPlayers" };
	}
}
