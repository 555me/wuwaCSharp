using System;

public static class CharacterFootEffectComponent_EFootstepTextureExtensions
{
	public static string ToEnumString(this CharacterFootEffectComponent.EFootstepTexture value)
	{
		return value switch
		{
			CharacterFootEffectComponent.EFootstepTexture.DirtSurface => "DirtSurface", 
			CharacterFootEffectComponent.EFootstepTexture.ConcreteSurface => "ConcreteSurface", 
			CharacterFootEffectComponent.EFootstepTexture.GrassSurface => "GrassSurface", 
			CharacterFootEffectComponent.EFootstepTexture.MetalSheetSurface => "MetalSheetSurface", 
			CharacterFootEffectComponent.EFootstepTexture.MetalHardSurface => "MetalHardSurface", 
			CharacterFootEffectComponent.EFootstepTexture.WoodFloorSurface => "WoodFloorSurface", 
			CharacterFootEffectComponent.EFootstepTexture.WaterSurface => "WaterSurface", 
			CharacterFootEffectComponent.EFootstepTexture.FabricSurface => "FabricSurface", 
			CharacterFootEffectComponent.EFootstepTexture.SandSurface => "SandSurface", 
			CharacterFootEffectComponent.EFootstepTexture.IceSurface => "IceSurface", 
			CharacterFootEffectComponent.EFootstepTexture.SnowSurface => "SnowSurface", 
			CharacterFootEffectComponent.EFootstepTexture.VoicelessSurface => "VoicelessSurface", 
			_ => value.ToString(), 
		};
	}

	public static CharacterFootEffectComponent.EFootstepTexture FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 CharacterFootEffectComponent.EFootstepTexture 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out CharacterFootEffectComponent.EFootstepTexture value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = CharacterFootEffectComponent.EFootstepTexture.DirtSurface;
			return false;
		}
		switch (name)
		{
		case "DirtSurface":
			value = CharacterFootEffectComponent.EFootstepTexture.DirtSurface;
			return true;
		case "ConcreteSurface":
			value = CharacterFootEffectComponent.EFootstepTexture.ConcreteSurface;
			return true;
		case "GrassSurface":
			value = CharacterFootEffectComponent.EFootstepTexture.GrassSurface;
			return true;
		case "MetalSheetSurface":
			value = CharacterFootEffectComponent.EFootstepTexture.MetalSheetSurface;
			return true;
		case "MetalHardSurface":
			value = CharacterFootEffectComponent.EFootstepTexture.MetalHardSurface;
			return true;
		case "WoodFloorSurface":
			value = CharacterFootEffectComponent.EFootstepTexture.WoodFloorSurface;
			return true;
		case "WaterSurface":
			value = CharacterFootEffectComponent.EFootstepTexture.WaterSurface;
			return true;
		case "FabricSurface":
			value = CharacterFootEffectComponent.EFootstepTexture.FabricSurface;
			return true;
		case "SandSurface":
			value = CharacterFootEffectComponent.EFootstepTexture.SandSurface;
			return true;
		case "IceSurface":
			value = CharacterFootEffectComponent.EFootstepTexture.IceSurface;
			return true;
		case "SnowSurface":
			value = CharacterFootEffectComponent.EFootstepTexture.SnowSurface;
			return true;
		case "VoicelessSurface":
			value = CharacterFootEffectComponent.EFootstepTexture.VoicelessSurface;
			return true;
		default:
			value = CharacterFootEffectComponent.EFootstepTexture.DirtSurface;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[12]
		{
			"DirtSurface", "ConcreteSurface", "GrassSurface", "MetalSheetSurface", "MetalHardSurface", "WoodFloorSurface", "WaterSurface", "FabricSurface", "SandSurface", "IceSurface",
			"SnowSurface", "VoicelessSurface"
		};
	}

	public static CharacterFootEffectComponent.EFootstepTexture[] GetValues()
	{
		return new CharacterFootEffectComponent.EFootstepTexture[12]
		{
			CharacterFootEffectComponent.EFootstepTexture.DirtSurface,
			CharacterFootEffectComponent.EFootstepTexture.ConcreteSurface,
			CharacterFootEffectComponent.EFootstepTexture.GrassSurface,
			CharacterFootEffectComponent.EFootstepTexture.MetalSheetSurface,
			CharacterFootEffectComponent.EFootstepTexture.MetalHardSurface,
			CharacterFootEffectComponent.EFootstepTexture.WoodFloorSurface,
			CharacterFootEffectComponent.EFootstepTexture.WaterSurface,
			CharacterFootEffectComponent.EFootstepTexture.FabricSurface,
			CharacterFootEffectComponent.EFootstepTexture.SandSurface,
			CharacterFootEffectComponent.EFootstepTexture.IceSurface,
			CharacterFootEffectComponent.EFootstepTexture.SnowSurface,
			CharacterFootEffectComponent.EFootstepTexture.VoicelessSurface
		};
	}

	public static string[] GetNames()
	{
		return new string[12]
		{
			"DirtSurface", "ConcreteSurface", "GrassSurface", "MetalSheetSurface", "MetalHardSurface", "WoodFloorSurface", "WaterSurface", "FabricSurface", "SandSurface", "IceSurface",
			"SnowSurface", "VoicelessSurface"
		};
	}
}
