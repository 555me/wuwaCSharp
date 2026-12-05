using System;

namespace Aki.TDConfigMgr.Action;

public static class EEntityDecorationTypeExtensions
{
	public static string ToEnumString(this EEntityDecorationType value)
	{
		return value switch
		{
			EEntityDecorationType.Add => "Add", 
			EEntityDecorationType.Remove => "Remove", 
			_ => value.ToString(), 
		};
	}

	public static EEntityDecorationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEntityDecorationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEntityDecorationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEntityDecorationType.Add;
			return false;
		}
		if (!(name == "Add"))
		{
			if (name == "Remove")
			{
				value = EEntityDecorationType.Remove;
				return true;
			}
			value = EEntityDecorationType.Add;
			return false;
		}
		value = EEntityDecorationType.Add;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Add", "Remove" };
	}

	public static EEntityDecorationType[] GetValues()
	{
		return new EEntityDecorationType[2]
		{
			EEntityDecorationType.Add,
			EEntityDecorationType.Remove
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Add", "Remove" };
	}
}
