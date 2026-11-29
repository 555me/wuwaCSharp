using System;

namespace Aki.TDConfigMgr.Action;

public static class EPlayerInputConstraintTypeExtensions
{
	public static string ToEnumString(this EPlayerInputConstraintType value)
	{
		return value switch
		{
			EPlayerInputConstraintType.Left => "Left", 
			EPlayerInputConstraintType.Right => "Right", 
			_ => value.ToString(), 
		};
	}

	public static EPlayerInputConstraintType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayerInputConstraintType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayerInputConstraintType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayerInputConstraintType.Left;
			return false;
		}
		if (!(name == "Left"))
		{
			if (name == "Right")
			{
				value = EPlayerInputConstraintType.Right;
				return true;
			}
			value = EPlayerInputConstraintType.Left;
			return false;
		}
		value = EPlayerInputConstraintType.Left;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Left", "Right" };
	}

	public static EPlayerInputConstraintType[] GetValues()
	{
		return new EPlayerInputConstraintType[2]
		{
			EPlayerInputConstraintType.Left,
			EPlayerInputConstraintType.Right
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Left", "Right" };
	}
}
