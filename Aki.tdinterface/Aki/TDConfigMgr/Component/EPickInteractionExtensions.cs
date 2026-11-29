using System;

namespace Aki.TDConfigMgr.Component;

public static class EPickInteractionExtensions
{
	public static string ToEnumString(this EPickInteraction value)
	{
		if (value == EPickInteraction.ChessmanInteract)
		{
			return "ChessmanInteract";
		}
		return value.ToString();
	}

	public static EPickInteraction FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPickInteraction 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPickInteraction value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPickInteraction.ChessmanInteract;
			return false;
		}
		if (name == "ChessmanInteract")
		{
			value = EPickInteraction.ChessmanInteract;
			return true;
		}
		value = EPickInteraction.ChessmanInteract;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "ChessmanInteract" };
	}

	public static EPickInteraction[] GetValues()
	{
		return new EPickInteraction[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "ChessmanInteract" };
	}
}
