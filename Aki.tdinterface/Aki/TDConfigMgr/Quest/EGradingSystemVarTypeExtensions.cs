using System;

namespace Aki.TDConfigMgr.Quest;

public static class EGradingSystemVarTypeExtensions
{
	public static string ToEnumString(this EGradingSystemVarType value)
	{
		return value switch
		{
			EGradingSystemVarType.Score => "Score", 
			EGradingSystemVarType.Grade => "Grade", 
			EGradingSystemVarType.Wave => "Wave", 
			EGradingSystemVarType.CustomVar => "CustomVar", 
			_ => value.ToString(), 
		};
	}

	public static EGradingSystemVarType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGradingSystemVarType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGradingSystemVarType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGradingSystemVarType.Score;
			return false;
		}
		switch (name)
		{
		case "Score":
			value = EGradingSystemVarType.Score;
			return true;
		case "Grade":
			value = EGradingSystemVarType.Grade;
			return true;
		case "Wave":
			value = EGradingSystemVarType.Wave;
			return true;
		case "CustomVar":
			value = EGradingSystemVarType.CustomVar;
			return true;
		default:
			value = EGradingSystemVarType.Score;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Score", "Grade", "Wave", "CustomVar" };
	}

	public static EGradingSystemVarType[] GetValues()
	{
		return new EGradingSystemVarType[4]
		{
			EGradingSystemVarType.Score,
			EGradingSystemVarType.Grade,
			EGradingSystemVarType.Wave,
			EGradingSystemVarType.CustomVar
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Score", "Grade", "Wave", "CustomVar" };
	}
}
