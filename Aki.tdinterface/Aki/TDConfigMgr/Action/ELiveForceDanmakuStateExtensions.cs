using System;

namespace Aki.TDConfigMgr.Action;

public static class ELiveForceDanmakuStateExtensions
{
	public static string ToEnumString(this ELiveForceDanmakuState value)
	{
		return value switch
		{
			ELiveForceDanmakuState.Force => "Force", 
			ELiveForceDanmakuState.Release => "Release", 
			_ => value.ToString(), 
		};
	}

	public static ELiveForceDanmakuState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELiveForceDanmakuState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELiveForceDanmakuState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELiveForceDanmakuState.Force;
			return false;
		}
		if (!(name == "Force"))
		{
			if (name == "Release")
			{
				value = ELiveForceDanmakuState.Release;
				return true;
			}
			value = ELiveForceDanmakuState.Force;
			return false;
		}
		value = ELiveForceDanmakuState.Force;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Force", "Release" };
	}

	public static ELiveForceDanmakuState[] GetValues()
	{
		return new ELiveForceDanmakuState[2]
		{
			ELiveForceDanmakuState.Force,
			ELiveForceDanmakuState.Release
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Force", "Release" };
	}
}
