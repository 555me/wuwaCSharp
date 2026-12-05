using System;

namespace Aki.TDConfigMgr.Component;

public static class EFanGearTypeExtensions
{
	public static string ToEnumString(this EFanGearType value)
	{
		return value switch
		{
			EFanGearType.ReboundPlateGear => "ReboundPlateGear", 
			EFanGearType.LightDeliver => "LightDeliver ", 
			_ => value.ToString(), 
		};
	}

	public static EFanGearType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFanGearType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFanGearType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFanGearType.ReboundPlateGear;
			return false;
		}
		if (!(name == "ReboundPlateGear"))
		{
			if (name == "LightDeliver ")
			{
				value = EFanGearType.LightDeliver;
				return true;
			}
			value = EFanGearType.ReboundPlateGear;
			return false;
		}
		value = EFanGearType.ReboundPlateGear;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ReboundPlateGear", "LightDeliver " };
	}

	public static EFanGearType[] GetValues()
	{
		return new EFanGearType[2]
		{
			EFanGearType.ReboundPlateGear,
			EFanGearType.LightDeliver
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ReboundPlateGear", "LightDeliver" };
	}
}
