using System;

namespace Aki.TDConfigMgr.Component;

public static class EInterruptMontageTypeExtensions
{
	public static string ToEnumString(this EInterruptMontageType value)
	{
		return value switch
		{
			EInterruptMontageType.InterruptAtEnd => "InterruptAtEnd", 
			EInterruptMontageType.InterruptAtLoopEnd => "InterruptAtLoopEnd", 
			_ => value.ToString(), 
		};
	}

	public static EInterruptMontageType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInterruptMontageType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInterruptMontageType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInterruptMontageType.InterruptAtEnd;
			return false;
		}
		if (!(name == "InterruptAtEnd"))
		{
			if (name == "InterruptAtLoopEnd")
			{
				value = EInterruptMontageType.InterruptAtLoopEnd;
				return true;
			}
			value = EInterruptMontageType.InterruptAtEnd;
			return false;
		}
		value = EInterruptMontageType.InterruptAtEnd;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "InterruptAtEnd", "InterruptAtLoopEnd" };
	}

	public static EInterruptMontageType[] GetValues()
	{
		return new EInterruptMontageType[2]
		{
			EInterruptMontageType.InterruptAtEnd,
			EInterruptMontageType.InterruptAtLoopEnd
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "InterruptAtEnd", "InterruptAtLoopEnd" };
	}
}
