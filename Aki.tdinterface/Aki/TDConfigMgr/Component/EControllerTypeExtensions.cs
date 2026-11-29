using System;

namespace Aki.TDConfigMgr.Component;

public static class EControllerTypeExtensions
{
	public static string ToEnumString(this EControllerType value)
	{
		return value switch
		{
			EControllerType.FreeAngle => "FreeAngle", 
			EControllerType.FixedAngle => "FixedAngle", 
			_ => value.ToString(), 
		};
	}

	public static EControllerType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EControllerType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EControllerType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EControllerType.FreeAngle;
			return false;
		}
		if (!(name == "FreeAngle"))
		{
			if (name == "FixedAngle")
			{
				value = EControllerType.FixedAngle;
				return true;
			}
			value = EControllerType.FreeAngle;
			return false;
		}
		value = EControllerType.FreeAngle;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "FreeAngle", "FixedAngle" };
	}

	public static EControllerType[] GetValues()
	{
		return new EControllerType[2]
		{
			EControllerType.FreeAngle,
			EControllerType.FixedAngle
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "FreeAngle", "FixedAngle" };
	}
}
