using System;

namespace Aki.TDConfigMgr.Component;

public static class ESceneItemAiTypeExtensions
{
	public static string ToEnumString(this ESceneItemAiType value)
	{
		if (value == ESceneItemAiType.SceneItemPatrol)
		{
			return "SceneItemPatrol";
		}
		return value.ToString();
	}

	public static ESceneItemAiType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESceneItemAiType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESceneItemAiType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESceneItemAiType.SceneItemPatrol;
			return false;
		}
		if (name == "SceneItemPatrol")
		{
			value = ESceneItemAiType.SceneItemPatrol;
			return true;
		}
		value = ESceneItemAiType.SceneItemPatrol;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "SceneItemPatrol" };
	}

	public static ESceneItemAiType[] GetValues()
	{
		return new ESceneItemAiType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "SceneItemPatrol" };
	}
}
