using System;

namespace Aki.TDConfigMgr.Action;

public static class EMotorParamsChangeTypeExtensions
{
	public static string ToEnumString(this EMotorParamsChangeType value)
	{
		return value switch
		{
			EMotorParamsChangeType.SpeedUp => "SpeedUp", 
			EMotorParamsChangeType.SpeedDown => "SpeedDown", 
			_ => value.ToString(), 
		};
	}

	public static EMotorParamsChangeType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMotorParamsChangeType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMotorParamsChangeType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMotorParamsChangeType.SpeedUp;
			return false;
		}
		if (!(name == "SpeedUp"))
		{
			if (name == "SpeedDown")
			{
				value = EMotorParamsChangeType.SpeedDown;
				return true;
			}
			value = EMotorParamsChangeType.SpeedUp;
			return false;
		}
		value = EMotorParamsChangeType.SpeedUp;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "SpeedUp", "SpeedDown" };
	}

	public static EMotorParamsChangeType[] GetValues()
	{
		return new EMotorParamsChangeType[2]
		{
			EMotorParamsChangeType.SpeedUp,
			EMotorParamsChangeType.SpeedDown
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "SpeedUp", "SpeedDown" };
	}
}
