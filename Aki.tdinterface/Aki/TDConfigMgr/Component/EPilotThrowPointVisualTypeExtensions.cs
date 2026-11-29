using System;

namespace Aki.TDConfigMgr.Component;

public static class EPilotThrowPointVisualTypeExtensions
{
	public static string ToEnumString(this EPilotThrowPointVisualType value)
	{
		return value switch
		{
			EPilotThrowPointVisualType.Normal => "Normal", 
			EPilotThrowPointVisualType.MainStory => "MainStory", 
			EPilotThrowPointVisualType.PlantFlag => "PlantFlag", 
			_ => value.ToString(), 
		};
	}

	public static EPilotThrowPointVisualType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPilotThrowPointVisualType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPilotThrowPointVisualType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPilotThrowPointVisualType.Normal;
			return false;
		}
		switch (name)
		{
		case "Normal":
			value = EPilotThrowPointVisualType.Normal;
			return true;
		case "MainStory":
			value = EPilotThrowPointVisualType.MainStory;
			return true;
		case "PlantFlag":
			value = EPilotThrowPointVisualType.PlantFlag;
			return true;
		default:
			value = EPilotThrowPointVisualType.Normal;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Normal", "MainStory", "PlantFlag" };
	}

	public static EPilotThrowPointVisualType[] GetValues()
	{
		return new EPilotThrowPointVisualType[3]
		{
			EPilotThrowPointVisualType.Normal,
			EPilotThrowPointVisualType.MainStory,
			EPilotThrowPointVisualType.PlantFlag
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Normal", "MainStory", "PlantFlag" };
	}
}
