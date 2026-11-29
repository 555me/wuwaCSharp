using System;

namespace Aki.TDConfigMgr.Action;

public static class EEditFlagExtensions
{
	public static string ToEnumString(this EEditFlag value)
	{
		return value switch
		{
			EEditFlag.Add => "新增", 
			EEditFlag.Modify => "修改", 
			EEditFlag.Delete => "删除", 
			_ => value.ToString(), 
		};
	}

	public static EEditFlag FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEditFlag 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEditFlag value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEditFlag.Add;
			return false;
		}
		switch (name)
		{
		case "新增":
			value = EEditFlag.Add;
			return true;
		case "修改":
			value = EEditFlag.Modify;
			return true;
		case "删除":
			value = EEditFlag.Delete;
			return true;
		default:
			value = EEditFlag.Add;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "新增", "修改", "删除" };
	}

	public static EEditFlag[] GetValues()
	{
		return new EEditFlag[3]
		{
			EEditFlag.Add,
			EEditFlag.Modify,
			EEditFlag.Delete
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Add", "Modify", "Delete" };
	}
}
