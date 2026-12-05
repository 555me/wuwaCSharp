using System;

namespace Aki.TDConfigMgr.Component;

public static class ESearchlightRotateAxisExtensions
{
	public static string ToEnumString(this ESearchlightRotateAxis value)
	{
		return value switch
		{
			ESearchlightRotateAxis.Yaw => "Yaw", 
			ESearchlightRotateAxis.Pitch => "Pitch", 
			_ => value.ToString(), 
		};
	}

	public static ESearchlightRotateAxis FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESearchlightRotateAxis 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESearchlightRotateAxis value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESearchlightRotateAxis.Yaw;
			return false;
		}
		if (!(name == "Yaw"))
		{
			if (name == "Pitch")
			{
				value = ESearchlightRotateAxis.Pitch;
				return true;
			}
			value = ESearchlightRotateAxis.Yaw;
			return false;
		}
		value = ESearchlightRotateAxis.Yaw;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Yaw", "Pitch" };
	}

	public static ESearchlightRotateAxis[] GetValues()
	{
		return new ESearchlightRotateAxis[2]
		{
			ESearchlightRotateAxis.Yaw,
			ESearchlightRotateAxis.Pitch
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Yaw", "Pitch" };
	}
}
