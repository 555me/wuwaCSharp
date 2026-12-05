using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

public static class ERoadBookAnimExtensions
{
	public static string ToEnumString(this ERoadBookAnim value)
	{
		return value switch
		{
			ERoadBookAnim.AniOpen => "AniOpen", 
			ERoadBookAnim.AniClose => "AniClose", 
			_ => value.ToString(), 
		};
	}

	public static ERoadBookAnim FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERoadBookAnim 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERoadBookAnim value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERoadBookAnim.AniOpen;
			return false;
		}
		if (!(name == "AniOpen"))
		{
			if (name == "AniClose")
			{
				value = ERoadBookAnim.AniClose;
				return true;
			}
			value = ERoadBookAnim.AniOpen;
			return false;
		}
		value = ERoadBookAnim.AniOpen;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "AniOpen", "AniClose" };
	}

	public static ERoadBookAnim[] GetValues()
	{
		return new ERoadBookAnim[2]
		{
			ERoadBookAnim.AniOpen,
			ERoadBookAnim.AniClose
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "AniOpen", "AniClose" };
	}
}
