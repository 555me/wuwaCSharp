using System;

namespace Aki.TDConfigMgr.Action;

public static class EShowTalkCameraMotionTypeExtensions
{
	public static string ToEnumString(this EShowTalkCameraMotionType value)
	{
		return value switch
		{
			EShowTalkCameraMotionType.Preset => "Preset", 
			EShowTalkCameraMotionType.Tween => "Tween", 
			EShowTalkCameraMotionType.TweenFromCurrent => "TweenFromCurrent", 
			_ => value.ToString(), 
		};
	}

	public static EShowTalkCameraMotionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EShowTalkCameraMotionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EShowTalkCameraMotionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EShowTalkCameraMotionType.Preset;
			return false;
		}
		switch (name)
		{
		case "Preset":
			value = EShowTalkCameraMotionType.Preset;
			return true;
		case "Tween":
			value = EShowTalkCameraMotionType.Tween;
			return true;
		case "TweenFromCurrent":
			value = EShowTalkCameraMotionType.TweenFromCurrent;
			return true;
		default:
			value = EShowTalkCameraMotionType.Preset;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Preset", "Tween", "TweenFromCurrent" };
	}

	public static EShowTalkCameraMotionType[] GetValues()
	{
		return new EShowTalkCameraMotionType[3]
		{
			EShowTalkCameraMotionType.Preset,
			EShowTalkCameraMotionType.Tween,
			EShowTalkCameraMotionType.TweenFromCurrent
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Preset", "Tween", "TweenFromCurrent" };
	}
}
