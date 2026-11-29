using System;

namespace Aki.TDConfigMgr.Component;

public static class EMotorInteractConstraintTypeExtensions
{
	public static string ToEnumString(this EMotorInteractConstraintType value)
	{
		if (value == EMotorInteractConstraintType.FaceToTarget)
		{
			return "FaceToTarget";
		}
		return value.ToString();
	}

	public static EMotorInteractConstraintType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMotorInteractConstraintType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMotorInteractConstraintType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMotorInteractConstraintType.FaceToTarget;
			return false;
		}
		if (name == "FaceToTarget")
		{
			value = EMotorInteractConstraintType.FaceToTarget;
			return true;
		}
		value = EMotorInteractConstraintType.FaceToTarget;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "FaceToTarget" };
	}

	public static EMotorInteractConstraintType[] GetValues()
	{
		return new EMotorInteractConstraintType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "FaceToTarget" };
	}
}
