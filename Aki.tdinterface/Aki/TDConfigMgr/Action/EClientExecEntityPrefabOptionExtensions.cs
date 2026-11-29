using System;

namespace Aki.TDConfigMgr.Action;

public static class EClientExecEntityPrefabOptionExtensions
{
	public static string ToEnumString(this EClientExecEntityPrefabOption value)
	{
		if (value == EClientExecEntityPrefabOption.ModifyPrefabParams)
		{
			return "ModifyPrefabParams";
		}
		return value.ToString();
	}

	public static EClientExecEntityPrefabOption FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EClientExecEntityPrefabOption 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EClientExecEntityPrefabOption value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EClientExecEntityPrefabOption.ModifyPrefabParams;
			return false;
		}
		if (name == "ModifyPrefabParams")
		{
			value = EClientExecEntityPrefabOption.ModifyPrefabParams;
			return true;
		}
		value = EClientExecEntityPrefabOption.ModifyPrefabParams;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "ModifyPrefabParams" };
	}

	public static EClientExecEntityPrefabOption[] GetValues()
	{
		return new EClientExecEntityPrefabOption[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "ModifyPrefabParams" };
	}
}
