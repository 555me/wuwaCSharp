using System;

namespace Aki.TDConfigMgr.Component;

public static class ETeleControlLockingPerformExtensions
{
	public static string ToEnumString(this ETeleControlLockingPerform value)
	{
		return value switch
		{
			ETeleControlLockingPerform.RightMatch => "关卡.Common.表现.被控物.匹配正确", 
			ETeleControlLockingPerform.WrongMatch => "关卡.Common.表现.被控物.匹配错误", 
			_ => value.ToString(), 
		};
	}

	public static ETeleControlLockingPerform FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETeleControlLockingPerform 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETeleControlLockingPerform value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETeleControlLockingPerform.RightMatch;
			return false;
		}
		if (!(name == "关卡.Common.表现.被控物.匹配正确"))
		{
			if (name == "关卡.Common.表现.被控物.匹配错误")
			{
				value = ETeleControlLockingPerform.WrongMatch;
				return true;
			}
			value = ETeleControlLockingPerform.RightMatch;
			return false;
		}
		value = ETeleControlLockingPerform.RightMatch;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "关卡.Common.表现.被控物.匹配正确", "关卡.Common.表现.被控物.匹配错误" };
	}

	public static ETeleControlLockingPerform[] GetValues()
	{
		return new ETeleControlLockingPerform[2]
		{
			ETeleControlLockingPerform.RightMatch,
			ETeleControlLockingPerform.WrongMatch
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "RightMatch", "WrongMatch" };
	}
}
