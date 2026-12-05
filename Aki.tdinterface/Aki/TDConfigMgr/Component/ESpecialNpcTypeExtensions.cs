using System;

namespace Aki.TDConfigMgr.Component;

public static class ESpecialNpcTypeExtensions
{
	public static string ToEnumString(this ESpecialNpcType value)
	{
		if (value == ESpecialNpcType.BaseRoleNpc)
		{
			return "BaseRoleNpc";
		}
		return value.ToString();
	}

	public static ESpecialNpcType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESpecialNpcType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESpecialNpcType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESpecialNpcType.BaseRoleNpc;
			return false;
		}
		if (name == "BaseRoleNpc")
		{
			value = ESpecialNpcType.BaseRoleNpc;
			return true;
		}
		value = ESpecialNpcType.BaseRoleNpc;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "BaseRoleNpc" };
	}

	public static ESpecialNpcType[] GetValues()
	{
		return new ESpecialNpcType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "BaseRoleNpc" };
	}
}
