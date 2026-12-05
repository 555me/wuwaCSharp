using System;

namespace Aki.TDConfigMgr.Action;

public static class ENpcGroupSequenceBindingTypeExtensions
{
	public static string ToEnumString(this ENpcGroupSequenceBindingType value)
	{
		if (value == ENpcGroupSequenceBindingType.StaticEntity)
		{
			return "StaticEntity";
		}
		return value.ToString();
	}

	public static ENpcGroupSequenceBindingType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENpcGroupSequenceBindingType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENpcGroupSequenceBindingType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENpcGroupSequenceBindingType.StaticEntity;
			return false;
		}
		if (name == "StaticEntity")
		{
			value = ENpcGroupSequenceBindingType.StaticEntity;
			return true;
		}
		value = ENpcGroupSequenceBindingType.StaticEntity;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "StaticEntity" };
	}

	public static ENpcGroupSequenceBindingType[] GetValues()
	{
		return new ENpcGroupSequenceBindingType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "StaticEntity" };
	}
}
