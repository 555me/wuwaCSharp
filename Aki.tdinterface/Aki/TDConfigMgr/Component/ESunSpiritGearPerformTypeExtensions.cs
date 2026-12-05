using System;

namespace Aki.TDConfigMgr.Component;

public static class ESunSpiritGearPerformTypeExtensions
{
	public static string ToEnumString(this ESunSpiritGearPerformType value)
	{
		return value switch
		{
			ESunSpiritGearPerformType.ToGearRelativePos => "ToGearRelativePos", 
			ESunSpiritGearPerformType.ScaleUp => "ScaleUp", 
			_ => value.ToString(), 
		};
	}

	public static ESunSpiritGearPerformType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESunSpiritGearPerformType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESunSpiritGearPerformType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESunSpiritGearPerformType.ToGearRelativePos;
			return false;
		}
		if (!(name == "ToGearRelativePos"))
		{
			if (name == "ScaleUp")
			{
				value = ESunSpiritGearPerformType.ScaleUp;
				return true;
			}
			value = ESunSpiritGearPerformType.ToGearRelativePos;
			return false;
		}
		value = ESunSpiritGearPerformType.ToGearRelativePos;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ToGearRelativePos", "ScaleUp" };
	}

	public static ESunSpiritGearPerformType[] GetValues()
	{
		return new ESunSpiritGearPerformType[2]
		{
			ESunSpiritGearPerformType.ToGearRelativePos,
			ESunSpiritGearPerformType.ScaleUp
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ToGearRelativePos", "ScaleUp" };
	}
}
