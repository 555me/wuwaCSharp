using System;

namespace CSharpScript.Game.Module.VehicleStream;

public static class EObstructionCheckResultExtensions
{
	public static string ToEnumString(this EObstructionCheckResult value)
	{
		return value switch
		{
			EObstructionCheckResult.None => "None", 
			EObstructionCheckResult.TraceBlock => "TraceBlock", 
			EObstructionCheckResult.CheckPlayerBlock => "CheckPlayerBlock", 
			EObstructionCheckResult.SameRoadwayVehicleBlock => "SameRoadwayVehicleBlock", 
			EObstructionCheckResult.NextRoadwayVehicleBlock => "NextRoadwayVehicleBlock", 
			_ => value.ToString(), 
		};
	}

	public static EObstructionCheckResult FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EObstructionCheckResult 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EObstructionCheckResult value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EObstructionCheckResult.None;
			return false;
		}
		switch (name)
		{
		case "None":
			value = EObstructionCheckResult.None;
			return true;
		case "TraceBlock":
			value = EObstructionCheckResult.TraceBlock;
			return true;
		case "CheckPlayerBlock":
			value = EObstructionCheckResult.CheckPlayerBlock;
			return true;
		case "SameRoadwayVehicleBlock":
			value = EObstructionCheckResult.SameRoadwayVehicleBlock;
			return true;
		case "NextRoadwayVehicleBlock":
			value = EObstructionCheckResult.NextRoadwayVehicleBlock;
			return true;
		default:
			value = EObstructionCheckResult.None;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "None", "TraceBlock", "CheckPlayerBlock", "SameRoadwayVehicleBlock", "NextRoadwayVehicleBlock" };
	}

	public static EObstructionCheckResult[] GetValues()
	{
		return new EObstructionCheckResult[5]
		{
			EObstructionCheckResult.None,
			EObstructionCheckResult.TraceBlock,
			EObstructionCheckResult.CheckPlayerBlock,
			EObstructionCheckResult.SameRoadwayVehicleBlock,
			EObstructionCheckResult.NextRoadwayVehicleBlock
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "None", "TraceBlock", "CheckPlayerBlock", "SameRoadwayVehicleBlock", "NextRoadwayVehicleBlock" };
	}
}
