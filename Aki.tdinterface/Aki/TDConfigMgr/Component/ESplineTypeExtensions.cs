using System;

namespace Aki.TDConfigMgr.Component;

public static class ESplineTypeExtensions
{
	public static string ToEnumString(this ESplineType value)
	{
		return value switch
		{
			ESplineType.Common => "Common", 
			ESplineType.Parkour => "Parkour", 
			ESplineType.Butterfly => "Butterfly", 
			ESplineType.Effect => "Effect", 
			ESplineType.Patrol => "Patrol", 
			ESplineType.LevelAI => "LevelAI", 
			ESplineType.AirPassage => "AirPassage", 
			ESplineType.ContinuesVariableSpeedMovement => "ContinuesVariableSpeedMovement", 
			ESplineType.TimePatrol => "TimePatrol", 
			ESplineType.Range => "Range", 
			ESplineType.Way => "Way", 
			ESplineType.MotorSlide => "MotorSlide", 
			ESplineType.SwordRiderRail => "SwordRiderRail", 
			ESplineType.DynamicCamera => "DynamicCamera", 
			_ => value.ToString(), 
		};
	}

	public static ESplineType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESplineType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESplineType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESplineType.Common;
			return false;
		}
		switch (name)
		{
		case "Common":
			value = ESplineType.Common;
			return true;
		case "Parkour":
			value = ESplineType.Parkour;
			return true;
		case "Butterfly":
			value = ESplineType.Butterfly;
			return true;
		case "Effect":
			value = ESplineType.Effect;
			return true;
		case "Patrol":
			value = ESplineType.Patrol;
			return true;
		case "LevelAI":
			value = ESplineType.LevelAI;
			return true;
		case "AirPassage":
			value = ESplineType.AirPassage;
			return true;
		case "ContinuesVariableSpeedMovement":
			value = ESplineType.ContinuesVariableSpeedMovement;
			return true;
		case "TimePatrol":
			value = ESplineType.TimePatrol;
			return true;
		case "Range":
			value = ESplineType.Range;
			return true;
		case "Way":
			value = ESplineType.Way;
			return true;
		case "MotorSlide":
			value = ESplineType.MotorSlide;
			return true;
		case "SwordRiderRail":
			value = ESplineType.SwordRiderRail;
			return true;
		case "DynamicCamera":
			value = ESplineType.DynamicCamera;
			return true;
		default:
			value = ESplineType.Common;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[14]
		{
			"Common", "Parkour", "Butterfly", "Effect", "Patrol", "LevelAI", "AirPassage", "ContinuesVariableSpeedMovement", "TimePatrol", "Range",
			"Way", "MotorSlide", "SwordRiderRail", "DynamicCamera"
		};
	}

	public static ESplineType[] GetValues()
	{
		return new ESplineType[14]
		{
			ESplineType.Common,
			ESplineType.Parkour,
			ESplineType.Butterfly,
			ESplineType.Effect,
			ESplineType.Patrol,
			ESplineType.LevelAI,
			ESplineType.AirPassage,
			ESplineType.ContinuesVariableSpeedMovement,
			ESplineType.TimePatrol,
			ESplineType.Range,
			ESplineType.Way,
			ESplineType.MotorSlide,
			ESplineType.SwordRiderRail,
			ESplineType.DynamicCamera
		};
	}

	public static string[] GetNames()
	{
		return new string[14]
		{
			"Common", "Parkour", "Butterfly", "Effect", "Patrol", "LevelAI", "AirPassage", "ContinuesVariableSpeedMovement", "TimePatrol", "Range",
			"Way", "MotorSlide", "SwordRiderRail", "DynamicCamera"
		};
	}
}
