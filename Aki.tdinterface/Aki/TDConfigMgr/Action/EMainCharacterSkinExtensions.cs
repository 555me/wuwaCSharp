using System;

namespace Aki.TDConfigMgr.Action;

public static class EMainCharacterSkinExtensions
{
	public static string ToEnumString(this EMainCharacterSkin value)
	{
		if (value == EMainCharacterSkin.Uniform)
		{
			return "Uniform";
		}
		return value.ToString();
	}

	public static EMainCharacterSkin FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMainCharacterSkin 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMainCharacterSkin value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMainCharacterSkin.Uniform;
			return false;
		}
		if (name == "Uniform")
		{
			value = EMainCharacterSkin.Uniform;
			return true;
		}
		value = EMainCharacterSkin.Uniform;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Uniform" };
	}

	public static EMainCharacterSkin[] GetValues()
	{
		return new EMainCharacterSkin[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Uniform" };
	}
}
