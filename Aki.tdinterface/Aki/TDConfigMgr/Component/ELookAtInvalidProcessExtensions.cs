using System;

namespace Aki.TDConfigMgr.Component;

public static class ELookAtInvalidProcessExtensions
{
	public static string ToEnumString(this ELookAtInvalidProcess value)
	{
		return value switch
		{
			ELookAtInvalidProcess.Reset => "Reset", 
			ELookAtInvalidProcess.DoNothing => "DoNothing", 
			_ => value.ToString(), 
		};
	}

	public static ELookAtInvalidProcess FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELookAtInvalidProcess 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELookAtInvalidProcess value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELookAtInvalidProcess.Reset;
			return false;
		}
		if (!(name == "Reset"))
		{
			if (name == "DoNothing")
			{
				value = ELookAtInvalidProcess.DoNothing;
				return true;
			}
			value = ELookAtInvalidProcess.Reset;
			return false;
		}
		value = ELookAtInvalidProcess.Reset;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Reset", "DoNothing" };
	}

	public static ELookAtInvalidProcess[] GetValues()
	{
		return new ELookAtInvalidProcess[2]
		{
			ELookAtInvalidProcess.Reset,
			ELookAtInvalidProcess.DoNothing
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Reset", "DoNothing" };
	}
}
