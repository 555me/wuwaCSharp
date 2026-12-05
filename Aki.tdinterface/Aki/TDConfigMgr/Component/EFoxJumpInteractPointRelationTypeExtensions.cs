using System;

namespace Aki.TDConfigMgr.Component;

public static class EFoxJumpInteractPointRelationTypeExtensions
{
	public static string ToEnumString(this EFoxJumpInteractPointRelationType value)
	{
		return value switch
		{
			EFoxJumpInteractPointRelationType.ThisEntity => "ThisEntity", 
			EFoxJumpInteractPointRelationType.PathDrivenSpawnedActor => "PathDrivenSpawnedActor", 
			_ => value.ToString(), 
		};
	}

	public static EFoxJumpInteractPointRelationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFoxJumpInteractPointRelationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFoxJumpInteractPointRelationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFoxJumpInteractPointRelationType.ThisEntity;
			return false;
		}
		if (!(name == "ThisEntity"))
		{
			if (name == "PathDrivenSpawnedActor")
			{
				value = EFoxJumpInteractPointRelationType.PathDrivenSpawnedActor;
				return true;
			}
			value = EFoxJumpInteractPointRelationType.ThisEntity;
			return false;
		}
		value = EFoxJumpInteractPointRelationType.ThisEntity;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ThisEntity", "PathDrivenSpawnedActor" };
	}

	public static EFoxJumpInteractPointRelationType[] GetValues()
	{
		return new EFoxJumpInteractPointRelationType[2]
		{
			EFoxJumpInteractPointRelationType.ThisEntity,
			EFoxJumpInteractPointRelationType.PathDrivenSpawnedActor
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ThisEntity", "PathDrivenSpawnedActor" };
	}
}
