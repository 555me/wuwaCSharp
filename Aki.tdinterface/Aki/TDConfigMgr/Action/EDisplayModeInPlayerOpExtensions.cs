using System;

namespace Aki.TDConfigMgr.Action;

public static class EDisplayModeInPlayerOpExtensions
{
	public static string ToEnumString(this EDisplayModeInPlayerOp value)
	{
		return value switch
		{
			EDisplayModeInPlayerOp.ShowUi => "ShowUi", 
			EDisplayModeInPlayerOp.HideUi => "HideUi", 
			_ => value.ToString(), 
		};
	}

	public static EDisplayModeInPlayerOp FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDisplayModeInPlayerOp 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDisplayModeInPlayerOp value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDisplayModeInPlayerOp.ShowUi;
			return false;
		}
		if (!(name == "ShowUi"))
		{
			if (name == "HideUi")
			{
				value = EDisplayModeInPlayerOp.HideUi;
				return true;
			}
			value = EDisplayModeInPlayerOp.ShowUi;
			return false;
		}
		value = EDisplayModeInPlayerOp.ShowUi;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ShowUi", "HideUi" };
	}

	public static EDisplayModeInPlayerOp[] GetValues()
	{
		return new EDisplayModeInPlayerOp[2]
		{
			EDisplayModeInPlayerOp.ShowUi,
			EDisplayModeInPlayerOp.HideUi
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ShowUi", "HideUi" };
	}
}
