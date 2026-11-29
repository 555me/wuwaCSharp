using System;

namespace Aki.TDConfigMgr.Action;

public static class EWaitInteractNpcMontageWaitTypeExtensions
{
	public static string ToEnumString(this EWaitInteractNpcMontageWaitType value)
	{
		return value switch
		{
			EWaitInteractNpcMontageWaitType.WaitForMontage => "WaitForMontage", 
			EWaitInteractNpcMontageWaitType.WaitForMontageLoop => "WaitForMontageLoop", 
			_ => value.ToString(), 
		};
	}

	public static EWaitInteractNpcMontageWaitType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EWaitInteractNpcMontageWaitType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EWaitInteractNpcMontageWaitType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EWaitInteractNpcMontageWaitType.WaitForMontage;
			return false;
		}
		if (!(name == "WaitForMontage"))
		{
			if (name == "WaitForMontageLoop")
			{
				value = EWaitInteractNpcMontageWaitType.WaitForMontageLoop;
				return true;
			}
			value = EWaitInteractNpcMontageWaitType.WaitForMontage;
			return false;
		}
		value = EWaitInteractNpcMontageWaitType.WaitForMontage;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "WaitForMontage", "WaitForMontageLoop" };
	}

	public static EWaitInteractNpcMontageWaitType[] GetValues()
	{
		return new EWaitInteractNpcMontageWaitType[2]
		{
			EWaitInteractNpcMontageWaitType.WaitForMontage,
			EWaitInteractNpcMontageWaitType.WaitForMontageLoop
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "WaitForMontage", "WaitForMontageLoop" };
	}
}
