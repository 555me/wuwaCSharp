using System;

namespace Aki.TDConfigMgr.Action;

public static class EMonsterNpcInteractTypeExtensions
{
	public static string ToEnumString(this EMonsterNpcInteractType value)
	{
		if (value == EMonsterNpcInteractType.TriggerHook)
		{
			return "TriggerHook";
		}
		return value.ToString();
	}

	public static EMonsterNpcInteractType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMonsterNpcInteractType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMonsterNpcInteractType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMonsterNpcInteractType.TriggerHook;
			return false;
		}
		if (name == "TriggerHook")
		{
			value = EMonsterNpcInteractType.TriggerHook;
			return true;
		}
		value = EMonsterNpcInteractType.TriggerHook;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "TriggerHook" };
	}

	public static EMonsterNpcInteractType[] GetValues()
	{
		return new EMonsterNpcInteractType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "TriggerHook" };
	}
}
