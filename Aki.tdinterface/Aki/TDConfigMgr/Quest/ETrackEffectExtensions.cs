using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETrackEffectExtensions
{
	public static string ToEnumString(this ETrackEffect value)
	{
		return value switch
		{
			ETrackEffect.LongLightBeam => "LongLightBeam", 
			ETrackEffect.ShortLightBeam => "ShortLightBeam", 
			_ => value.ToString(), 
		};
	}

	public static ETrackEffect FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETrackEffect 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETrackEffect value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETrackEffect.LongLightBeam;
			return false;
		}
		if (!(name == "LongLightBeam"))
		{
			if (name == "ShortLightBeam")
			{
				value = ETrackEffect.ShortLightBeam;
				return true;
			}
			value = ETrackEffect.LongLightBeam;
			return false;
		}
		value = ETrackEffect.LongLightBeam;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "LongLightBeam", "ShortLightBeam" };
	}

	public static ETrackEffect[] GetValues()
	{
		return new ETrackEffect[2]
		{
			ETrackEffect.LongLightBeam,
			ETrackEffect.ShortLightBeam
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "LongLightBeam", "ShortLightBeam" };
	}
}
