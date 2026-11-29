using System;

namespace Aki.TDConfigMgr.Action;

public static class ESceneUiSubtitleTextTypeExtensions
{
	public static string ToEnumString(this ESceneUiSubtitleTextType value)
	{
		return value switch
		{
			ESceneUiSubtitleTextType.Flow => "Flow", 
			ESceneUiSubtitleTextType.TextKey => "TextKey", 
			_ => value.ToString(), 
		};
	}

	public static ESceneUiSubtitleTextType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESceneUiSubtitleTextType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESceneUiSubtitleTextType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESceneUiSubtitleTextType.Flow;
			return false;
		}
		if (!(name == "Flow"))
		{
			if (name == "TextKey")
			{
				value = ESceneUiSubtitleTextType.TextKey;
				return true;
			}
			value = ESceneUiSubtitleTextType.Flow;
			return false;
		}
		value = ESceneUiSubtitleTextType.Flow;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Flow", "TextKey" };
	}

	public static ESceneUiSubtitleTextType[] GetValues()
	{
		return new ESceneUiSubtitleTextType[2]
		{
			ESceneUiSubtitleTextType.Flow,
			ESceneUiSubtitleTextType.TextKey
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Flow", "TextKey" };
	}
}
