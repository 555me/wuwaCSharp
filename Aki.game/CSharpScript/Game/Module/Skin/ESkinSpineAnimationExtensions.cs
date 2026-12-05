using System;

namespace CSharpScript.Game.Module.Skin;

public static class ESkinSpineAnimationExtensions
{
	public static string ToEnumString(this ESkinSpineAnimation value)
	{
		if (value == ESkinSpineAnimation.Idle)
		{
			return "idle";
		}
		return value.ToString();
	}

	public static ESkinSpineAnimation FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESkinSpineAnimation 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESkinSpineAnimation value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESkinSpineAnimation.Idle;
			return false;
		}
		if (name == "idle")
		{
			value = ESkinSpineAnimation.Idle;
			return true;
		}
		value = ESkinSpineAnimation.Idle;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "idle" };
	}

	public static ESkinSpineAnimation[] GetValues()
	{
		return new ESkinSpineAnimation[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Idle" };
	}
}
