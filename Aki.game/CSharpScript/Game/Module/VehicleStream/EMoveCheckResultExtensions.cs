using System;

namespace CSharpScript.Game.Module.VehicleStream;

public static class EMoveCheckResultExtensions
{
	public static string ToEnumString(this EMoveCheckResult value)
	{
		return value switch
		{
			EMoveCheckResult.None => "None", 
			EMoveCheckResult.TraceBlock => "TraceBlock", 
			EMoveCheckResult.CheckPlayerBlock => "CheckPlayerBlock", 
			EMoveCheckResult.SameRoadwayVehicleBlock => "SameRoadwayVehicleBlock", 
			EMoveCheckResult.NextRoadwayVehicleBlock => "NextRoadwayVehicleBlock", 
			EMoveCheckResult.Intersection => "Intersection", 
			EMoveCheckResult.CrossPlayer => "CrossPlayer", 
			EMoveCheckResult.CrossSameRoadwayVehicle => "CrossSameRoadwayVehicle", 
			EMoveCheckResult.CrossNextRoadwayVehicle => "CrossNextRoadwayVehicle", 
			EMoveCheckResult.HeadOverRoadOnWaitIntersection => "HeadOverRoadOnWaitIntersection", 
			_ => value.ToString(), 
		};
	}

	public static EMoveCheckResult FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMoveCheckResult 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMoveCheckResult value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMoveCheckResult.None;
			return false;
		}
		switch (name)
		{
		case "None":
			value = EMoveCheckResult.None;
			return true;
		case "TraceBlock":
			value = EMoveCheckResult.TraceBlock;
			return true;
		case "CheckPlayerBlock":
			value = EMoveCheckResult.CheckPlayerBlock;
			return true;
		case "SameRoadwayVehicleBlock":
			value = EMoveCheckResult.SameRoadwayVehicleBlock;
			return true;
		case "NextRoadwayVehicleBlock":
			value = EMoveCheckResult.NextRoadwayVehicleBlock;
			return true;
		case "Intersection":
			value = EMoveCheckResult.Intersection;
			return true;
		case "CrossPlayer":
			value = EMoveCheckResult.CrossPlayer;
			return true;
		case "CrossSameRoadwayVehicle":
			value = EMoveCheckResult.CrossSameRoadwayVehicle;
			return true;
		case "CrossNextRoadwayVehicle":
			value = EMoveCheckResult.CrossNextRoadwayVehicle;
			return true;
		case "HeadOverRoadOnWaitIntersection":
			value = EMoveCheckResult.HeadOverRoadOnWaitIntersection;
			return true;
		default:
			value = EMoveCheckResult.None;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[10] { "None", "TraceBlock", "CheckPlayerBlock", "SameRoadwayVehicleBlock", "NextRoadwayVehicleBlock", "Intersection", "CrossPlayer", "CrossSameRoadwayVehicle", "CrossNextRoadwayVehicle", "HeadOverRoadOnWaitIntersection" };
	}

	public static EMoveCheckResult[] GetValues()
	{
		return new EMoveCheckResult[10]
		{
			EMoveCheckResult.None,
			EMoveCheckResult.TraceBlock,
			EMoveCheckResult.CheckPlayerBlock,
			EMoveCheckResult.SameRoadwayVehicleBlock,
			EMoveCheckResult.NextRoadwayVehicleBlock,
			EMoveCheckResult.Intersection,
			EMoveCheckResult.CrossPlayer,
			EMoveCheckResult.CrossSameRoadwayVehicle,
			EMoveCheckResult.CrossNextRoadwayVehicle,
			EMoveCheckResult.HeadOverRoadOnWaitIntersection
		};
	}

	public static string[] GetNames()
	{
		return new string[10] { "None", "TraceBlock", "CheckPlayerBlock", "SameRoadwayVehicleBlock", "NextRoadwayVehicleBlock", "Intersection", "CrossPlayer", "CrossSameRoadwayVehicle", "CrossNextRoadwayVehicle", "HeadOverRoadOnWaitIntersection" };
	}
}
