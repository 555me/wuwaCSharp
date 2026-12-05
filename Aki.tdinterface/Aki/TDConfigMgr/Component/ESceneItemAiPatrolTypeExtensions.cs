using System;

namespace Aki.TDConfigMgr.Component;

public static class ESceneItemAiPatrolTypeExtensions
{
	public static string ToEnumString(this ESceneItemAiPatrolType value)
	{
		if (value == ESceneItemAiPatrolType.ByGameTime)
		{
			return "ByGameTime";
		}
		return value.ToString();
	}

	public static ESceneItemAiPatrolType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESceneItemAiPatrolType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESceneItemAiPatrolType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESceneItemAiPatrolType.ByGameTime;
			return false;
		}
		if (name == "ByGameTime")
		{
			value = ESceneItemAiPatrolType.ByGameTime;
			return true;
		}
		value = ESceneItemAiPatrolType.ByGameTime;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "ByGameTime" };
	}

	public static ESceneItemAiPatrolType[] GetValues()
	{
		return new ESceneItemAiPatrolType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "ByGameTime" };
	}
}
