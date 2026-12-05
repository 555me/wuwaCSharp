using System;

namespace Aki.TDConfigMgr.Action;

public static class EInteractOptionExtensions
{
	public static string ToEnumString(this EInteractOption value)
	{
		return value switch
		{
			EInteractOption.Flow => "Flow", 
			EInteractOption.Actions => "Actions", 
			_ => value.ToString(), 
		};
	}

	public static EInteractOption FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInteractOption 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInteractOption value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInteractOption.Flow;
			return false;
		}
		if (!(name == "Flow"))
		{
			if (name == "Actions")
			{
				value = EInteractOption.Actions;
				return true;
			}
			value = EInteractOption.Flow;
			return false;
		}
		value = EInteractOption.Flow;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Flow", "Actions" };
	}

	public static EInteractOption[] GetValues()
	{
		return new EInteractOption[2]
		{
			EInteractOption.Flow,
			EInteractOption.Actions
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Flow", "Actions" };
	}
}
