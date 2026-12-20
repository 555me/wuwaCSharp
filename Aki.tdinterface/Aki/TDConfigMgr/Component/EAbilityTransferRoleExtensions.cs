using System;

namespace Aki.TDConfigMgr.Component;

public static class EAbilityTransferRoleExtensions
{
	public static string ToEnumString(this EAbilityTransferRole value)
	{
		return value switch
		{
			EAbilityTransferRole.Producer => "Producer", 
			EAbilityTransferRole.Consumer => "Consumer", 
			_ => value.ToString(), 
		};
	}

	public static EAbilityTransferRole FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAbilityTransferRole 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAbilityTransferRole value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAbilityTransferRole.Producer;
			return false;
		}
		if (!(name == "Producer"))
		{
			if (name == "Consumer")
			{
				value = EAbilityTransferRole.Consumer;
				return true;
			}
			value = EAbilityTransferRole.Producer;
			return false;
		}
		value = EAbilityTransferRole.Producer;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Producer", "Consumer" };
	}

	public static EAbilityTransferRole[] GetValues()
	{
		return new EAbilityTransferRole[2]
		{
			EAbilityTransferRole.Producer,
			EAbilityTransferRole.Consumer
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Producer", "Consumer" };
	}
}
