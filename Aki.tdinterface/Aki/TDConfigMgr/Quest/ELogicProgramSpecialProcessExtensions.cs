using System;

namespace Aki.TDConfigMgr.Quest;

public static class ELogicProgramSpecialProcessExtensions
{
	public static string ToEnumString(this ELogicProgramSpecialProcess value)
	{
		if (value == ELogicProgramSpecialProcess.DisableURO)
		{
			return "DisableURO";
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
			value = ELogicProgramSpecialProcess.DisableURO;
			return false;
		}
		if (name == "DisableURO")
		{
			value = ELogicProgramSpecialProcess.DisableURO;
			return true;
		}
		value = ELogicProgramSpecialProcess.DisableURO;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "DisableURO" };
	}

	public static ELogicProgramSpecialProcess[] GetValues()
	{
		return new ELogicProgramSpecialProcess[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "DisableURO" };
	}
}
