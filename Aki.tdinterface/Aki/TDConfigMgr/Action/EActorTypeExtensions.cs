using System;

namespace Aki.TDConfigMgr.Action;

public static class EActorTypeExtensions
{
	public static string ToEnumString(this EActorType value)
	{
		return value switch
		{
			EActorType.MeshActor => "MeshActor", 
			EActorType.SoundActor => "SoundActor", 
			EActorType.EffectActor => "EffectActor", 
			EActorType.TriggerVolume => "TriggerVolume", 
			EActorType.WorldPartitionTriggerVolumeWrapper => "WorldPartitionTriggerVolumeWrapper", 
			EActorType.LightsGroup => "LightsGroup", 
			EActorType.PPVolume => "PPVolume", 
			EActorType.CullDistanceVolume => "CullDistanceVolume", 
			EActorType.Skybox => "Skybox", 
			EActorType.FloatingActor => "FloatingActor", 
			EActorType.GpuNpc => "GpuNpc", 
			EActorType.ToonDepth => "ToonDepth", 
			EActorType.DecalActor => "DecalActor", 
			EActorType.NvClothPlacement => "NvClothPlacement", 
			EActorType.PhysicalActor => "PhysicalActor", 
			EActorType.SmartLightActor => "SmartLightActor", 
			EActorType.MediaPlayer => "MediaPlayer", 
			EActorType.KuroAttachGroupActor => "KuroAttachGroupActor", 
			EActorType.LoopTeleportVolume => "LoopTeleportVolume", 
			_ => value.ToString(), 
		};
	}

	public static EActorType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EActorType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EActorType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EActorType.MeshActor;
			return false;
		}
		switch (name)
		{
		case "MeshActor":
			value = EActorType.MeshActor;
			return true;
		case "SoundActor":
			value = EActorType.SoundActor;
			return true;
		case "EffectActor":
			value = EActorType.EffectActor;
			return true;
		case "TriggerVolume":
			value = EActorType.TriggerVolume;
			return true;
		case "WorldPartitionTriggerVolumeWrapper":
			value = EActorType.WorldPartitionTriggerVolumeWrapper;
			return true;
		case "LightsGroup":
			value = EActorType.LightsGroup;
			return true;
		case "PPVolume":
			value = EActorType.PPVolume;
			return true;
		case "CullDistanceVolume":
			value = EActorType.CullDistanceVolume;
			return true;
		case "Skybox":
			value = EActorType.Skybox;
			return true;
		case "FloatingActor":
			value = EActorType.FloatingActor;
			return true;
		case "GpuNpc":
			value = EActorType.GpuNpc;
			return true;
		case "ToonDepth":
			value = EActorType.ToonDepth;
			return true;
		case "DecalActor":
			value = EActorType.DecalActor;
			return true;
		case "NvClothPlacement":
			value = EActorType.NvClothPlacement;
			return true;
		case "PhysicalActor":
			value = EActorType.PhysicalActor;
			return true;
		case "SmartLightActor":
			value = EActorType.SmartLightActor;
			return true;
		case "MediaPlayer":
			value = EActorType.MediaPlayer;
			return true;
		case "KuroAttachGroupActor":
			value = EActorType.KuroAttachGroupActor;
			return true;
		case "LoopTeleportVolume":
			value = EActorType.LoopTeleportVolume;
			return true;
		default:
			value = EActorType.MeshActor;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[19]
		{
			"MeshActor", "SoundActor", "EffectActor", "TriggerVolume", "WorldPartitionTriggerVolumeWrapper", "LightsGroup", "PPVolume", "CullDistanceVolume", "Skybox", "FloatingActor",
			"GpuNpc", "ToonDepth", "DecalActor", "NvClothPlacement", "PhysicalActor", "SmartLightActor", "MediaPlayer", "KuroAttachGroupActor", "LoopTeleportVolume"
		};
	}

	public static EActorType[] GetValues()
	{
		return new EActorType[19]
		{
			EActorType.MeshActor,
			EActorType.SoundActor,
			EActorType.EffectActor,
			EActorType.TriggerVolume,
			EActorType.WorldPartitionTriggerVolumeWrapper,
			EActorType.LightsGroup,
			EActorType.PPVolume,
			EActorType.CullDistanceVolume,
			EActorType.Skybox,
			EActorType.FloatingActor,
			EActorType.GpuNpc,
			EActorType.ToonDepth,
			EActorType.DecalActor,
			EActorType.NvClothPlacement,
			EActorType.PhysicalActor,
			EActorType.SmartLightActor,
			EActorType.MediaPlayer,
			EActorType.KuroAttachGroupActor,
			EActorType.LoopTeleportVolume
		};
	}

	public static string[] GetNames()
	{
		return new string[19]
		{
			"MeshActor", "SoundActor", "EffectActor", "TriggerVolume", "WorldPartitionTriggerVolumeWrapper", "LightsGroup", "PPVolume", "CullDistanceVolume", "Skybox", "FloatingActor",
			"GpuNpc", "ToonDepth", "DecalActor", "NvClothPlacement", "PhysicalActor", "SmartLightActor", "MediaPlayer", "KuroAttachGroupActor", "LoopTeleportVolume"
		};
	}
}
