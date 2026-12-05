using System;

namespace Aki.TDConfigMgr.Action;

public static class ETraceTracingGridTypeExtensions
{
	public static string ToEnumString(this ETraceTracingGridType value)
	{
		return value switch
		{
			ETraceTracingGridType.Block => "Block", 
			ETraceTracingGridType.Empty => "Empty", 
			ETraceTracingGridType.Chess1 => "Chess1", 
			ETraceTracingGridType.Chess2 => "Chess2", 
			ETraceTracingGridType.Chess3 => "Chess3", 
			_ => value.ToString(), 
		};
	}

	public static ETraceTracingGridType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETraceTracingGridType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETraceTracingGridType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETraceTracingGridType.Block;
			return false;
		}
		switch (name)
		{
		case "Block":
			value = ETraceTracingGridType.Block;
			return true;
		case "Empty":
			value = ETraceTracingGridType.Empty;
			return true;
		case "Chess1":
			value = ETraceTracingGridType.Chess1;
			return true;
		case "Chess2":
			value = ETraceTracingGridType.Chess2;
			return true;
		case "Chess3":
			value = ETraceTracingGridType.Chess3;
			return true;
		default:
			value = ETraceTracingGridType.Block;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Block", "Empty", "Chess1", "Chess2", "Chess3" };
	}

	public static ETraceTracingGridType[] GetValues()
	{
		return new ETraceTracingGridType[5]
		{
			ETraceTracingGridType.Block,
			ETraceTracingGridType.Empty,
			ETraceTracingGridType.Chess1,
			ETraceTracingGridType.Chess2,
			ETraceTracingGridType.Chess3
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Block", "Empty", "Chess1", "Chess2", "Chess3" };
	}
}
