using System;

namespace CSharpScript.Launcher.BaseConfig;

public static class EAppTypeExtensions
{
	public static string ToEnumString(this EAppType value)
	{
		return value switch
		{
			EAppType.DEVELOPMENT => "Development", 
			EAppType.PREREKEASE => "Prerelease", 
			EAppType.PRODUCT => "Product", 
			_ => value.ToString(), 
		};
	}

	public static EAppType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAppType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAppType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAppType.DEVELOPMENT;
			return false;
		}
		switch (name)
		{
		case "Development":
			value = EAppType.DEVELOPMENT;
			return true;
		case "Prerelease":
			value = EAppType.PREREKEASE;
			return true;
		case "Product":
			value = EAppType.PRODUCT;
			return true;
		default:
			value = EAppType.DEVELOPMENT;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Development", "Prerelease", "Product" };
	}

	public static EAppType[] GetValues()
	{
		return new EAppType[3]
		{
			EAppType.DEVELOPMENT,
			EAppType.PREREKEASE,
			EAppType.PRODUCT
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "DEVELOPMENT", "PREREKEASE", "PRODUCT" };
	}
}
