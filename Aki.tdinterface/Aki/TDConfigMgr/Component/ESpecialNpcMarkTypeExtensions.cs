using System;

namespace Aki.TDConfigMgr.Component;

public static class ESpecialNpcMarkTypeExtensions
{
	public static string ToEnumString(this ESpecialNpcMarkType value)
	{
		return value switch
		{
			ESpecialNpcMarkType.TrafficLight => "TrafficLight", 
			ESpecialNpcMarkType.IgnoreCameraHideNpc => "IgnoreCameraHideNpc", 
			ESpecialNpcMarkType.TriggerBlueprintFootprintEvent => "TriggerBlueprintFootprintEvent", 
			_ => value.ToString(), 
		};
	}

	public static ESpecialNpcMarkType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESpecialNpcMarkType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESpecialNpcMarkType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESpecialNpcMarkType.TrafficLight;
			return false;
		}
		switch (name)
		{
		case "TrafficLight":
			value = ESpecialNpcMarkType.TrafficLight;
			return true;
		case "IgnoreCameraHideNpc":
			value = ESpecialNpcMarkType.IgnoreCameraHideNpc;
			return true;
		case "TriggerBlueprintFootprintEvent":
			value = ESpecialNpcMarkType.TriggerBlueprintFootprintEvent;
			return true;
		default:
			value = ESpecialNpcMarkType.TrafficLight;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "TrafficLight", "IgnoreCameraHideNpc", "TriggerBlueprintFootprintEvent" };
	}

	public static ESpecialNpcMarkType[] GetValues()
	{
		return new ESpecialNpcMarkType[3]
		{
			ESpecialNpcMarkType.TrafficLight,
			ESpecialNpcMarkType.IgnoreCameraHideNpc,
			ESpecialNpcMarkType.TriggerBlueprintFootprintEvent
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "TrafficLight", "IgnoreCameraHideNpc", "TriggerBlueprintFootprintEvent" };
	}
}
