using System;

namespace Aki.TDConfigMgr.Action;

public static class EStopNewMoveWithSplineTypeExtensions
{
	public static string ToEnumString(this EStopNewMoveWithSplineType value)
	{
		return value switch
		{
			EStopNewMoveWithSplineType.StopAtCurrentPos => "StopAtCurrentPos", 
			EStopNewMoveWithSplineType.StopAtStartPoint => "StopAtStartPoint", 
			EStopNewMoveWithSplineType.StopAtEndPoint => "StopAtEndPoint", 
			EStopNewMoveWithSplineType.StopAtTargetPoint => "StopAtTargetPoint", 
			_ => value.ToString(), 
		};
	}

	public static EStopNewMoveWithSplineType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EStopNewMoveWithSplineType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EStopNewMoveWithSplineType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EStopNewMoveWithSplineType.StopAtCurrentPos;
			return false;
		}
		switch (name)
		{
		case "StopAtCurrentPos":
			value = EStopNewMoveWithSplineType.StopAtCurrentPos;
			return true;
		case "StopAtStartPoint":
			value = EStopNewMoveWithSplineType.StopAtStartPoint;
			return true;
		case "StopAtEndPoint":
			value = EStopNewMoveWithSplineType.StopAtEndPoint;
			return true;
		case "StopAtTargetPoint":
			value = EStopNewMoveWithSplineType.StopAtTargetPoint;
			return true;
		default:
			value = EStopNewMoveWithSplineType.StopAtCurrentPos;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "StopAtCurrentPos", "StopAtStartPoint", "StopAtEndPoint", "StopAtTargetPoint" };
	}

	public static EStopNewMoveWithSplineType[] GetValues()
	{
		return new EStopNewMoveWithSplineType[4]
		{
			EStopNewMoveWithSplineType.StopAtCurrentPos,
			EStopNewMoveWithSplineType.StopAtStartPoint,
			EStopNewMoveWithSplineType.StopAtEndPoint,
			EStopNewMoveWithSplineType.StopAtTargetPoint
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "StopAtCurrentPos", "StopAtStartPoint", "StopAtEndPoint", "StopAtTargetPoint" };
	}
}
