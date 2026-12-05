using System;

namespace Aki.TDConfigMgr.Quest;

public static class EUseSkillCheckTypeExtensions
{
	public static string ToEnumString(this EUseSkillCheckType value)
	{
		return value switch
		{
			EUseSkillCheckType.CheckSkillGenre => "CheckBySkillGenre", 
			EUseSkillCheckType.CheckSkillId => "CheckBySkillId", 
			EUseSkillCheckType.CheckVisionSummonId => "CheckVisionSummonId", 
			EUseSkillCheckType.CheckVisionShowId => "CheckVisionShowId", 
			EUseSkillCheckType.CheckFollowShooterSkillId => "CheckFollowShooterSkillId", 
			_ => value.ToString(), 
		};
	}

	public static EUseSkillCheckType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EUseSkillCheckType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EUseSkillCheckType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EUseSkillCheckType.CheckSkillGenre;
			return false;
		}
		switch (name)
		{
		case "CheckBySkillGenre":
			value = EUseSkillCheckType.CheckSkillGenre;
			return true;
		case "CheckBySkillId":
			value = EUseSkillCheckType.CheckSkillId;
			return true;
		case "CheckVisionSummonId":
			value = EUseSkillCheckType.CheckVisionSummonId;
			return true;
		case "CheckVisionShowId":
			value = EUseSkillCheckType.CheckVisionShowId;
			return true;
		case "CheckFollowShooterSkillId":
			value = EUseSkillCheckType.CheckFollowShooterSkillId;
			return true;
		default:
			value = EUseSkillCheckType.CheckSkillGenre;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "CheckBySkillGenre", "CheckBySkillId", "CheckVisionSummonId", "CheckVisionShowId", "CheckFollowShooterSkillId" };
	}

	public static EUseSkillCheckType[] GetValues()
	{
		return new EUseSkillCheckType[5]
		{
			EUseSkillCheckType.CheckSkillGenre,
			EUseSkillCheckType.CheckSkillId,
			EUseSkillCheckType.CheckVisionSummonId,
			EUseSkillCheckType.CheckVisionShowId,
			EUseSkillCheckType.CheckFollowShooterSkillId
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "CheckSkillGenre", "CheckSkillId", "CheckVisionSummonId", "CheckVisionShowId", "CheckFollowShooterSkillId" };
	}
}
