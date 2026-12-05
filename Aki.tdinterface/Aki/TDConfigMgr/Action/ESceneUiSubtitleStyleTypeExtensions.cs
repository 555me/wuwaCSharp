using System;

namespace Aki.TDConfigMgr.Action;

public static class ESceneUiSubtitleStyleTypeExtensions
{
	public static string ToEnumString(this ESceneUiSubtitleStyleType value)
	{
		return value switch
		{
			ESceneUiSubtitleStyleType.SceneUiSubtitleScatter => "SceneUiSubtitleScatter", 
			ESceneUiSubtitleStyleType.SceneUiSubtitleAppear => "SceneUiSubtitleAppear", 
			_ => value.ToString(), 
		};
	}

	public static ESceneUiSubtitleStyleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESceneUiSubtitleStyleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESceneUiSubtitleStyleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESceneUiSubtitleStyleType.SceneUiSubtitleScatter;
			return false;
		}
		if (!(name == "SceneUiSubtitleScatter"))
		{
			if (name == "SceneUiSubtitleAppear")
			{
				value = ESceneUiSubtitleStyleType.SceneUiSubtitleAppear;
				return true;
			}
			value = ESceneUiSubtitleStyleType.SceneUiSubtitleScatter;
			return false;
		}
		value = ESceneUiSubtitleStyleType.SceneUiSubtitleScatter;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "SceneUiSubtitleScatter", "SceneUiSubtitleAppear" };
	}

	public static ESceneUiSubtitleStyleType[] GetValues()
	{
		return new ESceneUiSubtitleStyleType[2]
		{
			ESceneUiSubtitleStyleType.SceneUiSubtitleScatter,
			ESceneUiSubtitleStyleType.SceneUiSubtitleAppear
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "SceneUiSubtitleScatter", "SceneUiSubtitleAppear" };
	}
}
