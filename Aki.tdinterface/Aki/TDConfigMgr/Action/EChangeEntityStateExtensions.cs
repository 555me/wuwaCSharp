using System;

namespace Aki.TDConfigMgr.Action;

public static class EChangeEntityStateExtensions
{
	public static string ToEnumString(this EChangeEntityState value)
	{
		return value switch
		{
			EChangeEntityState.Directly => "Directly", 
			EChangeEntityState.BatchDirectly => "BatchDirectly", 
			EChangeEntityState.Loop => "Loop", 
			_ => value.ToString(), 
		};
	}

	public static EChangeEntityState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EChangeEntityState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EChangeEntityState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EChangeEntityState.Directly;
			return false;
		}
		switch (name)
		{
		case "Directly":
			value = EChangeEntityState.Directly;
			return true;
		case "BatchDirectly":
			value = EChangeEntityState.BatchDirectly;
			return true;
		case "Loop":
			value = EChangeEntityState.Loop;
			return true;
		default:
			value = EChangeEntityState.Directly;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Directly", "BatchDirectly", "Loop" };
	}

	public static EChangeEntityState[] GetValues()
	{
		return new EChangeEntityState[3]
		{
			EChangeEntityState.Directly,
			EChangeEntityState.BatchDirectly,
			EChangeEntityState.Loop
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Directly", "BatchDirectly", "Loop" };
	}
}
