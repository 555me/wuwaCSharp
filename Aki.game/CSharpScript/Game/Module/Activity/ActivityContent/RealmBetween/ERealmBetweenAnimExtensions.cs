using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public static class ERealmBetweenAnimExtensions
{
	public static string ToEnumString(this ERealmBetweenAnim value)
	{
		return value switch
		{
			ERealmBetweenAnim.AniOpen => "AniOpen", 
			ERealmBetweenAnim.AniClose => "AniClose", 
			_ => value.ToString(), 
		};
	}

	public static ERealmBetweenAnim FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERealmBetweenAnim 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERealmBetweenAnim value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERealmBetweenAnim.AniOpen;
			return false;
		}
		if (!(name == "AniOpen"))
		{
			if (name == "AniClose")
			{
				value = ERealmBetweenAnim.AniClose;
				return true;
			}
			value = ERealmBetweenAnim.AniOpen;
			return false;
		}
		value = ERealmBetweenAnim.AniOpen;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "AniOpen", "AniClose" };
	}

	public static ERealmBetweenAnim[] GetValues()
	{
		return new ERealmBetweenAnim[2]
		{
			ERealmBetweenAnim.AniOpen,
			ERealmBetweenAnim.AniClose
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "AniOpen", "AniClose" };
	}
}
