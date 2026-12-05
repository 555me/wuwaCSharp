using System;

namespace Aki.TDConfigMgr.Component;

public static class ENoiseRemovalColorExtensions
{
	public static string ToEnumString(this ENoiseRemovalColor value)
	{
		return value switch
		{
			ENoiseRemovalColor.Red => "Red", 
			ENoiseRemovalColor.Blue => "Blue", 
			ENoiseRemovalColor.Green => "Green", 
			ENoiseRemovalColor.Black => "Black", 
			ENoiseRemovalColor.Purple => "Purple", 
			ENoiseRemovalColor.Core => "Core", 
			_ => value.ToString(), 
		};
	}

	public static ENoiseRemovalColor FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENoiseRemovalColor 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENoiseRemovalColor value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENoiseRemovalColor.Red;
			return false;
		}
		switch (name)
		{
		case "Red":
			value = ENoiseRemovalColor.Red;
			return true;
		case "Blue":
			value = ENoiseRemovalColor.Blue;
			return true;
		case "Green":
			value = ENoiseRemovalColor.Green;
			return true;
		case "Black":
			value = ENoiseRemovalColor.Black;
			return true;
		case "Purple":
			value = ENoiseRemovalColor.Purple;
			return true;
		case "Core":
			value = ENoiseRemovalColor.Core;
			return true;
		default:
			value = ENoiseRemovalColor.Red;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "Red", "Blue", "Green", "Black", "Purple", "Core" };
	}

	public static ENoiseRemovalColor[] GetValues()
	{
		return new ENoiseRemovalColor[6]
		{
			ENoiseRemovalColor.Red,
			ENoiseRemovalColor.Blue,
			ENoiseRemovalColor.Green,
			ENoiseRemovalColor.Black,
			ENoiseRemovalColor.Purple,
			ENoiseRemovalColor.Core
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "Red", "Blue", "Green", "Black", "Purple", "Core" };
	}
}
