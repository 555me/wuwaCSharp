using System;

namespace Aki.TDConfigMgr.Component;

public static class ELockTypeExtensions
{
	public static string ToEnumString(this ELockType value)
	{
		return value switch
		{
			ELockType.Default => "Default", 
			ELockType.Program => "Program", 
			ELockType.Blackstone => "Blackstone", 
			ELockType.Holovision => "Holovision", 
			_ => value.ToString(), 
		};
	}

	public static ELockType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELockType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELockType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELockType.Default;
			return false;
		}
		switch (name)
		{
		case "Default":
			value = ELockType.Default;
			return true;
		case "Program":
			value = ELockType.Program;
			return true;
		case "Blackstone":
			value = ELockType.Blackstone;
			return true;
		case "Holovision":
			value = ELockType.Holovision;
			return true;
		default:
			value = ELockType.Default;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Default", "Program", "Blackstone", "Holovision" };
	}

	public static ELockType[] GetValues()
	{
		return new ELockType[4]
		{
			ELockType.Default,
			ELockType.Program,
			ELockType.Blackstone,
			ELockType.Holovision
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Default", "Program", "Blackstone", "Holovision" };
	}
}
