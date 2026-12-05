using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;

public static class EActivityPreWarmHexColorExtensions
{
	public static string ToEnumString(this EActivityPreWarmHexColor value)
	{
		return value switch
		{
			EActivityPreWarmHexColor.Red => "#50282AFF", 
			EActivityPreWarmHexColor.Green => "#0F855D66", 
			EActivityPreWarmHexColor.Brown => "#BE7A3766", 
			_ => value.ToString(), 
		};
	}

	public static EActivityPreWarmHexColor FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EActivityPreWarmHexColor 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EActivityPreWarmHexColor value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EActivityPreWarmHexColor.Red;
			return false;
		}
		switch (name)
		{
		case "#50282AFF":
			value = EActivityPreWarmHexColor.Red;
			return true;
		case "#0F855D66":
			value = EActivityPreWarmHexColor.Green;
			return true;
		case "#BE7A3766":
			value = EActivityPreWarmHexColor.Brown;
			return true;
		default:
			value = EActivityPreWarmHexColor.Red;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "#50282AFF", "#0F855D66", "#BE7A3766" };
	}

	public static EActivityPreWarmHexColor[] GetValues()
	{
		return new EActivityPreWarmHexColor[3]
		{
			EActivityPreWarmHexColor.Red,
			EActivityPreWarmHexColor.Green,
			EActivityPreWarmHexColor.Brown
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Red", "Green", "Brown" };
	}
}
