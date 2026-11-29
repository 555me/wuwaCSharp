using System;

namespace Aki.TDConfigMgr.Action;

public static class EVisualNovelAmplitudeExtensions
{
	public static string ToEnumString(this EVisualNovelAmplitude value)
	{
		return value switch
		{
			EVisualNovelAmplitude.Small => "Small", 
			EVisualNovelAmplitude.Medium => "Medium", 
			EVisualNovelAmplitude.Large => "Large", 
			_ => value.ToString(), 
		};
	}

	public static EVisualNovelAmplitude FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisualNovelAmplitude 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisualNovelAmplitude value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisualNovelAmplitude.Small;
			return false;
		}
		switch (name)
		{
		case "Small":
			value = EVisualNovelAmplitude.Small;
			return true;
		case "Medium":
			value = EVisualNovelAmplitude.Medium;
			return true;
		case "Large":
			value = EVisualNovelAmplitude.Large;
			return true;
		default:
			value = EVisualNovelAmplitude.Small;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Small", "Medium", "Large" };
	}

	public static EVisualNovelAmplitude[] GetValues()
	{
		return new EVisualNovelAmplitude[3]
		{
			EVisualNovelAmplitude.Small,
			EVisualNovelAmplitude.Medium,
			EVisualNovelAmplitude.Large
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Small", "Medium", "Large" };
	}
}
