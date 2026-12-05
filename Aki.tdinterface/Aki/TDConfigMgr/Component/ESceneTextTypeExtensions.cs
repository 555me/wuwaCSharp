using System;

namespace Aki.TDConfigMgr.Component;

public static class ESceneTextTypeExtensions
{
	public static string ToEnumString(this ESceneTextType value)
	{
		return value switch
		{
			ESceneTextType.SubtitleWithVoice => "SubtitleWithVoice", 
			ESceneTextType.SceneGuideUi => "SceneGuideUi", 
			_ => value.ToString(), 
		};
	}

	public static ESceneTextType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESceneTextType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESceneTextType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESceneTextType.SubtitleWithVoice;
			return false;
		}
		if (!(name == "SubtitleWithVoice"))
		{
			if (name == "SceneGuideUi")
			{
				value = ESceneTextType.SceneGuideUi;
				return true;
			}
			value = ESceneTextType.SubtitleWithVoice;
			return false;
		}
		value = ESceneTextType.SubtitleWithVoice;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "SubtitleWithVoice", "SceneGuideUi" };
	}

	public static ESceneTextType[] GetValues()
	{
		return new ESceneTextType[2]
		{
			ESceneTextType.SubtitleWithVoice,
			ESceneTextType.SceneGuideUi
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "SubtitleWithVoice", "SceneGuideUi" };
	}
}
