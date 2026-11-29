using System;

namespace Aki.TDConfigMgr.Action;

public static class EInfrastructureItemDeliveryTypeExtensions
{
	public static string ToEnumString(this EInfrastructureItemDeliveryType value)
	{
		return value switch
		{
			EInfrastructureItemDeliveryType.Observatory => "Observatory", 
			EInfrastructureItemDeliveryType.RoadBuild => "RoadBuild", 
			_ => value.ToString(), 
		};
	}

	public static EInfrastructureItemDeliveryType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInfrastructureItemDeliveryType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInfrastructureItemDeliveryType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInfrastructureItemDeliveryType.Observatory;
			return false;
		}
		if (!(name == "Observatory"))
		{
			if (name == "RoadBuild")
			{
				value = EInfrastructureItemDeliveryType.RoadBuild;
				return true;
			}
			value = EInfrastructureItemDeliveryType.Observatory;
			return false;
		}
		value = EInfrastructureItemDeliveryType.Observatory;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Observatory", "RoadBuild" };
	}

	public static EInfrastructureItemDeliveryType[] GetValues()
	{
		return new EInfrastructureItemDeliveryType[2]
		{
			EInfrastructureItemDeliveryType.Observatory,
			EInfrastructureItemDeliveryType.RoadBuild
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Observatory", "RoadBuild" };
	}
}
