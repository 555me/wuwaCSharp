using System;

namespace Aki.TDConfigMgr.Quest;

public static class EPlayerButtonTypeExtensions
{
	public static string ToEnumString(this EPlayerButtonType value)
	{
		return value switch
		{
			EPlayerButtonType.ChallengeAgain => "ChallengeAgain", 
			EPlayerButtonType.ExitChallenge => "ExitChallenge", 
			_ => value.ToString(), 
		};
	}

	public static EPlayerButtonType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayerButtonType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayerButtonType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayerButtonType.ChallengeAgain;
			return false;
		}
		if (!(name == "ChallengeAgain"))
		{
			if (name == "ExitChallenge")
			{
				value = EPlayerButtonType.ExitChallenge;
				return true;
			}
			value = EPlayerButtonType.ChallengeAgain;
			return false;
		}
		value = EPlayerButtonType.ChallengeAgain;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ChallengeAgain", "ExitChallenge" };
	}

	public static EPlayerButtonType[] GetValues()
	{
		return new EPlayerButtonType[2]
		{
			EPlayerButtonType.ChallengeAgain,
			EPlayerButtonType.ExitChallenge
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ChallengeAgain", "ExitChallenge" };
	}
}
