using System;

namespace Aki.TDConfigMgr.Component;

public static class EExtraMovementAbilityExtensions
{
	public static string ToEnumString(this EExtraMovementAbility value)
	{
		if (value == EExtraMovementAbility.Diving)
		{
			return "Diving";
		}
		return value.ToString();
	}

	public static EExtraMovementAbility FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EExtraMovementAbility 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EExtraMovementAbility value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EExtraMovementAbility.Diving;
			return false;
		}
		if (name == "Diving")
		{
			value = EExtraMovementAbility.Diving;
			return true;
		}
		value = EExtraMovementAbility.Diving;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Diving" };
	}

	public static EExtraMovementAbility[] GetValues()
	{
		return new EExtraMovementAbility[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Diving" };
	}
}
