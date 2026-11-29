using System;

namespace Aki.TDConfigMgr.Component;

public static class EStreamingSourceModeExtensions
{
	public static string ToEnumString(this EStreamingSourceMode value)
	{
		return value switch
		{
			EStreamingSourceMode.Fixed => "Fixed", 
			EStreamingSourceMode.Conditional => "Conditional", 
			_ => value.ToString(), 
		};
	}

	public static EStreamingSourceMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EStreamingSourceMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EStreamingSourceMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EStreamingSourceMode.Fixed;
			return false;
		}
		if (!(name == "Fixed"))
		{
			if (name == "Conditional")
			{
				value = EStreamingSourceMode.Conditional;
				return true;
			}
			value = EStreamingSourceMode.Fixed;
			return false;
		}
		value = EStreamingSourceMode.Fixed;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Fixed", "Conditional" };
	}

	public static EStreamingSourceMode[] GetValues()
	{
		return new EStreamingSourceMode[2]
		{
			EStreamingSourceMode.Fixed,
			EStreamingSourceMode.Conditional
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Fixed", "Conditional" };
	}
}
