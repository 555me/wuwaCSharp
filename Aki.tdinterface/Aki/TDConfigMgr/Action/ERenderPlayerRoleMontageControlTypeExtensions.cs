using System;

namespace Aki.TDConfigMgr.Action;

public static class ERenderPlayerRoleMontageControlTypeExtensions
{
	public static string ToEnumString(this ERenderPlayerRoleMontageControlType value)
	{
		return value switch
		{
			ERenderPlayerRoleMontageControlType.Play => "Play", 
			ERenderPlayerRoleMontageControlType.Stop => "Stop", 
			_ => value.ToString(), 
		};
	}

	public static ERenderPlayerRoleMontageControlType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERenderPlayerRoleMontageControlType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERenderPlayerRoleMontageControlType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERenderPlayerRoleMontageControlType.Play;
			return false;
		}
		if (!(name == "Play"))
		{
			if (name == "Stop")
			{
				value = ERenderPlayerRoleMontageControlType.Stop;
				return true;
			}
			value = ERenderPlayerRoleMontageControlType.Play;
			return false;
		}
		value = ERenderPlayerRoleMontageControlType.Play;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Play", "Stop" };
	}

	public static ERenderPlayerRoleMontageControlType[] GetValues()
	{
		return new ERenderPlayerRoleMontageControlType[2]
		{
			ERenderPlayerRoleMontageControlType.Play,
			ERenderPlayerRoleMontageControlType.Stop
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Play", "Stop" };
	}
}
