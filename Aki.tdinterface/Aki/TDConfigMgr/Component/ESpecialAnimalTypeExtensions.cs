using System;

namespace Aki.TDConfigMgr.Component;

public static class ESpecialAnimalTypeExtensions
{
	public static string ToEnumString(this ESpecialAnimalType value)
	{
		if (value == ESpecialAnimalType.CollectAnimal)
		{
			return "CollectAnimal";
		}
		return value.ToString();
	}

	public static ESpecialAnimalType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESpecialAnimalType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESpecialAnimalType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESpecialAnimalType.CollectAnimal;
			return false;
		}
		if (name == "CollectAnimal")
		{
			value = ESpecialAnimalType.CollectAnimal;
			return true;
		}
		value = ESpecialAnimalType.CollectAnimal;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "CollectAnimal" };
	}

	public static ESpecialAnimalType[] GetValues()
	{
		return new ESpecialAnimalType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "CollectAnimal" };
	}
}
