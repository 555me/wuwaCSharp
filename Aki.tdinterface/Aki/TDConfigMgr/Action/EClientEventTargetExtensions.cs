using System;

namespace Aki.TDConfigMgr.Action;

public static class EClientEventTargetExtensions
{
	public static string ToEnumString(this EClientEventTarget value)
	{
		return value switch
		{
			EClientEventTarget.Self => "Self", 
			EClientEventTarget.Ui => "Ui", 
			_ => value.ToString(), 
		};
	}

	public static EClientEventTarget FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EClientEventTarget 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EClientEventTarget value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EClientEventTarget.Self;
			return false;
		}
		if (!(name == "Self"))
		{
			if (name == "Ui")
			{
				value = EClientEventTarget.Ui;
				return true;
			}
			value = EClientEventTarget.Self;
			return false;
		}
		value = EClientEventTarget.Self;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Self", "Ui" };
	}

	public static EClientEventTarget[] GetValues()
	{
		return new EClientEventTarget[2]
		{
			EClientEventTarget.Self,
			EClientEventTarget.Ui
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Self", "Ui" };
	}
}
