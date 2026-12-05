using System;

namespace Aki.TDConfigMgr.Component;

public static class ESplineLineExtensions
{
	public static string ToEnumString(this ESplineLine value)
	{
		return value switch
		{
			ESplineLine.Linear => "Linear", 
			ESplineLine.Curve => "Curve", 
			ESplineLine.Constant => "Constant", 
			ESplineLine.CurveCustomTangent => "CurveCustomTangent", 
			_ => value.ToString(), 
		};
	}

	public static ESplineLine FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESplineLine 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESplineLine value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESplineLine.Linear;
			return false;
		}
		switch (name)
		{
		case "Linear":
			value = ESplineLine.Linear;
			return true;
		case "Curve":
			value = ESplineLine.Curve;
			return true;
		case "Constant":
			value = ESplineLine.Constant;
			return true;
		case "CurveCustomTangent":
			value = ESplineLine.CurveCustomTangent;
			return true;
		default:
			value = ESplineLine.Linear;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Linear", "Curve", "Constant", "CurveCustomTangent" };
	}

	public static ESplineLine[] GetValues()
	{
		return new ESplineLine[4]
		{
			ESplineLine.Linear,
			ESplineLine.Curve,
			ESplineLine.Constant,
			ESplineLine.CurveCustomTangent
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Linear", "Curve", "Constant", "CurveCustomTangent" };
	}
}
