using System;

namespace Aki.TDConfigMgr.Quest;

public static class EFlagChallengeSystemVarTypeExtensions
{
	public static string ToEnumString(this EFlagChallengeSystemVarType value)
	{
		if (value == EFlagChallengeSystemVarType.IsCompleted)
		{
			return "IsCompleted";
		}
		return value.ToString();
	}

	public static EFlagChallengeSystemVarType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFlagChallengeSystemVarType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFlagChallengeSystemVarType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFlagChallengeSystemVarType.IsCompleted;
			return false;
		}
		if (name == "IsCompleted")
		{
			value = EFlagChallengeSystemVarType.IsCompleted;
			return true;
		}
		value = EFlagChallengeSystemVarType.IsCompleted;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "IsCompleted" };
	}

	public static EFlagChallengeSystemVarType[] GetValues()
	{
		return new EFlagChallengeSystemVarType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "IsCompleted" };
	}
}
