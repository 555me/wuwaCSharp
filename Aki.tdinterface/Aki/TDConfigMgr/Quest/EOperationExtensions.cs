using System;

namespace Aki.TDConfigMgr.Quest;

public static class EOperationExtensions
{
	public static string ToEnumString(this EOperation value)
	{
		return value switch
		{
			EOperation.DisableHLOD => "DisableHLOD", 
			EOperation.AssignLoadingBackground => "AssignLoadingBackground", 
			_ => value.ToString(), 
		};
	}

	public static EOperation FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EOperation 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EOperation value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EOperation.DisableHLOD;
			return false;
		}
		if (!(name == "DisableHLOD"))
		{
			if (name == "AssignLoadingBackground")
			{
				value = EOperation.AssignLoadingBackground;
				return true;
			}
			value = EOperation.DisableHLOD;
			return false;
		}
		value = EOperation.DisableHLOD;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "DisableHLOD", "AssignLoadingBackground" };
	}

	public static EOperation[] GetValues()
	{
		return new EOperation[2]
		{
			EOperation.DisableHLOD,
			EOperation.AssignLoadingBackground
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "DisableHLOD", "AssignLoadingBackground" };
	}
}
