using System;

namespace Aki.TDConfigMgr.Component;

public static class ETrackControlModeExtensions
{
	public static string ToEnumString(this ETrackControlMode value)
	{
		return value switch
		{
			ETrackControlMode.Sequence => "Sequence", 
			ETrackControlMode.Entity => "Entity", 
			_ => value.ToString(), 
		};
	}

	public static ETrackControlMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETrackControlMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETrackControlMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETrackControlMode.Sequence;
			return false;
		}
		if (!(name == "Sequence"))
		{
			if (name == "Entity")
			{
				value = ETrackControlMode.Entity;
				return true;
			}
			value = ETrackControlMode.Sequence;
			return false;
		}
		value = ETrackControlMode.Sequence;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Sequence", "Entity" };
	}

	public static ETrackControlMode[] GetValues()
	{
		return new ETrackControlMode[2]
		{
			ETrackControlMode.Sequence,
			ETrackControlMode.Entity
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Sequence", "Entity" };
	}
}
