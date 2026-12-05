using System;

namespace Aki.TDConfigMgr.Quest;

public static class ERollBlockLaunchMethodExtensions
{
	public static string ToEnumString(this ERollBlockLaunchMethod value)
	{
		return value switch
		{
			ERollBlockLaunchMethod.Interact => "Interact", 
			ERollBlockLaunchMethod.Range => "Range", 
			_ => value.ToString(), 
		};
	}

	public static ERollBlockLaunchMethod FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERollBlockLaunchMethod 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERollBlockLaunchMethod value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERollBlockLaunchMethod.Interact;
			return false;
		}
		if (!(name == "Interact"))
		{
			if (name == "Range")
			{
				value = ERollBlockLaunchMethod.Range;
				return true;
			}
			value = ERollBlockLaunchMethod.Interact;
			return false;
		}
		value = ERollBlockLaunchMethod.Interact;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Interact", "Range" };
	}

	public static ERollBlockLaunchMethod[] GetValues()
	{
		return new ERollBlockLaunchMethod[2]
		{
			ERollBlockLaunchMethod.Interact,
			ERollBlockLaunchMethod.Range
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Interact", "Range" };
	}
}
