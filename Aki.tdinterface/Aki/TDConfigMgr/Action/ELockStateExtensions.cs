using System;

namespace Aki.TDConfigMgr.Action;

public static class ELockStateExtensions
{
	public static string ToEnumString(this ELockState value)
	{
		return value switch
		{
			ELockState.Lock => "Lock", 
			ELockState.Unlock => "Unlock", 
			_ => value.ToString(), 
		};
	}

	public static ELockState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELockState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELockState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELockState.Lock;
			return false;
		}
		if (!(name == "Lock"))
		{
			if (name == "Unlock")
			{
				value = ELockState.Unlock;
				return true;
			}
			value = ELockState.Lock;
			return false;
		}
		value = ELockState.Lock;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Lock", "Unlock" };
	}

	public static ELockState[] GetValues()
	{
		return new ELockState[2]
		{
			ELockState.Lock,
			ELockState.Unlock
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Lock", "Unlock" };
	}
}
