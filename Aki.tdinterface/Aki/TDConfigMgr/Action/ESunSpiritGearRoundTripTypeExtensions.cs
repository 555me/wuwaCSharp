using System;

namespace Aki.TDConfigMgr.Action;

public static class ESunSpiritGearRoundTripTypeExtensions
{
	public static string ToEnumString(this ESunSpiritGearRoundTripType value)
	{
		return value switch
		{
			ESunSpiritGearRoundTripType.FlyToGear => "FlyToGear", 
			ESunSpiritGearRoundTripType.BackFromGear => "BackFromGear", 
			_ => value.ToString(), 
		};
	}

	public static ESunSpiritGearRoundTripType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESunSpiritGearRoundTripType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESunSpiritGearRoundTripType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESunSpiritGearRoundTripType.FlyToGear;
			return false;
		}
		if (!(name == "FlyToGear"))
		{
			if (name == "BackFromGear")
			{
				value = ESunSpiritGearRoundTripType.BackFromGear;
				return true;
			}
			value = ESunSpiritGearRoundTripType.FlyToGear;
			return false;
		}
		value = ESunSpiritGearRoundTripType.FlyToGear;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "FlyToGear", "BackFromGear" };
	}

	public static ESunSpiritGearRoundTripType[] GetValues()
	{
		return new ESunSpiritGearRoundTripType[2]
		{
			ESunSpiritGearRoundTripType.FlyToGear,
			ESunSpiritGearRoundTripType.BackFromGear
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "FlyToGear", "BackFromGear" };
	}
}
