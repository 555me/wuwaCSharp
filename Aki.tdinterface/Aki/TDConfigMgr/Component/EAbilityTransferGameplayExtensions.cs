using System;

namespace Aki.TDConfigMgr.Component;

public static class EAbilityTransferGameplayExtensions
{
	public static string ToEnumString(this EAbilityTransferGameplay value)
	{
		if (value == EAbilityTransferGameplay.BlackRockGun)
		{
			return "BlackRockGun";
		}
		return value.ToString();
	}

	public static EAbilityTransferGameplay FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAbilityTransferGameplay 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAbilityTransferGameplay value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAbilityTransferGameplay.BlackRockGun;
			return false;
		}
		if (name == "BlackRockGun")
		{
			value = EAbilityTransferGameplay.BlackRockGun;
			return true;
		}
		value = EAbilityTransferGameplay.BlackRockGun;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "BlackRockGun" };
	}

	public static EAbilityTransferGameplay[] GetValues()
	{
		return new EAbilityTransferGameplay[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "BlackRockGun" };
	}
}
