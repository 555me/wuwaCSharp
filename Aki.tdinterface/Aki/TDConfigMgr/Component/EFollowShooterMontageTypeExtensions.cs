using System;

namespace Aki.TDConfigMgr.Component;

public static class EFollowShooterMontageTypeExtensions
{
	public static string ToEnumString(this EFollowShooterMontageType value)
	{
		return value switch
		{
			EFollowShooterMontageType.Born => "Born", 
			EFollowShooterMontageType.Destroy => "Destroy", 
			_ => value.ToString(), 
		};
	}

	public static EFollowShooterMontageType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFollowShooterMontageType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFollowShooterMontageType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFollowShooterMontageType.Born;
			return false;
		}
		if (!(name == "Born"))
		{
			if (name == "Destroy")
			{
				value = EFollowShooterMontageType.Destroy;
				return true;
			}
			value = EFollowShooterMontageType.Born;
			return false;
		}
		value = EFollowShooterMontageType.Born;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Born", "Destroy" };
	}

	public static EFollowShooterMontageType[] GetValues()
	{
		return new EFollowShooterMontageType[2]
		{
			EFollowShooterMontageType.Born,
			EFollowShooterMontageType.Destroy
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Born", "Destroy" };
	}
}
