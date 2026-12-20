using System;

namespace Aki.TDConfigMgr.Action;

public static class ELeisureBezierMoveEndPointTypeExtensions
{
	public static string ToEnumString(this ELeisureBezierMoveEndPointType value)
	{
		return value switch
		{
			ELeisureBezierMoveEndPointType.Relative => "Relative", 
			ELeisureBezierMoveEndPointType.World => "World", 
			_ => value.ToString(), 
		};
	}

	public static ELeisureBezierMoveEndPointType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELeisureBezierMoveEndPointType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELeisureBezierMoveEndPointType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELeisureBezierMoveEndPointType.Relative;
			return false;
		}
		if (!(name == "Relative"))
		{
			if (name == "World")
			{
				value = ELeisureBezierMoveEndPointType.World;
				return true;
			}
			value = ELeisureBezierMoveEndPointType.Relative;
			return false;
		}
		value = ELeisureBezierMoveEndPointType.Relative;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Relative", "World" };
	}

	public static ELeisureBezierMoveEndPointType[] GetValues()
	{
		return new ELeisureBezierMoveEndPointType[2]
		{
			ELeisureBezierMoveEndPointType.Relative,
			ELeisureBezierMoveEndPointType.World
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Relative", "World" };
	}
}
