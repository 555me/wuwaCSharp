using System;

namespace Aki.TDConfigMgr.Action;

public static class EElementalOpTypeExtensions
{
	public static string ToEnumString(this EElementalOpType value)
	{
		return value switch
		{
			EElementalOpType.Grant => "Grant", 
			EElementalOpType.Remove => "Remove", 
			_ => value.ToString(), 
		};
	}

	public static EElementalOpType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EElementalOpType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EElementalOpType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EElementalOpType.Grant;
			return false;
		}
		if (!(name == "Grant"))
		{
			if (name == "Remove")
			{
				value = EElementalOpType.Remove;
				return true;
			}
			value = EElementalOpType.Grant;
			return false;
		}
		value = EElementalOpType.Grant;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Grant", "Remove" };
	}

	public static EElementalOpType[] GetValues()
	{
		return new EElementalOpType[2]
		{
			EElementalOpType.Grant,
			EElementalOpType.Remove
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Grant", "Remove" };
	}
}
