using System;

namespace Aki.TDConfigMgr.Action;

public static class ESkiConfigExtensions
{
	public static string ToEnumString(this ESkiConfig value)
	{
		return value switch
		{
			ESkiConfig.Open => "Open", 
			ESkiConfig.Close => "Close", 
			ESkiConfig.Accelerate => "Accelerate", 
			_ => value.ToString(), 
		};
	}

	public static ESkiConfig FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESkiConfig 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESkiConfig value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESkiConfig.Open;
			return false;
		}
		switch (name)
		{
		case "Open":
			value = ESkiConfig.Open;
			return true;
		case "Close":
			value = ESkiConfig.Close;
			return true;
		case "Accelerate":
			value = ESkiConfig.Accelerate;
			return true;
		default:
			value = ESkiConfig.Open;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Open", "Close", "Accelerate" };
	}

	public static ESkiConfig[] GetValues()
	{
		return new ESkiConfig[3]
		{
			ESkiConfig.Open,
			ESkiConfig.Close,
			ESkiConfig.Accelerate
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Open", "Close", "Accelerate" };
	}
}
