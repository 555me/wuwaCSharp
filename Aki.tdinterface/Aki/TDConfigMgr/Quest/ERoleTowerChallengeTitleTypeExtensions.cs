using System;

namespace Aki.TDConfigMgr.Quest;

public static class ERoleTowerChallengeTitleTypeExtensions
{
	public static string ToEnumString(this ERoleTowerChallengeTitleType value)
	{
		return value switch
		{
			ERoleTowerChallengeTitleType.KillProgress => "KillProgress", 
			ERoleTowerChallengeTitleType.PhantomExp => "PhantomExp", 
			ERoleTowerChallengeTitleType.CurrentFloor => "CurrentFloor", 
			_ => value.ToString(), 
		};
	}

	public static ERoleTowerChallengeTitleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERoleTowerChallengeTitleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERoleTowerChallengeTitleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERoleTowerChallengeTitleType.KillProgress;
			return false;
		}
		switch (name)
		{
		case "KillProgress":
			value = ERoleTowerChallengeTitleType.KillProgress;
			return true;
		case "PhantomExp":
			value = ERoleTowerChallengeTitleType.PhantomExp;
			return true;
		case "CurrentFloor":
			value = ERoleTowerChallengeTitleType.CurrentFloor;
			return true;
		default:
			value = ERoleTowerChallengeTitleType.KillProgress;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "KillProgress", "PhantomExp", "CurrentFloor" };
	}

	public static ERoleTowerChallengeTitleType[] GetValues()
	{
		return new ERoleTowerChallengeTitleType[3]
		{
			ERoleTowerChallengeTitleType.KillProgress,
			ERoleTowerChallengeTitleType.PhantomExp,
			ERoleTowerChallengeTitleType.CurrentFloor
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "KillProgress", "PhantomExp", "CurrentFloor" };
	}
}
