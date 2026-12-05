using System;

namespace Aki.TDConfigMgr.Action;

public static class EJigsawShapeExtensions
{
	public static string ToEnumString(this EJigsawShape value)
	{
		return value switch
		{
			EJigsawShape.Circle => "Circle", 
			EJigsawShape.Rectangle => "Rectangle", 
			_ => value.ToString(), 
		};
	}

	public static EJigsawShape FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EJigsawShape 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EJigsawShape value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EJigsawShape.Circle;
			return false;
		}
		if (!(name == "Circle"))
		{
			if (name == "Rectangle")
			{
				value = EJigsawShape.Rectangle;
				return true;
			}
			value = EJigsawShape.Circle;
			return false;
		}
		value = EJigsawShape.Circle;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Circle", "Rectangle" };
	}

	public static EJigsawShape[] GetValues()
	{
		return new EJigsawShape[2]
		{
			EJigsawShape.Circle,
			EJigsawShape.Rectangle
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Circle", "Rectangle" };
	}
}
