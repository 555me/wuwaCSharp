using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelScreenEffectCustomTypeExtensions
{
	public static string ToEnumString(this EVisualNovelScreenEffectCustomType value)
	{
		return value switch
		{
			EVisualNovelScreenEffectCustomType.BurstEye => "BurstEye", 
			EVisualNovelScreenEffectCustomType.Shake => "Shake", 
			_ => value.ToString(), 
		};
	}

	public static EVisualNovelScreenEffectCustomType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelScreenEffectCustomType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelScreenEffectCustomType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelScreenEffectCustomType.BurstEye;
			return false;
		}
		if (!(name == "BurstEye"))
		{
			if (name == "Shake")
			{
				value = EVisualNovelScreenEffectCustomType.Shake;
				return true;
			}
			value = EVisualNovelScreenEffectCustomType.BurstEye;
			return false;
		}
		value = EVisualNovelScreenEffectCustomType.BurstEye;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "BurstEye", "Shake" };
	}

	public static EVisualNovelScreenEffectCustomType[] GetValues()
	{
		return new EVisualNovelScreenEffectCustomType[2]
		{
			EVisualNovelScreenEffectCustomType.BurstEye,
			EVisualNovelScreenEffectCustomType.Shake
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "BurstEye", "Shake" };
	}
}
