using System;

namespace Aki.TDConfigMgr.Action;

public static class EMoveEventExtensions
{
	public static string ToEnumString(this EMoveEvent value)
	{
		return value switch
		{
			EMoveEvent.Walk => "怪物.common.关卡.朝目标点移动.走", 
			EMoveEvent.Run => "怪物.common.关卡.朝目标点移动.跑", 
			_ => value.ToString(), 
		};
	}

	public static EMoveEvent FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMoveEvent 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMoveEvent value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMoveEvent.Walk;
			return false;
		}
		if (!(name == "怪物.common.关卡.朝目标点移动.走"))
		{
			if (name == "怪物.common.关卡.朝目标点移动.跑")
			{
				value = EMoveEvent.Run;
				return true;
			}
			value = EMoveEvent.Walk;
			return false;
		}
		value = EMoveEvent.Walk;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "怪物.common.关卡.朝目标点移动.走", "怪物.common.关卡.朝目标点移动.跑" };
	}

	public static EMoveEvent[] GetValues()
	{
		return new EMoveEvent[2]
		{
			EMoveEvent.Walk,
			EMoveEvent.Run
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Walk", "Run" };
	}
}
