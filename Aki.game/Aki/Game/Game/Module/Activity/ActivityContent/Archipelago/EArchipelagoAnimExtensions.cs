using System;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public static class EArchipelagoAnimExtensions
{
	public static string ToEnumString(this EArchipelagoAnim value)
	{
		return value switch
		{
			EArchipelagoAnim.AniOpen => "AniOpen", 
			EArchipelagoAnim.AniClose => "AniClose", 
			_ => value.ToString(), 
		};
	}

	public static EArchipelagoAnim FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EArchipelagoAnim 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EArchipelagoAnim value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EArchipelagoAnim.AniOpen;
			return false;
		}
		if (!(name == "AniOpen"))
		{
			if (name == "AniClose")
			{
				value = EArchipelagoAnim.AniClose;
				return true;
			}
			value = EArchipelagoAnim.AniOpen;
			return false;
		}
		value = EArchipelagoAnim.AniOpen;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "AniOpen", "AniClose" };
	}

	public static EArchipelagoAnim[] GetValues()
	{
		return new EArchipelagoAnim[2]
		{
			EArchipelagoAnim.AniOpen,
			EArchipelagoAnim.AniClose
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "AniOpen", "AniClose" };
	}
}
