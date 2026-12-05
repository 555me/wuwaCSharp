using System;

namespace Aki.TDConfigMgr.Action;

public static class EActionMontageTypeExtensions
{
	public static string ToEnumString(this EActionMontageType value)
	{
		return value switch
		{
			EActionMontageType.Normal => "Normal", 
			EActionMontageType.Sequence => "Sequence", 
			_ => value.ToString(), 
		};
	}

	public static EActionMontageType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EActionMontageType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EActionMontageType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EActionMontageType.Normal;
			return false;
		}
		if (!(name == "Normal"))
		{
			if (name == "Sequence")
			{
				value = EActionMontageType.Sequence;
				return true;
			}
			value = EActionMontageType.Normal;
			return false;
		}
		value = EActionMontageType.Normal;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Normal", "Sequence" };
	}

	public static EActionMontageType[] GetValues()
	{
		return new EActionMontageType[2]
		{
			EActionMontageType.Normal,
			EActionMontageType.Sequence
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Normal", "Sequence" };
	}
}
