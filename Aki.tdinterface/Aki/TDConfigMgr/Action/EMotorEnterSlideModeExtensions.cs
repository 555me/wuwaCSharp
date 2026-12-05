using System;

namespace Aki.TDConfigMgr.Action;

public static class EMotorEnterSlideModeExtensions
{
	public static string ToEnumString(this EMotorEnterSlideMode value)
	{
		return value switch
		{
			EMotorEnterSlideMode.Jump => "Jump", 
			EMotorEnterSlideMode.Direct => "Direct", 
			_ => value.ToString(), 
		};
	}

	public static EMotorEnterSlideMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMotorEnterSlideMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMotorEnterSlideMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMotorEnterSlideMode.Jump;
			return false;
		}
		if (!(name == "Jump"))
		{
			if (name == "Direct")
			{
				value = EMotorEnterSlideMode.Direct;
				return true;
			}
			value = EMotorEnterSlideMode.Jump;
			return false;
		}
		value = EMotorEnterSlideMode.Jump;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Jump", "Direct" };
	}

	public static EMotorEnterSlideMode[] GetValues()
	{
		return new EMotorEnterSlideMode[2]
		{
			EMotorEnterSlideMode.Jump,
			EMotorEnterSlideMode.Direct
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Jump", "Direct" };
	}
}
