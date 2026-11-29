using System;

namespace Aki.TDConfigMgr.Component;

public static class EBuffProducerModeExtensions
{
	public static string ToEnumString(this EBuffProducerMode value)
	{
		return value switch
		{
			EBuffProducerMode.Immediate => "Immediate", 
			EBuffProducerMode.Adsorb => "Adsorb", 
			EBuffProducerMode.FireBullet => "FireBullet", 
			_ => value.ToString(), 
		};
	}

	public static EBuffProducerMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBuffProducerMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBuffProducerMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBuffProducerMode.Immediate;
			return false;
		}
		switch (name)
		{
		case "Immediate":
			value = EBuffProducerMode.Immediate;
			return true;
		case "Adsorb":
			value = EBuffProducerMode.Adsorb;
			return true;
		case "FireBullet":
			value = EBuffProducerMode.FireBullet;
			return true;
		default:
			value = EBuffProducerMode.Immediate;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Immediate", "Adsorb", "FireBullet" };
	}

	public static EBuffProducerMode[] GetValues()
	{
		return new EBuffProducerMode[3]
		{
			EBuffProducerMode.Immediate,
			EBuffProducerMode.Adsorb,
			EBuffProducerMode.FireBullet
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Immediate", "Adsorb", "FireBullet" };
	}
}
