using System;

public static class ELogLevelExtensions
{
	public static string ToEnumString(this ELogLevel value)
	{
		return value switch
		{
			ELogLevel.Error => "Error", 
			ELogLevel.Warn => "Warn", 
			ELogLevel.Info => "Info", 
			ELogLevel.Debug => "Debug", 
			ELogLevel.Max => "Max", 
			_ => value.ToString(), 
		};
	}

	public static ELogLevel FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELogLevel 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELogLevel value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELogLevel.Error;
			return false;
		}
		switch (name)
		{
		case "Error":
			value = ELogLevel.Error;
			return true;
		case "Warn":
			value = ELogLevel.Warn;
			return true;
		case "Info":
			value = ELogLevel.Info;
			return true;
		case "Debug":
			value = ELogLevel.Debug;
			return true;
		case "Max":
			value = ELogLevel.Max;
			return true;
		default:
			value = ELogLevel.Error;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Error", "Warn", "Info", "Debug", "Max" };
	}

	public static ELogLevel[] GetValues()
	{
		return new ELogLevel[5]
		{
			ELogLevel.Error,
			ELogLevel.Warn,
			ELogLevel.Info,
			ELogLevel.Debug,
			ELogLevel.Max
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Error", "Warn", "Info", "Debug", "Max" };
	}
}
