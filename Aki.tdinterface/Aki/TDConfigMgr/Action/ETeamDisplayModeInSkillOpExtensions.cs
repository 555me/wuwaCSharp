using System;

namespace Aki.TDConfigMgr.Action;

public static class ETeamDisplayModeInSkillOpExtensions
{
	public static string ToEnumString(this ETeamDisplayModeInSkillOp value)
	{
		return value switch
		{
			ETeamDisplayModeInSkillOp.Normal => "Normal", 
			ETeamDisplayModeInSkillOp.Lock => "Lock", 
			_ => value.ToString(), 
		};
	}

	public static ETeamDisplayModeInSkillOp FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETeamDisplayModeInSkillOp 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETeamDisplayModeInSkillOp value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETeamDisplayModeInSkillOp.Normal;
			return false;
		}
		if (!(name == "Normal"))
		{
			if (name == "Lock")
			{
				value = ETeamDisplayModeInSkillOp.Lock;
				return true;
			}
			value = ETeamDisplayModeInSkillOp.Normal;
			return false;
		}
		value = ETeamDisplayModeInSkillOp.Normal;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Normal", "Lock" };
	}

	public static ETeamDisplayModeInSkillOp[] GetValues()
	{
		return new ETeamDisplayModeInSkillOp[2]
		{
			ETeamDisplayModeInSkillOp.Normal,
			ETeamDisplayModeInSkillOp.Lock
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Normal", "Lock" };
	}
}
