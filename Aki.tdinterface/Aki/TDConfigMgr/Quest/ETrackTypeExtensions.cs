using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETrackTypeExtensions
{
	public static string ToEnumString(this ETrackType value)
	{
		return value switch
		{
			ETrackType.Locations => "Locations", 
			ETrackType.Entities => "Entities", 
			ETrackType.CaptureVisions => "CaptureVisions", 
			ETrackType.EntityGroup => "EntityGroup", 
			ETrackType.LevelPlay => "LevelPlay", 
			_ => value.ToString(), 
		};
	}

	public static ETrackType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETrackType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETrackType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETrackType.Locations;
			return false;
		}
		switch (name)
		{
		case "Locations":
			value = ETrackType.Locations;
			return true;
		case "Entities":
			value = ETrackType.Entities;
			return true;
		case "CaptureVisions":
			value = ETrackType.CaptureVisions;
			return true;
		case "EntityGroup":
			value = ETrackType.EntityGroup;
			return true;
		case "LevelPlay":
			value = ETrackType.LevelPlay;
			return true;
		default:
			value = ETrackType.Locations;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Locations", "Entities", "CaptureVisions", "EntityGroup", "LevelPlay" };
	}

	public static ETrackType[] GetValues()
	{
		return new ETrackType[5]
		{
			ETrackType.Locations,
			ETrackType.Entities,
			ETrackType.CaptureVisions,
			ETrackType.EntityGroup,
			ETrackType.LevelPlay
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Locations", "Entities", "CaptureVisions", "EntityGroup", "LevelPlay" };
	}
}
