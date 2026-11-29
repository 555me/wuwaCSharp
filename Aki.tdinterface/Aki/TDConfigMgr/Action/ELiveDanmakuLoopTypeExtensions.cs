using System;

namespace Aki.TDConfigMgr.Action;

public static class ELiveDanmakuLoopTypeExtensions
{
	public static string ToEnumString(this ELiveDanmakuLoopType value)
	{
		return value switch
		{
			ELiveDanmakuLoopType.OrderOnce => "OrderOnce", 
			ELiveDanmakuLoopType.RandomLoop => "RandomLoop", 
			_ => value.ToString(), 
		};
	}

	public static ELiveDanmakuLoopType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELiveDanmakuLoopType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELiveDanmakuLoopType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELiveDanmakuLoopType.OrderOnce;
			return false;
		}
		if (!(name == "OrderOnce"))
		{
			if (name == "RandomLoop")
			{
				value = ELiveDanmakuLoopType.RandomLoop;
				return true;
			}
			value = ELiveDanmakuLoopType.OrderOnce;
			return false;
		}
		value = ELiveDanmakuLoopType.OrderOnce;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "OrderOnce", "RandomLoop" };
	}

	public static ELiveDanmakuLoopType[] GetValues()
	{
		return new ELiveDanmakuLoopType[2]
		{
			ELiveDanmakuLoopType.OrderOnce,
			ELiveDanmakuLoopType.RandomLoop
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "OrderOnce", "RandomLoop" };
	}
}
