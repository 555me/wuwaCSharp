using System;

namespace Aki.TDConfigMgr.Action;

public static class EActorVisibilityEffectTypeExtensions
{
	public static string ToEnumString(this EActorVisibilityEffectType value)
	{
		if (value == EActorVisibilityEffectType.Default)
		{
			return "Default";
		}
		return value.ToString();
	}

	public static EActorVisibilityEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EActorVisibilityEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EActorVisibilityEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EActorVisibilityEffectType.Default;
			return false;
		}
		if (name == "Default")
		{
			value = EActorVisibilityEffectType.Default;
			return true;
		}
		value = EActorVisibilityEffectType.Default;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Default" };
	}

	public static EActorVisibilityEffectType[] GetValues()
	{
		return new EActorVisibilityEffectType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Default" };
	}
}
