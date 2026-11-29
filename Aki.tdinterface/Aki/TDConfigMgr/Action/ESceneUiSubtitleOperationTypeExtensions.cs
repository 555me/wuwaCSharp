using System;

namespace Aki.TDConfigMgr.Action;

public static class ESceneUiSubtitleOperationTypeExtensions
{
	public static string ToEnumString(this ESceneUiSubtitleOperationType value)
	{
		return value switch
		{
			ESceneUiSubtitleOperationType.Spawn => "Spawn", 
			ESceneUiSubtitleOperationType.Remove => "Remove", 
			_ => value.ToString(), 
		};
	}

	public static ESceneUiSubtitleOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESceneUiSubtitleOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESceneUiSubtitleOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESceneUiSubtitleOperationType.Spawn;
			return false;
		}
		if (!(name == "Spawn"))
		{
			if (name == "Remove")
			{
				value = ESceneUiSubtitleOperationType.Remove;
				return true;
			}
			value = ESceneUiSubtitleOperationType.Spawn;
			return false;
		}
		value = ESceneUiSubtitleOperationType.Spawn;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Spawn", "Remove" };
	}

	public static ESceneUiSubtitleOperationType[] GetValues()
	{
		return new ESceneUiSubtitleOperationType[2]
		{
			ESceneUiSubtitleOperationType.Spawn,
			ESceneUiSubtitleOperationType.Remove
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Spawn", "Remove" };
	}
}
