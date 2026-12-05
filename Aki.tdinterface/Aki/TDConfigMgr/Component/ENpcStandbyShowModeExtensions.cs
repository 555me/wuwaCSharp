using System;

namespace Aki.TDConfigMgr.Component;

public static class ENpcStandbyShowModeExtensions
{
	public static string ToEnumString(this ENpcStandbyShowMode value)
	{
		return value switch
		{
			ENpcStandbyShowMode.Finite => "Finite", 
			ENpcStandbyShowMode.Loop => "Loop", 
			ENpcStandbyShowMode.Sit => "Sit", 
			_ => value.ToString(), 
		};
	}

	public static ENpcStandbyShowMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENpcStandbyShowMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENpcStandbyShowMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENpcStandbyShowMode.Finite;
			return false;
		}
		switch (name)
		{
		case "Finite":
			value = ENpcStandbyShowMode.Finite;
			return true;
		case "Loop":
			value = ENpcStandbyShowMode.Loop;
			return true;
		case "Sit":
			value = ENpcStandbyShowMode.Sit;
			return true;
		default:
			value = ENpcStandbyShowMode.Finite;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Finite", "Loop", "Sit" };
	}

	public static ENpcStandbyShowMode[] GetValues()
	{
		return new ENpcStandbyShowMode[3]
		{
			ENpcStandbyShowMode.Finite,
			ENpcStandbyShowMode.Loop,
			ENpcStandbyShowMode.Sit
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Finite", "Loop", "Sit" };
	}
}
