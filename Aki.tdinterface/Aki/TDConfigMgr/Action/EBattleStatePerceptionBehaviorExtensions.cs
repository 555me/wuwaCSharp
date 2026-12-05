using System;

namespace Aki.TDConfigMgr.Action;

public static class EBattleStatePerceptionBehaviorExtensions
{
	public static string ToEnumString(this EBattleStatePerceptionBehavior value)
	{
		return value switch
		{
			EBattleStatePerceptionBehavior.NotifyGatherToPlayer => "NotifyGatherToPlayer", 
			EBattleStatePerceptionBehavior.NotifyGatherToEntity => "NotifyGatherToEntity", 
			_ => value.ToString(), 
		};
	}

	public static EBattleStatePerceptionBehavior FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBattleStatePerceptionBehavior 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBattleStatePerceptionBehavior value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBattleStatePerceptionBehavior.NotifyGatherToPlayer;
			return false;
		}
		if (!(name == "NotifyGatherToPlayer"))
		{
			if (name == "NotifyGatherToEntity")
			{
				value = EBattleStatePerceptionBehavior.NotifyGatherToEntity;
				return true;
			}
			value = EBattleStatePerceptionBehavior.NotifyGatherToPlayer;
			return false;
		}
		value = EBattleStatePerceptionBehavior.NotifyGatherToPlayer;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "NotifyGatherToPlayer", "NotifyGatherToEntity" };
	}

	public static EBattleStatePerceptionBehavior[] GetValues()
	{
		return new EBattleStatePerceptionBehavior[2]
		{
			EBattleStatePerceptionBehavior.NotifyGatherToPlayer,
			EBattleStatePerceptionBehavior.NotifyGatherToEntity
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "NotifyGatherToPlayer", "NotifyGatherToEntity" };
	}
}
