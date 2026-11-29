using System;

namespace Aki.TDConfigMgr.Action;

public static class EInteractPointInteractionTypeExtensions
{
	public static string ToEnumString(this EInteractPointInteractionType value)
	{
		if (value == EInteractPointInteractionType.Drag)
		{
			return "Drag";
		}
		return value.ToString();
	}

	public static EInteractPointInteractionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInteractPointInteractionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInteractPointInteractionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInteractPointInteractionType.Drag;
			return false;
		}
		if (name == "Drag")
		{
			value = EInteractPointInteractionType.Drag;
			return true;
		}
		value = EInteractPointInteractionType.Drag;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Drag" };
	}

	public static EInteractPointInteractionType[] GetValues()
	{
		return new EInteractPointInteractionType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Drag" };
	}
}
