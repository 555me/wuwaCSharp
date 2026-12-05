using System;

namespace Aki.TDConfigMgr.Action;

public static class EMoveMotionExtensions
{
	public static string ToEnumString(this EMoveMotion value)
	{
		return value switch
		{
			EMoveMotion.UniformMotion => "UniformMotion", 
			EMoveMotion.VariableMotion => "VariableMotion", 
			_ => value.ToString(), 
		};
	}

	public static EMoveMotion FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMoveMotion 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMoveMotion value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMoveMotion.UniformMotion;
			return false;
		}
		if (!(name == "UniformMotion"))
		{
			if (name == "VariableMotion")
			{
				value = EMoveMotion.VariableMotion;
				return true;
			}
			value = EMoveMotion.UniformMotion;
			return false;
		}
		value = EMoveMotion.UniformMotion;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "UniformMotion", "VariableMotion" };
	}

	public static EMoveMotion[] GetValues()
	{
		return new EMoveMotion[2]
		{
			EMoveMotion.UniformMotion,
			EMoveMotion.VariableMotion
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "UniformMotion", "VariableMotion" };
	}
}
