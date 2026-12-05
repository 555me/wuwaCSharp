using System;

namespace Aki.TDConfigMgr.Action;

public static class EAssistCharacterMoveTypeExtensions
{
	public static string ToEnumString(this EAssistCharacterMoveType value)
	{
		return value switch
		{
			EAssistCharacterMoveType.Navigation => "Navigation", 
			EAssistCharacterMoveType.Spline => "Spline", 
			_ => value.ToString(), 
		};
	}

	public static EAssistCharacterMoveType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAssistCharacterMoveType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAssistCharacterMoveType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAssistCharacterMoveType.Navigation;
			return false;
		}
		if (!(name == "Navigation"))
		{
			if (name == "Spline")
			{
				value = EAssistCharacterMoveType.Spline;
				return true;
			}
			value = EAssistCharacterMoveType.Navigation;
			return false;
		}
		value = EAssistCharacterMoveType.Navigation;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Navigation", "Spline" };
	}

	public static EAssistCharacterMoveType[] GetValues()
	{
		return new EAssistCharacterMoveType[2]
		{
			EAssistCharacterMoveType.Navigation,
			EAssistCharacterMoveType.Spline
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Navigation", "Spline" };
	}
}
