using System;

namespace Aki.TDConfigMgr.Action;

public static class EMoraleAreaTypeExtensions
{
	public static string ToEnumString(this EMoraleAreaType value)
	{
		return value switch
		{
			EMoraleAreaType.MoraleArea1 => "MoraleArea1", 
			EMoraleAreaType.MoraleArea2 => "MoraleArea2", 
			EMoraleAreaType.MoraleArea3 => "MoraleArea3", 
			EMoraleAreaType.MoraleArea4 => "MoraleArea4", 
			EMoraleAreaType.MoraleArea5 => "MoraleArea5", 
			_ => value.ToString(), 
		};
	}

	public static EMoraleAreaType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMoraleAreaType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMoraleAreaType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMoraleAreaType.MoraleArea1;
			return false;
		}
		switch (name)
		{
		case "MoraleArea1":
			value = EMoraleAreaType.MoraleArea1;
			return true;
		case "MoraleArea2":
			value = EMoraleAreaType.MoraleArea2;
			return true;
		case "MoraleArea3":
			value = EMoraleAreaType.MoraleArea3;
			return true;
		case "MoraleArea4":
			value = EMoraleAreaType.MoraleArea4;
			return true;
		case "MoraleArea5":
			value = EMoraleAreaType.MoraleArea5;
			return true;
		default:
			value = EMoraleAreaType.MoraleArea1;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "MoraleArea1", "MoraleArea2", "MoraleArea3", "MoraleArea4", "MoraleArea5" };
	}

	public static EMoraleAreaType[] GetValues()
	{
		return new EMoraleAreaType[5]
		{
			EMoraleAreaType.MoraleArea1,
			EMoraleAreaType.MoraleArea2,
			EMoraleAreaType.MoraleArea3,
			EMoraleAreaType.MoraleArea4,
			EMoraleAreaType.MoraleArea5
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "MoraleArea1", "MoraleArea2", "MoraleArea3", "MoraleArea4", "MoraleArea5" };
	}
}
