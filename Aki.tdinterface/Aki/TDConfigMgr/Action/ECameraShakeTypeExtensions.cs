using System;

namespace Aki.TDConfigMgr.Action;

public static class ECameraShakeTypeExtensions
{
	public static string ToEnumString(this ECameraShakeType value)
	{
		return value switch
		{
			ECameraShakeType.Constant => "Constant", 
			ECameraShakeType.LinearOverRange => "LinearOverRange", 
			_ => value.ToString(), 
		};
	}

	public static ECameraShakeType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECameraShakeType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECameraShakeType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECameraShakeType.Constant;
			return false;
		}
		if (!(name == "Constant"))
		{
			if (name == "LinearOverRange")
			{
				value = ECameraShakeType.LinearOverRange;
				return true;
			}
			value = ECameraShakeType.Constant;
			return false;
		}
		value = ECameraShakeType.Constant;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Constant", "LinearOverRange" };
	}

	public static ECameraShakeType[] GetValues()
	{
		return new ECameraShakeType[2]
		{
			ECameraShakeType.Constant,
			ECameraShakeType.LinearOverRange
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Constant", "LinearOverRange" };
	}
}
