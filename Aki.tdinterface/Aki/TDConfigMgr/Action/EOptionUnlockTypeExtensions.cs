using System;

namespace Aki.TDConfigMgr.Action;

public static class EOptionUnlockTypeExtensions
{
	public static string ToEnumString(this EOptionUnlockType value)
	{
		return value switch
		{
			EOptionUnlockType.OnMecha => "OnMecha", 
			EOptionUnlockType.OnMechaJetFlight => "OnMechaJetFlight", 
			EOptionUnlockType.InWater => "InWater", 
			EOptionUnlockType.OnWaterSurfaceSwimming => "OnWaterSurfaceSwimming", 
			_ => value.ToString(), 
		};
	}

	public static EOptionUnlockType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EOptionUnlockType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EOptionUnlockType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EOptionUnlockType.OnMecha;
			return false;
		}
		switch (name)
		{
		case "OnMecha":
			value = EOptionUnlockType.OnMecha;
			return true;
		case "OnMechaJetFlight":
			value = EOptionUnlockType.OnMechaJetFlight;
			return true;
		case "InWater":
			value = EOptionUnlockType.InWater;
			return true;
		case "OnWaterSurfaceSwimming":
			value = EOptionUnlockType.OnWaterSurfaceSwimming;
			return true;
		default:
			value = EOptionUnlockType.OnMecha;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "OnMecha", "OnMechaJetFlight", "InWater", "OnWaterSurfaceSwimming" };
	}

	public static EOptionUnlockType[] GetValues()
	{
		return new EOptionUnlockType[4]
		{
			EOptionUnlockType.OnMecha,
			EOptionUnlockType.OnMechaJetFlight,
			EOptionUnlockType.InWater,
			EOptionUnlockType.OnWaterSurfaceSwimming
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "OnMecha", "OnMechaJetFlight", "InWater", "OnWaterSurfaceSwimming" };
	}
}
