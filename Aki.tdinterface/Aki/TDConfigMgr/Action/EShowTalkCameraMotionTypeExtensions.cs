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
		if (!(name == "Preset"))
		{
			if (name == "Tween")
			{
				value = EShowTalkCameraMotionType.Tween;
				return true;
			}
			value = EShowTalkCameraMotionType.Preset;
			return false;
		}
		value = EShowTalkCameraMotionType.Preset;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Preset", "Tween" };
	}

	public static EShowTalkCameraMotionType[] GetValues()
	{
		return new EShowTalkCameraMotionType[2]
		{
			EShowTalkCameraMotionType.Preset,
			EShowTalkCameraMotionType.Tween
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Preset", "Tween" };
	}
}
