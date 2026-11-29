using System;

namespace Aki.TDConfigMgr.Component;

public static class EWuWaGoGridRotationTypeExtensions
{
	public static string ToEnumString(this EWuWaGoGridRotationType value)
	{
		return value switch
		{
			EWuWaGoGridRotationType.Front => "Front", 
			EWuWaGoGridRotationType.Right => "Right", 
			EWuWaGoGridRotationType.Left => "Left", 
			EWuWaGoGridRotationType.Behind => "Behind", 
			_ => value.ToString(), 
		};
	}

	public static EWuWaGoGridRotationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EWuWaGoGridRotationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EWuWaGoGridRotationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EWuWaGoGridRotationType.Front;
			return false;
		}
		switch (name)
		{
		case "Front":
			value = EWuWaGoGridRotationType.Front;
			return true;
		case "Right":
			value = EWuWaGoGridRotationType.Right;
			return true;
		case "Left":
			value = EWuWaGoGridRotationType.Left;
			return true;
		case "Behind":
			value = EWuWaGoGridRotationType.Behind;
			return true;
		default:
			value = EWuWaGoGridRotationType.Front;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Front", "Right", "Left", "Behind" };
	}

	public static EWuWaGoGridRotationType[] GetValues()
	{
		return new EWuWaGoGridRotationType[4]
		{
			EWuWaGoGridRotationType.Front,
			EWuWaGoGridRotationType.Right,
			EWuWaGoGridRotationType.Left,
			EWuWaGoGridRotationType.Behind
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Front", "Right", "Left", "Behind" };
	}
}
