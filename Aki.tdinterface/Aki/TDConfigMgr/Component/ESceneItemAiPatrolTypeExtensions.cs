using System;

namespace Aki.TDConfigMgr.Component;

public static class ESceneItemAiPatrolTypeExtensions
{
	public static string ToEnumString(this ESceneItemAiPatrolType value)
	{
		return value switch
		{
			ESceneItemAiPatrolType.ByGameTime => "ByGameTime", 
			ESceneItemAiPatrolType.BySpline => "BySpline", 
			_ => value.ToString(), 
		};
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
		if (!(name == "ByGameTime"))
		{
			if (name == "BySpline")
			{
				value = ESceneItemAiPatrolType.BySpline;
				return true;
			}
			value = ESceneItemAiPatrolType.ByGameTime;
			return false;
		}
		value = ESceneItemAiPatrolType.ByGameTime;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ByGameTime", "BySpline" };
	}

	public static ESceneItemAiPatrolType[] GetValues()
	{
		return new ESceneItemAiPatrolType[2]
		{
			ESceneItemAiPatrolType.ByGameTime,
			ESceneItemAiPatrolType.BySpline
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ByGameTime", "BySpline" };
	}
}
