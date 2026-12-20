using System;

namespace Aki.TDConfigMgr.Action;

public static class ESplineMovePatternExtensions
{
	public static string ToEnumString(this ESplineMovePattern value)
	{
		return value switch
		{
			ESplineMovePattern.PathLine => "PathLine", 
			ESplineMovePattern.RacingTrack => "RacingTrack", 
			ESplineMovePattern.SlideTrack => "SlideTrack", 
			ESplineMovePattern.AirPassage => "AirPassage", 
			ESplineMovePattern.MotorcycleTrack => "MotorcycleTrack", 
			ESplineMovePattern.MechaAirPassage => "MechaAirPassage", 
			ESplineMovePattern.PetalGrabMove => "PetalGrabMove", 
			ESplineMovePattern.DivingPassage => "DivingPassage", 
			_ => value.ToString(), 
		};
	}

	public static ESplineMovePattern FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESplineMovePattern 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESplineMovePattern value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESplineMovePattern.PathLine;
			return false;
		}
		switch (name)
		{
		case "PathLine":
			value = ESplineMovePattern.PathLine;
			return true;
		case "RacingTrack":
			value = ESplineMovePattern.RacingTrack;
			return true;
		case "SlideTrack":
			value = ESplineMovePattern.SlideTrack;
			return true;
		case "AirPassage":
			value = ESplineMovePattern.AirPassage;
			return true;
		case "MotorcycleTrack":
			value = ESplineMovePattern.MotorcycleTrack;
			return true;
		case "MechaAirPassage":
			value = ESplineMovePattern.MechaAirPassage;
			return true;
		case "PetalGrabMove":
			value = ESplineMovePattern.PetalGrabMove;
			return true;
		case "DivingPassage":
			value = ESplineMovePattern.DivingPassage;
			return true;
		default:
			value = ESplineMovePattern.PathLine;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[8] { "PathLine", "RacingTrack", "SlideTrack", "AirPassage", "MotorcycleTrack", "MechaAirPassage", "PetalGrabMove", "DivingPassage" };
	}

	public static ESplineMovePattern[] GetValues()
	{
		return new ESplineMovePattern[8]
		{
			ESplineMovePattern.PathLine,
			ESplineMovePattern.RacingTrack,
			ESplineMovePattern.SlideTrack,
			ESplineMovePattern.AirPassage,
			ESplineMovePattern.MotorcycleTrack,
			ESplineMovePattern.MechaAirPassage,
			ESplineMovePattern.PetalGrabMove,
			ESplineMovePattern.DivingPassage
		};
	}

	public static string[] GetNames()
	{
		return new string[8] { "PathLine", "RacingTrack", "SlideTrack", "AirPassage", "MotorcycleTrack", "MechaAirPassage", "PetalGrabMove", "DivingPassage" };
	}
}
