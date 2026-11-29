using System;

namespace Aki.TDConfigMgr.Quest;

public static class ERecallOperationExtensions
{
	public static string ToEnumString(this ERecallOperation value)
	{
		return value switch
		{
			ERecallOperation.Include => "Include", 
			ERecallOperation.Exclude => "Exclude", 
			_ => value.ToString(), 
		};
	}

	public static ERecallOperation FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERecallOperation 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERecallOperation value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERecallOperation.Include;
			return false;
		}
		if (!(name == "Include"))
		{
			if (name == "Exclude")
			{
				value = ERecallOperation.Exclude;
				return true;
			}
			value = ERecallOperation.Include;
			return false;
		}
		value = ERecallOperation.Include;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Include", "Exclude" };
	}

	public static ERecallOperation[] GetValues()
	{
		return new ERecallOperation[2]
		{
			ERecallOperation.Include,
			ERecallOperation.Exclude
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Include", "Exclude" };
	}
}
