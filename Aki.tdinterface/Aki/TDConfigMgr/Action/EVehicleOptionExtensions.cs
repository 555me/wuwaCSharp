using System;

namespace Aki.TDConfigMgr.Action;

public static class EVehicleOptionExtensions
{
	public static string ToEnumString(this EVehicleOption value)
	{
		return value switch
		{
			EVehicleOption.EnterVehicle => "EnterVehicle", 
			EVehicleOption.ExitVehicle => "ExitVehicle", 
			EVehicleOption.GongduolaWaterfallClimbing => "GongduolaWaterfallClimbing", 
			_ => value.ToString(), 
		};
	}

	public static EVehicleOption FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVehicleOption 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVehicleOption value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVehicleOption.EnterVehicle;
			return false;
		}
		switch (name)
		{
		case "EnterVehicle":
			value = EVehicleOption.EnterVehicle;
			return true;
		case "ExitVehicle":
			value = EVehicleOption.ExitVehicle;
			return true;
		case "GongduolaWaterfallClimbing":
			value = EVehicleOption.GongduolaWaterfallClimbing;
			return true;
		default:
			value = EVehicleOption.EnterVehicle;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "EnterVehicle", "ExitVehicle", "GongduolaWaterfallClimbing" };
	}

	public static EVehicleOption[] GetValues()
	{
		return new EVehicleOption[3]
		{
			EVehicleOption.EnterVehicle,
			EVehicleOption.ExitVehicle,
			EVehicleOption.GongduolaWaterfallClimbing
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "EnterVehicle", "ExitVehicle", "GongduolaWaterfallClimbing" };
	}
}
