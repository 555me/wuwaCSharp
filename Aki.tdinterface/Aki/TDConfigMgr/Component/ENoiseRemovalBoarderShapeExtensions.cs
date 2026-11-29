using System;

namespace Aki.TDConfigMgr.Component;

public static class ENoiseRemovalBoarderShapeExtensions
{
	public static string ToEnumString(this ENoiseRemovalBoarderShape value)
	{
		return value switch
		{
			ENoiseRemovalBoarderShape.Box => "Box", 
			ENoiseRemovalBoarderShape.Sphere => "Sphere", 
			_ => value.ToString(), 
		};
	}

	public static ENoiseRemovalBoarderShape FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENoiseRemovalBoarderShape 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENoiseRemovalBoarderShape value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENoiseRemovalBoarderShape.Box;
			return false;
		}
		if (!(name == "Box"))
		{
			if (name == "Sphere")
			{
				value = ENoiseRemovalBoarderShape.Sphere;
				return true;
			}
			value = ENoiseRemovalBoarderShape.Box;
			return false;
		}
		value = ENoiseRemovalBoarderShape.Box;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Box", "Sphere" };
	}

	public static ENoiseRemovalBoarderShape[] GetValues()
	{
		return new ENoiseRemovalBoarderShape[2]
		{
			ENoiseRemovalBoarderShape.Box,
			ENoiseRemovalBoarderShape.Sphere
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Box", "Sphere" };
	}
}
