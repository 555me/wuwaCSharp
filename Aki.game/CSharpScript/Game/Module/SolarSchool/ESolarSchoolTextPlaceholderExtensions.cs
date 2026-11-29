using System;

namespace CSharpScript.Game.Module.SolarSchool;

public static class ESolarSchoolTextPlaceholderExtensions
{
	public static string ToEnumString(this ESolarSchoolTextPlaceholder value)
	{
		return value switch
		{
			ESolarSchoolTextPlaceholder.None => "None", 
			ESolarSchoolTextPlaceholder.Rank => "Rank", 
			ESolarSchoolTextPlaceholder.Score => "Score", 
			_ => value.ToString(), 
		};
	}

	public static ESolarSchoolTextPlaceholder FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESolarSchoolTextPlaceholder 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESolarSchoolTextPlaceholder value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESolarSchoolTextPlaceholder.None;
			return false;
		}
		switch (name)
		{
		case "None":
			value = ESolarSchoolTextPlaceholder.None;
			return true;
		case "Rank":
			value = ESolarSchoolTextPlaceholder.Rank;
			return true;
		case "Score":
			value = ESolarSchoolTextPlaceholder.Score;
			return true;
		default:
			value = ESolarSchoolTextPlaceholder.None;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "None", "Rank", "Score" };
	}

	public static ESolarSchoolTextPlaceholder[] GetValues()
	{
		return new ESolarSchoolTextPlaceholder[3]
		{
			ESolarSchoolTextPlaceholder.None,
			ESolarSchoolTextPlaceholder.Rank,
			ESolarSchoolTextPlaceholder.Score
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "None", "Rank", "Score" };
	}
}
