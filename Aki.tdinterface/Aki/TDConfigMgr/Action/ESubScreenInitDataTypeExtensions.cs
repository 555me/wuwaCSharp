using System;

namespace Aki.TDConfigMgr.Action;

public static class ESubScreenInitDataTypeExtensions
{
	public static string ToEnumString(this ESubScreenInitDataType value)
	{
		return value switch
		{
			ESubScreenInitDataType.Preset => "Preset", 
			ESubScreenInitDataType.Custom => "Custom", 
			_ => value.ToString(), 
		};
	}

	public static ESubScreenInitDataType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESubScreenInitDataType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESubScreenInitDataType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESubScreenInitDataType.Preset;
			return false;
		}
		if (!(name == "Preset"))
		{
			if (name == "Custom")
			{
				value = ESubScreenInitDataType.Custom;
				return true;
			}
			value = ESubScreenInitDataType.Preset;
			return false;
		}
		value = ESubScreenInitDataType.Preset;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Preset", "Custom" };
	}

	public static ESubScreenInitDataType[] GetValues()
	{
		return new ESubScreenInitDataType[2]
		{
			ESubScreenInitDataType.Preset,
			ESubScreenInitDataType.Custom
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Preset", "Custom" };
	}
}
