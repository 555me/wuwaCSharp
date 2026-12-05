using System;

namespace Aki.TDConfigMgr.Action;

public static class EMotorParkourPhaseExtensions
{
	public static string ToEnumString(this EMotorParkourPhase value)
	{
		return value switch
		{
			EMotorParkourPhase.Start => "Start", 
			EMotorParkourPhase.Finish => "Finish", 
			EMotorParkourPhase.Failed => "Failed", 
			_ => value.ToString(), 
		};
	}

	public static EMotorParkourPhase FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMotorParkourPhase 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMotorParkourPhase value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMotorParkourPhase.Start;
			return false;
		}
		switch (name)
		{
		case "Start":
			value = EMotorParkourPhase.Start;
			return true;
		case "Finish":
			value = EMotorParkourPhase.Finish;
			return true;
		case "Failed":
			value = EMotorParkourPhase.Failed;
			return true;
		default:
			value = EMotorParkourPhase.Start;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Start", "Finish", "Failed" };
	}

	public static EMotorParkourPhase[] GetValues()
	{
		return new EMotorParkourPhase[3]
		{
			EMotorParkourPhase.Start,
			EMotorParkourPhase.Finish,
			EMotorParkourPhase.Failed
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Start", "Finish", "Failed" };
	}
}
