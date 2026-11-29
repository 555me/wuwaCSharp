using System;

namespace Aki.TDConfigMgr.Component;

public static class EFrequencyPaintLineTypeExtensions
{
	public static string ToEnumString(this EFrequencyPaintLineType value)
	{
		return value switch
		{
			EFrequencyPaintLineType.Straight => "Straight", 
			EFrequencyPaintLineType.ConnectLine => "ConnectLine", 
			EFrequencyPaintLineType.Enclose => "Enclose", 
			EFrequencyPaintLineType.Stroke => "Stroke", 
			_ => value.ToString(), 
		};
	}

	public static EFrequencyPaintLineType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFrequencyPaintLineType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFrequencyPaintLineType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFrequencyPaintLineType.Straight;
			return false;
		}
		switch (name)
		{
		case "Straight":
			value = EFrequencyPaintLineType.Straight;
			return true;
		case "ConnectLine":
			value = EFrequencyPaintLineType.ConnectLine;
			return true;
		case "Enclose":
			value = EFrequencyPaintLineType.Enclose;
			return true;
		case "Stroke":
			value = EFrequencyPaintLineType.Stroke;
			return true;
		default:
			value = EFrequencyPaintLineType.Straight;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Straight", "ConnectLine", "Enclose", "Stroke" };
	}

	public static EFrequencyPaintLineType[] GetValues()
	{
		return new EFrequencyPaintLineType[4]
		{
			EFrequencyPaintLineType.Straight,
			EFrequencyPaintLineType.ConnectLine,
			EFrequencyPaintLineType.Enclose,
			EFrequencyPaintLineType.Stroke
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Straight", "ConnectLine", "Enclose", "Stroke" };
	}
}
