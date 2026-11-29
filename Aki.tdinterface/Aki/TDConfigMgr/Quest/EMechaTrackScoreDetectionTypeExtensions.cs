using System;

namespace Aki.TDConfigMgr.Quest;

public static class EMechaTrackScoreDetectionTypeExtensions
{
	public static string ToEnumString(this EMechaTrackScoreDetectionType value)
	{
		return value switch
		{
			EMechaTrackScoreDetectionType.StuntAction => "StuntAction", 
			EMechaTrackScoreDetectionType.MechanismState => "MechanismState", 
			EMechaTrackScoreDetectionType.TagDetection => "TagDetection", 
			_ => value.ToString(), 
		};
	}

	public static EMechaTrackScoreDetectionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMechaTrackScoreDetectionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMechaTrackScoreDetectionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMechaTrackScoreDetectionType.StuntAction;
			return false;
		}
		switch (name)
		{
		case "StuntAction":
			value = EMechaTrackScoreDetectionType.StuntAction;
			return true;
		case "MechanismState":
			value = EMechaTrackScoreDetectionType.MechanismState;
			return true;
		case "TagDetection":
			value = EMechaTrackScoreDetectionType.TagDetection;
			return true;
		default:
			value = EMechaTrackScoreDetectionType.StuntAction;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "StuntAction", "MechanismState", "TagDetection" };
	}

	public static EMechaTrackScoreDetectionType[] GetValues()
	{
		return new EMechaTrackScoreDetectionType[3]
		{
			EMechaTrackScoreDetectionType.StuntAction,
			EMechaTrackScoreDetectionType.MechanismState,
			EMechaTrackScoreDetectionType.TagDetection
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "StuntAction", "MechanismState", "TagDetection" };
	}
}
