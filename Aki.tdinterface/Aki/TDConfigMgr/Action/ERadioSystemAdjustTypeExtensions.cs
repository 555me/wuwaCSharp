using System;

namespace Aki.TDConfigMgr.Action;

public static class ERadioSystemAdjustTypeExtensions
{
	public static string ToEnumString(this ERadioSystemAdjustType value)
	{
		return value switch
		{
			ERadioSystemAdjustType.Resume => "Resume", 
			ERadioSystemAdjustType.Close => "Close", 
			_ => value.ToString(), 
		};
	}

	public static ERadioSystemAdjustType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERadioSystemAdjustType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERadioSystemAdjustType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERadioSystemAdjustType.Resume;
			return false;
		}
		if (!(name == "Resume"))
		{
			if (name == "Close")
			{
				value = ERadioSystemAdjustType.Close;
				return true;
			}
			value = ERadioSystemAdjustType.Resume;
			return false;
		}
		value = ERadioSystemAdjustType.Resume;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Resume", "Close" };
	}

	public static ERadioSystemAdjustType[] GetValues()
	{
		return new ERadioSystemAdjustType[2]
		{
			ERadioSystemAdjustType.Resume,
			ERadioSystemAdjustType.Close
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Resume", "Close" };
	}
}
