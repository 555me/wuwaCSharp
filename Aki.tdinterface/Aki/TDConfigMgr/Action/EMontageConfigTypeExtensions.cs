using System;

namespace Aki.TDConfigMgr.Action;

public static class EMontageConfigTypeExtensions
{
	public static string ToEnumString(this EMontageConfigType value)
	{
		return value switch
		{
			EMontageConfigType.Asset => "Asset", 
			EMontageConfigType.Registered => "Registered", 
			_ => value.ToString(), 
		};
	}

	public static EMontageConfigType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMontageConfigType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMontageConfigType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMontageConfigType.Asset;
			return false;
		}
		if (!(name == "Asset"))
		{
			if (name == "Registered")
			{
				value = EMontageConfigType.Registered;
				return true;
			}
			value = EMontageConfigType.Asset;
			return false;
		}
		value = EMontageConfigType.Asset;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Asset", "Registered" };
	}

	public static EMontageConfigType[] GetValues()
	{
		return new EMontageConfigType[2]
		{
			EMontageConfigType.Asset,
			EMontageConfigType.Registered
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Asset", "Registered" };
	}
}
