using System;

namespace Aki.TDConfigMgr.Component;

public static class EGridShapeExtensions
{
	public static string ToEnumString(this EGridShape value)
	{
		return value switch
		{
			EGridShape.Vertical => "Vertical", 
			EGridShape.Horizontal => "Horizontal", 
			_ => value.ToString(), 
		};
	}

	public static EGridShape FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGridShape 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGridShape value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGridShape.Vertical;
			return false;
		}
		if (!(name == "Vertical"))
		{
			if (name == "Horizontal")
			{
				value = EGridShape.Horizontal;
				return true;
			}
			value = EGridShape.Vertical;
			return false;
		}
		value = EGridShape.Vertical;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Vertical", "Horizontal" };
	}

	public static EGridShape[] GetValues()
	{
		return new EGridShape[2]
		{
			EGridShape.Vertical,
			EGridShape.Horizontal
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Vertical", "Horizontal" };
	}
}
