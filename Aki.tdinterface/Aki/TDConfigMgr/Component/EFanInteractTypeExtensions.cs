using System;

namespace Aki.TDConfigMgr.Component;

public static class EFanInteractTypeExtensions
{
	public static string ToEnumString(this EFanInteractType value)
	{
		return value switch
		{
			EFanInteractType.Hit => "Hit", 
			EFanInteractType.FKey => "FKey", 
			_ => value.ToString(), 
		};
	}

	public static EFanInteractType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFanInteractType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFanInteractType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFanInteractType.Hit;
			return false;
		}
		if (!(name == "Hit"))
		{
			if (name == "FKey")
			{
				value = EFanInteractType.FKey;
				return true;
			}
			value = EFanInteractType.Hit;
			return false;
		}
		value = EFanInteractType.Hit;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Hit", "FKey" };
	}

	public static EFanInteractType[] GetValues()
	{
		return new EFanInteractType[2]
		{
			EFanInteractType.Hit,
			EFanInteractType.FKey
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Hit", "FKey" };
	}
}
