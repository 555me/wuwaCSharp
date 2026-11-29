using System;

namespace Aki.TDConfigMgr.Action;

public static class ELogicProgramSpecialProcessExtensions
{
	public static string ToEnumString(this ELogicProgramSpecialProcess value)
	{
		if (value == ELogicProgramSpecialProcess.ChangeTeamOptimization)
		{
			return "ChangeTeamOptimization";
		}
		return value.ToString();
	}

	public static ELogicProgramSpecialProcess FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELogicProgramSpecialProcess 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELogicProgramSpecialProcess value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELogicProgramSpecialProcess.ChangeTeamOptimization;
			return false;
		}
		if (name == "ChangeTeamOptimization")
		{
			value = ELogicProgramSpecialProcess.ChangeTeamOptimization;
			return true;
		}
		value = ELogicProgramSpecialProcess.ChangeTeamOptimization;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "ChangeTeamOptimization" };
	}

	public static ELogicProgramSpecialProcess[] GetValues()
	{
		return new ELogicProgramSpecialProcess[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "ChangeTeamOptimization" };
	}
}
