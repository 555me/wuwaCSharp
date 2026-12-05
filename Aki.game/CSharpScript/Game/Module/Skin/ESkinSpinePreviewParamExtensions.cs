using System;

namespace CSharpScript.Game.Module.Skin;

public static class ESkinSpinePreviewParamExtensions
{
	public static string ToEnumString(this ESkinSpinePreviewParam value)
	{
		return value switch
		{
			ESkinSpinePreviewParam.ReboundTime => "SkinSpinePreviewReboundTime", 
			ESkinSpinePreviewParam.ElasticDistance => "SkinSpinePreviewElasticDistance", 
			ESkinSpinePreviewParam.DragRatio => "SkinSpinePreviewDragRatio", 
			ESkinSpinePreviewParam.GamepadDragSpeed => "SkinSpinePreviewGamepadDragSpeed", 
			_ => value.ToString(), 
		};
	}

	public static ESkinSpinePreviewParam FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESkinSpinePreviewParam 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESkinSpinePreviewParam value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESkinSpinePreviewParam.ReboundTime;
			return false;
		}
		switch (name)
		{
		case "SkinSpinePreviewReboundTime":
			value = ESkinSpinePreviewParam.ReboundTime;
			return true;
		case "SkinSpinePreviewElasticDistance":
			value = ESkinSpinePreviewParam.ElasticDistance;
			return true;
		case "SkinSpinePreviewDragRatio":
			value = ESkinSpinePreviewParam.DragRatio;
			return true;
		case "SkinSpinePreviewGamepadDragSpeed":
			value = ESkinSpinePreviewParam.GamepadDragSpeed;
			return true;
		default:
			value = ESkinSpinePreviewParam.ReboundTime;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "SkinSpinePreviewReboundTime", "SkinSpinePreviewElasticDistance", "SkinSpinePreviewDragRatio", "SkinSpinePreviewGamepadDragSpeed" };
	}

	public static ESkinSpinePreviewParam[] GetValues()
	{
		return new ESkinSpinePreviewParam[4]
		{
			ESkinSpinePreviewParam.ReboundTime,
			ESkinSpinePreviewParam.ElasticDistance,
			ESkinSpinePreviewParam.DragRatio,
			ESkinSpinePreviewParam.GamepadDragSpeed
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "ReboundTime", "ElasticDistance", "DragRatio", "GamepadDragSpeed" };
	}
}
