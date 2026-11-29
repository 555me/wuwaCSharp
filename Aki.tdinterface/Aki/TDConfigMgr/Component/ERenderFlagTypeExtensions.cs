using System;

namespace Aki.TDConfigMgr.Component;

public static class ERenderFlagTypeExtensions
{
	public static string ToEnumString(this ERenderFlagType value)
	{
		return value switch
		{
			ERenderFlagType.Fog => "Fog", 
			ERenderFlagType.Atmosphere => "Atmosphere", 
			ERenderFlagType.InstancedFoliage => "InstancedFoliage", 
			ERenderFlagType.InstancedGrass => "InstancedGrass", 
			ERenderFlagType.VolumetricFog => "VolumetricFog", 
			ERenderFlagType.PostProcessing => "PostProcessing", 
			_ => value.ToString(), 
		};
	}

	public static ERenderFlagType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERenderFlagType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERenderFlagType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERenderFlagType.Fog;
			return false;
		}
		switch (name)
		{
		case "Fog":
			value = ERenderFlagType.Fog;
			return true;
		case "Atmosphere":
			value = ERenderFlagType.Atmosphere;
			return true;
		case "InstancedFoliage":
			value = ERenderFlagType.InstancedFoliage;
			return true;
		case "InstancedGrass":
			value = ERenderFlagType.InstancedGrass;
			return true;
		case "VolumetricFog":
			value = ERenderFlagType.VolumetricFog;
			return true;
		case "PostProcessing":
			value = ERenderFlagType.PostProcessing;
			return true;
		default:
			value = ERenderFlagType.Fog;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "Fog", "Atmosphere", "InstancedFoliage", "InstancedGrass", "VolumetricFog", "PostProcessing" };
	}

	public static ERenderFlagType[] GetValues()
	{
		return new ERenderFlagType[6]
		{
			ERenderFlagType.Fog,
			ERenderFlagType.Atmosphere,
			ERenderFlagType.InstancedFoliage,
			ERenderFlagType.InstancedGrass,
			ERenderFlagType.VolumetricFog,
			ERenderFlagType.PostProcessing
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "Fog", "Atmosphere", "InstancedFoliage", "InstancedGrass", "VolumetricFog", "PostProcessing" };
	}
}
