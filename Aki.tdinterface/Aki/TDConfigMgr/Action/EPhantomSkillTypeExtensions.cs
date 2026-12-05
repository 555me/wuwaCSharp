using System;

namespace Aki.TDConfigMgr.Action;

public static class EPhantomSkillTypeExtensions
{
	public static string ToEnumString(this EPhantomSkillType value)
	{
		return value switch
		{
			EPhantomSkillType.ChallengeSuccess => "幻象.声骸角色.通用.成功表现", 
			EPhantomSkillType.ChallengeFailed => "幻象.声骸角色.通用.失败表现", 
			_ => value.ToString(), 
		};
	}

	public static EPhantomSkillType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPhantomSkillType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPhantomSkillType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPhantomSkillType.ChallengeSuccess;
			return false;
		}
		if (!(name == "幻象.声骸角色.通用.成功表现"))
		{
			if (name == "幻象.声骸角色.通用.失败表现")
			{
				value = EPhantomSkillType.ChallengeFailed;
				return true;
			}
			value = EPhantomSkillType.ChallengeSuccess;
			return false;
		}
		value = EPhantomSkillType.ChallengeSuccess;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "幻象.声骸角色.通用.成功表现", "幻象.声骸角色.通用.失败表现" };
	}

	public static EPhantomSkillType[] GetValues()
	{
		return new EPhantomSkillType[2]
		{
			EPhantomSkillType.ChallengeSuccess,
			EPhantomSkillType.ChallengeFailed
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ChallengeSuccess", "ChallengeFailed" };
	}
}
