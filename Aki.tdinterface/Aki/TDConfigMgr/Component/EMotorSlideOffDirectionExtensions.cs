using System;

namespace Aki.TDConfigMgr.Component;

public static class EMotorSlideOffDirectionExtensions
{
	public static string ToEnumString(this EMotorSlideOffDirection value)
	{
		return value switch
		{
			EMotorSlideOffDirection.Left => "Left", 
			EMotorSlideOffDirection.Right => "Right", 
			_ => value.ToString(), 
		};
	}

	public static EMotorSlideOffDirection FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMotorSlideOffDirection 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMotorSlideOffDirection value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMotorSlideOffDirection.Left;
			return false;
		}
		if (!(name == "Left"))
		{
			if (name == "Right")
			{
				value = EMotorSlideOffDirection.Right;
				return true;
			}
			value = EMotorSlideOffDirection.Left;
			return false;
		}
		value = EMotorSlideOffDirection.Left;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Left", "Right" };
	}

	public static EMotorSlideOffDirection[] GetValues()
	{
		return new EMotorSlideOffDirection[2]
		{
			EMotorSlideOffDirection.Left,
			EMotorSlideOffDirection.Right
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Left", "Right" };
	}
}
