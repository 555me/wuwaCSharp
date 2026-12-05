using System;

namespace Aki.TDConfigMgr.Component;

public static class EBulletCreateConditionExtensions
{
	public static string ToEnumString(this EBulletCreateCondition value)
	{
		return value switch
		{
			EBulletCreateCondition.OnHit => "OnHit", 
			EBulletCreateCondition.OnMatching => "OnMatching", 
			EBulletCreateCondition.OnCollision => "OnCollision", 
			EBulletCreateCondition.OnThrowTriggerTime => "OnThrowDelayTime", 
			EBulletCreateCondition.OpenGravityCollision => "OpenGravityCollision", 
			_ => value.ToString(), 
		};
	}

	public static EBulletCreateCondition FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBulletCreateCondition 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBulletCreateCondition value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBulletCreateCondition.OnHit;
			return false;
		}
		switch (name)
		{
		case "OnHit":
			value = EBulletCreateCondition.OnHit;
			return true;
		case "OnMatching":
			value = EBulletCreateCondition.OnMatching;
			return true;
		case "OnCollision":
			value = EBulletCreateCondition.OnCollision;
			return true;
		case "OnThrowDelayTime":
			value = EBulletCreateCondition.OnThrowTriggerTime;
			return true;
		case "OpenGravityCollision":
			value = EBulletCreateCondition.OpenGravityCollision;
			return true;
		default:
			value = EBulletCreateCondition.OnHit;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "OnHit", "OnMatching", "OnCollision", "OnThrowDelayTime", "OpenGravityCollision" };
	}

	public static EBulletCreateCondition[] GetValues()
	{
		return new EBulletCreateCondition[5]
		{
			EBulletCreateCondition.OnHit,
			EBulletCreateCondition.OnMatching,
			EBulletCreateCondition.OnCollision,
			EBulletCreateCondition.OnThrowTriggerTime,
			EBulletCreateCondition.OpenGravityCollision
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "OnHit", "OnMatching", "OnCollision", "OnThrowTriggerTime", "OpenGravityCollision" };
	}
}
