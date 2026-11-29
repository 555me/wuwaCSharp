using System;

namespace Aki.TDConfigMgr.Component;

public static class EHitLogicTypeExtensions
{
	public static string ToEnumString(this EHitLogicType value)
	{
		return value switch
		{
			EHitLogicType.ChangeNextState => "ChangeNextState", 
			EHitLogicType.ChangeCountDownState => "ChangeCountDownState", 
			EHitLogicType.ChangeLockState => "ChangeLockState", 
			EHitLogicType.ChangeNextAndLockTargetState => "ChangeNextAndLockTargetState", 
			EHitLogicType.ChangeTargetState => "ChangeTargetState", 
			EHitLogicType.ChangeByPartHit => "ChangeByPartHit", 
			EHitLogicType.ActionByHitType => "ActionByHitType", 
			_ => value.ToString(), 
		};
	}

	public static EHitLogicType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EHitLogicType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EHitLogicType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EHitLogicType.ChangeNextState;
			return false;
		}
		switch (name)
		{
		case "ChangeNextState":
			value = EHitLogicType.ChangeNextState;
			return true;
		case "ChangeCountDownState":
			value = EHitLogicType.ChangeCountDownState;
			return true;
		case "ChangeLockState":
			value = EHitLogicType.ChangeLockState;
			return true;
		case "ChangeNextAndLockTargetState":
			value = EHitLogicType.ChangeNextAndLockTargetState;
			return true;
		case "ChangeTargetState":
			value = EHitLogicType.ChangeTargetState;
			return true;
		case "ChangeByPartHit":
			value = EHitLogicType.ChangeByPartHit;
			return true;
		case "ActionByHitType":
			value = EHitLogicType.ActionByHitType;
			return true;
		default:
			value = EHitLogicType.ChangeNextState;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[7] { "ChangeNextState", "ChangeCountDownState", "ChangeLockState", "ChangeNextAndLockTargetState", "ChangeTargetState", "ChangeByPartHit", "ActionByHitType" };
	}

	public static EHitLogicType[] GetValues()
	{
		return new EHitLogicType[7]
		{
			EHitLogicType.ChangeNextState,
			EHitLogicType.ChangeCountDownState,
			EHitLogicType.ChangeLockState,
			EHitLogicType.ChangeNextAndLockTargetState,
			EHitLogicType.ChangeTargetState,
			EHitLogicType.ChangeByPartHit,
			EHitLogicType.ActionByHitType
		};
	}

	public static string[] GetNames()
	{
		return new string[7] { "ChangeNextState", "ChangeCountDownState", "ChangeLockState", "ChangeNextAndLockTargetState", "ChangeTargetState", "ChangeByPartHit", "ActionByHitType" };
	}
}
