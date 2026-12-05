using System;

namespace Aki.TDConfigMgr.Action;

public static class EActorVisibilityPlayModeExtensions
{
	public static string ToEnumString(this EActorVisibilityPlayMode value)
	{
		return value switch
		{
			EActorVisibilityPlayMode.FadeIn => "FadeIn", 
			EActorVisibilityPlayMode.FadeOut => "FadeOut", 
			_ => value.ToString(), 
		};
	}

	public static EActorVisibilityPlayMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EActorVisibilityPlayMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EActorVisibilityPlayMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EActorVisibilityPlayMode.FadeIn;
			return false;
		}
		if (!(name == "FadeIn"))
		{
			if (name == "FadeOut")
			{
				value = EActorVisibilityPlayMode.FadeOut;
				return true;
			}
			value = EActorVisibilityPlayMode.FadeIn;
			return false;
		}
		value = EActorVisibilityPlayMode.FadeIn;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "FadeIn", "FadeOut" };
	}

	public static EActorVisibilityPlayMode[] GetValues()
	{
		return new EActorVisibilityPlayMode[2]
		{
			EActorVisibilityPlayMode.FadeIn,
			EActorVisibilityPlayMode.FadeOut
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "FadeIn", "FadeOut" };
	}
}
