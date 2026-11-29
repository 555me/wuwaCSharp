using System;

namespace Aki.TDConfigMgr.Component;

public static class EAttachTimingTypeExtensions
{
	public static string ToEnumString(this EAttachTimingType value)
	{
		return value switch
		{
			EAttachTimingType.Default => "Default", 
			EAttachTimingType.OnMoveWithSplineEnd => "OnMoveWithSplineEnd", 
			EAttachTimingType.OnEntityStateChange => "OnEntityStateChange", 
			_ => value.ToString(), 
		};
	}

	public static EAttachTimingType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAttachTimingType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAttachTimingType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAttachTimingType.Default;
			return false;
		}
		switch (name)
		{
		case "Default":
			value = EAttachTimingType.Default;
			return true;
		case "OnMoveWithSplineEnd":
			value = EAttachTimingType.OnMoveWithSplineEnd;
			return true;
		case "OnEntityStateChange":
			value = EAttachTimingType.OnEntityStateChange;
			return true;
		default:
			value = EAttachTimingType.Default;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Default", "OnMoveWithSplineEnd", "OnEntityStateChange" };
	}

	public static EAttachTimingType[] GetValues()
	{
		return new EAttachTimingType[3]
		{
			EAttachTimingType.Default,
			EAttachTimingType.OnMoveWithSplineEnd,
			EAttachTimingType.OnEntityStateChange
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Default", "OnMoveWithSplineEnd", "OnEntityStateChange" };
	}
}
