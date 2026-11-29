using System;

namespace Aki.TDConfigMgr.Component;

public static class EInteractEntityPartBindTypeExtensions
{
	public static string ToEnumString(this EInteractEntityPartBindType value)
	{
		return value switch
		{
			EInteractEntityPartBindType.Prefab => "Prefab", 
			EInteractEntityPartBindType.Model => "Model", 
			_ => value.ToString(), 
		};
	}

	public static EInteractEntityPartBindType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInteractEntityPartBindType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInteractEntityPartBindType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInteractEntityPartBindType.Prefab;
			return false;
		}
		if (!(name == "Prefab"))
		{
			if (name == "Model")
			{
				value = EInteractEntityPartBindType.Model;
				return true;
			}
			value = EInteractEntityPartBindType.Prefab;
			return false;
		}
		value = EInteractEntityPartBindType.Prefab;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Prefab", "Model" };
	}

	public static EInteractEntityPartBindType[] GetValues()
	{
		return new EInteractEntityPartBindType[2]
		{
			EInteractEntityPartBindType.Prefab,
			EInteractEntityPartBindType.Model
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Prefab", "Model" };
	}
}
