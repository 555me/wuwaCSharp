using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public static class EMatchThreePieceSequenceExtensions
{
	public static string ToEnumString(this EMatchThreePieceSequence value)
	{
		return value switch
		{
			EMatchThreePieceSequence.Recolor => "GetXin", 
			EMatchThreePieceSequence.Clean => "Clean", 
			EMatchThreePieceSequence.Born => "Born", 
			_ => value.ToString(), 
		};
	}

	public static EMatchThreePieceSequence FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMatchThreePieceSequence 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMatchThreePieceSequence value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMatchThreePieceSequence.Recolor;
			return false;
		}
		switch (name)
		{
		case "GetXin":
			value = EMatchThreePieceSequence.Recolor;
			return true;
		case "Clean":
			value = EMatchThreePieceSequence.Clean;
			return true;
		case "Born":
			value = EMatchThreePieceSequence.Born;
			return true;
		default:
			value = EMatchThreePieceSequence.Recolor;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "GetXin", "Clean", "Born" };
	}

	public static EMatchThreePieceSequence[] GetValues()
	{
		return new EMatchThreePieceSequence[3]
		{
			EMatchThreePieceSequence.Recolor,
			EMatchThreePieceSequence.Clean,
			EMatchThreePieceSequence.Born
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Recolor", "Clean", "Born" };
	}
}
