using System;

namespace Aki.TDConfigMgr.Component;

public static class ECollisionChannelPresetExtensions
{
	public static string ToEnumString(this ECollisionChannelPreset value)
	{
		if (value == ECollisionChannelPreset.CanBePassedThrough)
		{
			return "CanBePassedThrough";
		}
		return value.ToString();
	}

	public static ECollisionChannelPreset FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECollisionChannelPreset 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECollisionChannelPreset value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECollisionChannelPreset.CanBePassedThrough;
			return false;
		}
		if (name == "CanBePassedThrough")
		{
			value = ECollisionChannelPreset.CanBePassedThrough;
			return true;
		}
		value = ECollisionChannelPreset.CanBePassedThrough;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "CanBePassedThrough" };
	}

	public static ECollisionChannelPreset[] GetValues()
	{
		return new ECollisionChannelPreset[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "CanBePassedThrough" };
	}
}
