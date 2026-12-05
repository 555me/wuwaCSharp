using System;

namespace Aki.TDConfigMgr.Quest;

public static class EVisionSystemQuestTypeExtensions
{
	public static string ToEnumString(this EVisionSystemQuestType value)
	{
		return value switch
		{
			EVisionSystemQuestType.HasVisionGetTargetLevel => "HasVisionGetTargetLevel", 
			EVisionSystemQuestType.VisionSetActivated => "VisionSetActivated", 
			EVisionSystemQuestType.DoVisionIdentify => "DoVisionIdentify", 
			_ => value.ToString(), 
		};
	}

	public static EVisionSystemQuestType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVisionSystemQuestType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVisionSystemQuestType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVisionSystemQuestType.HasVisionGetTargetLevel;
			return false;
		}
		switch (name)
		{
		case "HasVisionGetTargetLevel":
			value = EVisionSystemQuestType.HasVisionGetTargetLevel;
			return true;
		case "VisionSetActivated":
			value = EVisionSystemQuestType.VisionSetActivated;
			return true;
		case "DoVisionIdentify":
			value = EVisionSystemQuestType.DoVisionIdentify;
			return true;
		default:
			value = EVisionSystemQuestType.HasVisionGetTargetLevel;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "HasVisionGetTargetLevel", "VisionSetActivated", "DoVisionIdentify" };
	}

	public static EVisionSystemQuestType[] GetValues()
	{
		return new EVisionSystemQuestType[3]
		{
			EVisionSystemQuestType.HasVisionGetTargetLevel,
			EVisionSystemQuestType.VisionSetActivated,
			EVisionSystemQuestType.DoVisionIdentify
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "HasVisionGetTargetLevel", "VisionSetActivated", "DoVisionIdentify" };
	}
}
