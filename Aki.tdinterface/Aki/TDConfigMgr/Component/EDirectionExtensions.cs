using System;

namespace Aki.TDConfigMgr.Component;

public static class EDirectionExtensions
{
	public static string ToEnumString(this EDirection value)
	{
		return value switch
		{
			EDirection.Right => "Right", 
			EDirection.Left => "Left", 
			_ => value.ToString(), 
		};
	}

	public static EDirection FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDirection 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDirection value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDirection.Right;
			return false;
		}
		if (!(name == "Right"))
		{
			if (name == "Left")
			{
				value = EDirection.Left;
				return true;
			}
			value = EDirection.Right;
			return false;
		}
		value = EDirection.Right;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Right", "Left" };
	}

	public static EDirection[] GetValues()
	{
		return new EDirection[2]
		{
			EDirection.Right,
			EDirection.Left
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Right", "Left" };
	}
}
