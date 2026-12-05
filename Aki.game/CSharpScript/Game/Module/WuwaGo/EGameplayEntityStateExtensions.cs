using System;

namespace CSharpScript.Game.Module.WuwaGo;

public static class EGameplayEntityStateExtensions
{
	public static string ToEnumString(this EGameplayEntityState value)
	{
		return value switch
		{
			EGameplayEntityState.Locked => "关卡.Common.状态.封锁", 
			EGameplayEntityState.Normal => "关卡.Common.状态.常态", 
			EGameplayEntityState.Activated => "关卡.Common.状态.激活", 
			EGameplayEntityState.Completed => "关卡.Common.状态.完成", 
			_ => value.ToString(), 
		};
	}

	public static EGameplayEntityState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGameplayEntityState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGameplayEntityState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGameplayEntityState.Locked;
			return false;
		}
		switch (name)
		{
		case "关卡.Common.状态.封锁":
			value = EGameplayEntityState.Locked;
			return true;
		case "关卡.Common.状态.常态":
			value = EGameplayEntityState.Normal;
			return true;
		case "关卡.Common.状态.激活":
			value = EGameplayEntityState.Activated;
			return true;
		case "关卡.Common.状态.完成":
			value = EGameplayEntityState.Completed;
			return true;
		default:
			value = EGameplayEntityState.Locked;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "关卡.Common.状态.封锁", "关卡.Common.状态.常态", "关卡.Common.状态.激活", "关卡.Common.状态.完成" };
	}

	public static EGameplayEntityState[] GetValues()
	{
		return new EGameplayEntityState[4]
		{
			EGameplayEntityState.Locked,
			EGameplayEntityState.Normal,
			EGameplayEntityState.Activated,
			EGameplayEntityState.Completed
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Locked", "Normal", "Activated", "Completed" };
	}
}
