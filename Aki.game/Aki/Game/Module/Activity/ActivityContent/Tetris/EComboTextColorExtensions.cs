using System;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public static class EComboTextColorExtensions
{
	public static string ToEnumString(this EComboTextColor value)
	{
		return value switch
		{
			EComboTextColor.Good => "03DD5A", 
			EComboTextColor.Great => "D200FF", 
			EComboTextColor.Excellent => "FF3000", 
			EComboTextColor.Unbelievable => "FFA800", 
			EComboTextColor.Combo => "00BBFA", 
			EComboTextColor.Default => "FFFFFF", 
			_ => value.ToString(), 
		};
	}

	public static EComboTextColor FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EComboTextColor 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EComboTextColor value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EComboTextColor.Good;
			return false;
		}
		switch (name)
		{
		case "03DD5A":
			value = EComboTextColor.Good;
			return true;
		case "D200FF":
			value = EComboTextColor.Great;
			return true;
		case "FF3000":
			value = EComboTextColor.Excellent;
			return true;
		case "FFA800":
			value = EComboTextColor.Unbelievable;
			return true;
		case "00BBFA":
			value = EComboTextColor.Combo;
			return true;
		case "FFFFFF":
			value = EComboTextColor.Default;
			return true;
		default:
			value = EComboTextColor.Good;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "03DD5A", "D200FF", "FF3000", "FFA800", "00BBFA", "FFFFFF" };
	}

	public static EComboTextColor[] GetValues()
	{
		return new EComboTextColor[6]
		{
			EComboTextColor.Good,
			EComboTextColor.Great,
			EComboTextColor.Excellent,
			EComboTextColor.Unbelievable,
			EComboTextColor.Combo,
			EComboTextColor.Default
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "Good", "Great", "Excellent", "Unbelievable", "Combo", "Default" };
	}
}
