using System;

namespace Aki.TDConfigMgr.Action;

public static class ERoadNetworkNavigationTargetExtensions
{
	public static string ToEnumString(this ERoadNetworkNavigationTarget value)
	{
		if (value == ERoadNetworkNavigationTarget.SceneItem)
		{
			return "SceneItem";
		}
		return value.ToString();
	}

	public static ERoadNetworkNavigationTarget FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERoadNetworkNavigationTarget 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERoadNetworkNavigationTarget value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERoadNetworkNavigationTarget.SceneItem;
			return false;
		}
		if (name == "SceneItem")
		{
			value = ERoadNetworkNavigationTarget.SceneItem;
			return true;
		}
		value = ERoadNetworkNavigationTarget.SceneItem;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "SceneItem" };
	}

	public static ERoadNetworkNavigationTarget[] GetValues()
	{
		return new ERoadNetworkNavigationTarget[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "SceneItem" };
	}
}
