using System;

namespace Aki.TDConfigMgr.Action;

public static class EMp4GamepadShakeCurveExtensions
{
	public static string ToEnumString(this EMp4GamepadShakeCurve value)
	{
		return value switch
		{
			EMp4GamepadShakeCurve.Linear => "Linear", 
			EMp4GamepadShakeCurve.InSine => "Insine", 
			EMp4GamepadShakeCurve.OutSine => "Outsine", 
			_ => value.ToString(), 
		};
	}

	public static EMp4GamepadShakeCurve FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMp4GamepadShakeCurve 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMp4GamepadShakeCurve value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMp4GamepadShakeCurve.Linear;
			return false;
		}
		switch (name)
		{
		case "Linear":
			value = EMp4GamepadShakeCurve.Linear;
			return true;
		case "Insine":
			value = EMp4GamepadShakeCurve.InSine;
			return true;
		case "Outsine":
			value = EMp4GamepadShakeCurve.OutSine;
			return true;
		default:
			value = EMp4GamepadShakeCurve.Linear;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Linear", "Insine", "Outsine" };
	}

	public static EMp4GamepadShakeCurve[] GetValues()
	{
		return new EMp4GamepadShakeCurve[3]
		{
			EMp4GamepadShakeCurve.Linear,
			EMp4GamepadShakeCurve.InSine,
			EMp4GamepadShakeCurve.OutSine
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Linear", "InSine", "OutSine" };
	}
}
