using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETetrisDirectionExtensions
{
	public static string ToEnumString(this ETetrisDirection value)
	{
		return value switch
		{
			ETetrisDirection.UpDown => "UpDown", 
			ETetrisDirection.RightLeft => "RightLeft", 
			_ => value.ToString(), 
		};
	}

	public static ETetrisDirection FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETetrisDirection 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETetrisDirection value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETetrisDirection.UpDown;
			return false;
		}
		if (!(name == "UpDown"))
		{
			if (name == "RightLeft")
			{
				value = ETetrisDirection.RightLeft;
				return true;
			}
			value = ETetrisDirection.UpDown;
			return false;
		}
		value = ETetrisDirection.UpDown;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "UpDown", "RightLeft" };
	}

	public static ETetrisDirection[] GetValues()
	{
		return new ETetrisDirection[2]
		{
			ETetrisDirection.UpDown,
			ETetrisDirection.RightLeft
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "UpDown", "RightLeft" };
	}
}
