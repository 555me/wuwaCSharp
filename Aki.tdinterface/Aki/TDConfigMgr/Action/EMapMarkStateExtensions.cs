using System;

namespace Aki.TDConfigMgr.Action;

public static class EMapMarkStateExtensions
{
	public static string ToEnumString(this EMapMarkState value)
	{
		return value switch
		{
			EMapMarkState.Show => "Show", 
			EMapMarkState.Hide => "Hide", 
			EMapMarkState.Disable => "Disable", 
			_ => value.ToString(), 
		};
	}

	public static EMapMarkState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMapMarkState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMapMarkState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMapMarkState.Show;
			return false;
		}
		switch (name)
		{
		case "Show":
			value = EMapMarkState.Show;
			return true;
		case "Hide":
			value = EMapMarkState.Hide;
			return true;
		case "Disable":
			value = EMapMarkState.Disable;
			return true;
		default:
			value = EMapMarkState.Show;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Show", "Hide", "Disable" };
	}

	public static EMapMarkState[] GetValues()
	{
		return new EMapMarkState[3]
		{
			EMapMarkState.Show,
			EMapMarkState.Hide,
			EMapMarkState.Disable
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Show", "Hide", "Disable" };
	}
}
