using System;

namespace Aki.TDConfigMgr.Action;

public static class EGiantSubtitleStyleExtensions
{
	public static string ToEnumString(this EGiantSubtitleStyle value)
	{
		return value switch
		{
			EGiantSubtitleStyle.Neutral => "Neutral", 
			EGiantSubtitleStyle.Happy => "Happy", 
			EGiantSubtitleStyle.Sad => "Sad", 
			EGiantSubtitleStyle.Angry => "Angry", 
			EGiantSubtitleStyle.Curious => "Curious", 
			_ => value.ToString(), 
		};
	}

	public static EGiantSubtitleStyle FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGiantSubtitleStyle 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGiantSubtitleStyle value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGiantSubtitleStyle.Neutral;
			return false;
		}
		switch (name)
		{
		case "Neutral":
			value = EGiantSubtitleStyle.Neutral;
			return true;
		case "Happy":
			value = EGiantSubtitleStyle.Happy;
			return true;
		case "Sad":
			value = EGiantSubtitleStyle.Sad;
			return true;
		case "Angry":
			value = EGiantSubtitleStyle.Angry;
			return true;
		case "Curious":
			value = EGiantSubtitleStyle.Curious;
			return true;
		default:
			value = EGiantSubtitleStyle.Neutral;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Neutral", "Happy", "Sad", "Angry", "Curious" };
	}

	public static EGiantSubtitleStyle[] GetValues()
	{
		return new EGiantSubtitleStyle[5]
		{
			EGiantSubtitleStyle.Neutral,
			EGiantSubtitleStyle.Happy,
			EGiantSubtitleStyle.Sad,
			EGiantSubtitleStyle.Angry,
			EGiantSubtitleStyle.Curious
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Neutral", "Happy", "Sad", "Angry", "Curious" };
	}
}
