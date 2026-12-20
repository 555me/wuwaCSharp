using System;

public static class EBpTypeNameExtensions
{
	public static string ToEnumString(this EBpTypeName value)
	{
		return value switch
		{
			EBpTypeName.DataTableUtil_C => "DataTableUtil_C", 
			EBpTypeName.BP_SequenceData_C => "BP_SequenceData_C", 
			EBpTypeName.BP_EventManager_C => "BP_EventManager_C", 
			EBpTypeName.BP_GlobalGI_C => "BP_GlobalGI_C", 
			EBpTypeName.NinjaLive_C => "NinjaLive_C", 
			EBpTypeName.SModelConfig => "SModelConfig", 
			EBpTypeName.BP_Fx_WayFinding_C => "BP_Fx_WayFinding_C", 
			EBpTypeName.BP_CloudFuBen_C => "BP_CloudFuBen_C", 
			EBpTypeName.BPL_BulletPreview => "BPL_BulletPreview_C", 
			EBpTypeName.BP_KuroDestructibleActor_Stone_C => "BP_KuroDestructibleActor_Stone_C", 
			EBpTypeName.BP_KuroTrackTargetWhileRotate_C => "BP_KuroTrackTargetWhileRotate_C", 
			EBpTypeName.BP_FollowShooterDeadEyeConfig_C => "BP_FollowShooterDeadEyeConfig_C", 
			EBpTypeName.PDA_JellyfishReturnLevelConfigData_C => "PDA_JellyfishReturnLevelConfigData_C", 
			EBpTypeName.PDA_FlowerSeaEscapeConfigData_C => "PDA_FlowerSeaEscapeConfigData_C", 
			EBpTypeName.PDA_BubbleBarrierConfig_C => "PDA_BubbleBarrierConfig_C", 
			EBpTypeName.BP_PhotoCameraConfig_C => "BP_PhotoCameraConfig_C", 
			EBpTypeName.BP_KuroMotorcycleFreezeWaterComponent_C => "BP_KuroMotorcycleFreezeWaterComponent_C", 
			EBpTypeName.BP_KuroMasterSeqEvent_C => "BP_KuroMasterSeqEvent_C", 
			EBpTypeName.EffectModelPostProcess_C => "EffectModelPostProcess_C", 
			EBpTypeName.PD_CharacterControllerData_C => "PD_CharacterControllerData_C", 
			EBpTypeName.Bp_Tetris_C => "Bp_Tetris_C", 
			EBpTypeName.BP_FindSunSpiritGlobalConfig_C => "BP_FindSunSpiritGlobalConfig_C", 
			EBpTypeName.BP_Fever_Bar_C => "BP_Fever_Bar_C", 
			EBpTypeName.MediaPlayForModel_Special_C => "MediaPlayForModel_Special_C", 
			EBpTypeName.BP_WuWaGo_C => "BP_WuWaGo_C", 
			EBpTypeName.BP_WuWaGo_LandBox_C => "BP_WuWaGo_LandBox_C", 
			EBpTypeName.BP_WuWaGo_WallBox_C => "BP_WuWaGo_WallBox_C", 
			EBpTypeName.BP_DollGrabMachineGlobalConfig_C => "BP_DollGrabMachineGlobalConfig_C", 
			EBpTypeName.BP_DartsGameplayConfig_C => "BP_DartsGameplayConfig_C", 
			EBpTypeName.BP_ZoneFollowCameraController_C => "BP_ZoneFollowCameraController_C", 
			EBpTypeName.BP_PlayerElementalCasketConfig_C => "BP_PlayerElementalCasketConfig_C", 
			EBpTypeName.BP_GiantSystem_C => "BP_GiantSystem_C", 
			EBpTypeName.ABP_GhostTitan_C => "ABP_GhostTitan_C", 
			EBpTypeName.BP_PianoGameplaySetting_C => "BP_PianoGameplaySetting_C", 
			EBpTypeName.BP_SplineScatter_C => "BP_SplineScatter_C", 
			EBpTypeName.BP_SceneUiAnchor_C => "BP_SceneUiAnchor_C", 
			EBpTypeName.BP_PlayerFollowerChairConfig_C => "BP_PlayerFollowerChairConfig_C", 
			_ => value.ToString(), 
		};
	}

	public static EBpTypeName FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBpTypeName 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBpTypeName value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBpTypeName.DataTableUtil_C;
			return false;
		}
		switch (name)
		{
		case "DataTableUtil_C":
			value = EBpTypeName.DataTableUtil_C;
			return true;
		case "BP_SequenceData_C":
			value = EBpTypeName.BP_SequenceData_C;
			return true;
		case "BP_EventManager_C":
			value = EBpTypeName.BP_EventManager_C;
			return true;
		case "BP_GlobalGI_C":
			value = EBpTypeName.BP_GlobalGI_C;
			return true;
		case "NinjaLive_C":
			value = EBpTypeName.NinjaLive_C;
			return true;
		case "SModelConfig":
			value = EBpTypeName.SModelConfig;
			return true;
		case "BP_Fx_WayFinding_C":
			value = EBpTypeName.BP_Fx_WayFinding_C;
			return true;
		case "BP_CloudFuBen_C":
			value = EBpTypeName.BP_CloudFuBen_C;
			return true;
		case "BPL_BulletPreview_C":
			value = EBpTypeName.BPL_BulletPreview;
			return true;
		case "BP_KuroDestructibleActor_Stone_C":
			value = EBpTypeName.BP_KuroDestructibleActor_Stone_C;
			return true;
		case "BP_KuroTrackTargetWhileRotate_C":
			value = EBpTypeName.BP_KuroTrackTargetWhileRotate_C;
			return true;
		case "BP_FollowShooterDeadEyeConfig_C":
			value = EBpTypeName.BP_FollowShooterDeadEyeConfig_C;
			return true;
		case "PDA_JellyfishReturnLevelConfigData_C":
			value = EBpTypeName.PDA_JellyfishReturnLevelConfigData_C;
			return true;
		case "PDA_FlowerSeaEscapeConfigData_C":
			value = EBpTypeName.PDA_FlowerSeaEscapeConfigData_C;
			return true;
		case "PDA_BubbleBarrierConfig_C":
			value = EBpTypeName.PDA_BubbleBarrierConfig_C;
			return true;
		case "BP_PhotoCameraConfig_C":
			value = EBpTypeName.BP_PhotoCameraConfig_C;
			return true;
		case "BP_KuroMotorcycleFreezeWaterComponent_C":
			value = EBpTypeName.BP_KuroMotorcycleFreezeWaterComponent_C;
			return true;
		case "BP_KuroMasterSeqEvent_C":
			value = EBpTypeName.BP_KuroMasterSeqEvent_C;
			return true;
		case "EffectModelPostProcess_C":
			value = EBpTypeName.EffectModelPostProcess_C;
			return true;
		case "PD_CharacterControllerData_C":
			value = EBpTypeName.PD_CharacterControllerData_C;
			return true;
		case "Bp_Tetris_C":
			value = EBpTypeName.Bp_Tetris_C;
			return true;
		case "BP_FindSunSpiritGlobalConfig_C":
			value = EBpTypeName.BP_FindSunSpiritGlobalConfig_C;
			return true;
		case "BP_Fever_Bar_C":
			value = EBpTypeName.BP_Fever_Bar_C;
			return true;
		case "MediaPlayForModel_Special_C":
			value = EBpTypeName.MediaPlayForModel_Special_C;
			return true;
		case "BP_WuWaGo_C":
			value = EBpTypeName.BP_WuWaGo_C;
			return true;
		case "BP_WuWaGo_LandBox_C":
			value = EBpTypeName.BP_WuWaGo_LandBox_C;
			return true;
		case "BP_WuWaGo_WallBox_C":
			value = EBpTypeName.BP_WuWaGo_WallBox_C;
			return true;
		case "BP_DollGrabMachineGlobalConfig_C":
			value = EBpTypeName.BP_DollGrabMachineGlobalConfig_C;
			return true;
		case "BP_DartsGameplayConfig_C":
			value = EBpTypeName.BP_DartsGameplayConfig_C;
			return true;
		case "BP_ZoneFollowCameraController_C":
			value = EBpTypeName.BP_ZoneFollowCameraController_C;
			return true;
		case "BP_PlayerElementalCasketConfig_C":
			value = EBpTypeName.BP_PlayerElementalCasketConfig_C;
			return true;
		case "BP_GiantSystem_C":
			value = EBpTypeName.BP_GiantSystem_C;
			return true;
		case "ABP_GhostTitan_C":
			value = EBpTypeName.ABP_GhostTitan_C;
			return true;
		case "BP_PianoGameplaySetting_C":
			value = EBpTypeName.BP_PianoGameplaySetting_C;
			return true;
		case "BP_SplineScatter_C":
			value = EBpTypeName.BP_SplineScatter_C;
			return true;
		case "BP_SceneUiAnchor_C":
			value = EBpTypeName.BP_SceneUiAnchor_C;
			return true;
		case "BP_PlayerFollowerChairConfig_C":
			value = EBpTypeName.BP_PlayerFollowerChairConfig_C;
			return true;
		default:
			value = EBpTypeName.DataTableUtil_C;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[37]
		{
			"DataTableUtil_C", "BP_SequenceData_C", "BP_EventManager_C", "BP_GlobalGI_C", "NinjaLive_C", "SModelConfig", "BP_Fx_WayFinding_C", "BP_CloudFuBen_C", "BPL_BulletPreview_C", "BP_KuroDestructibleActor_Stone_C",
			"BP_KuroTrackTargetWhileRotate_C", "BP_FollowShooterDeadEyeConfig_C", "PDA_JellyfishReturnLevelConfigData_C", "PDA_FlowerSeaEscapeConfigData_C", "PDA_BubbleBarrierConfig_C", "BP_PhotoCameraConfig_C", "BP_KuroMotorcycleFreezeWaterComponent_C", "BP_KuroMasterSeqEvent_C", "EffectModelPostProcess_C", "PD_CharacterControllerData_C",
			"Bp_Tetris_C", "BP_FindSunSpiritGlobalConfig_C", "BP_Fever_Bar_C", "MediaPlayForModel_Special_C", "BP_WuWaGo_C", "BP_WuWaGo_LandBox_C", "BP_WuWaGo_WallBox_C", "BP_DollGrabMachineGlobalConfig_C", "BP_DartsGameplayConfig_C", "BP_ZoneFollowCameraController_C",
			"BP_PlayerElementalCasketConfig_C", "BP_GiantSystem_C", "ABP_GhostTitan_C", "BP_PianoGameplaySetting_C", "BP_SplineScatter_C", "BP_SceneUiAnchor_C", "BP_PlayerFollowerChairConfig_C"
		};
	}

	public static EBpTypeName[] GetValues()
	{
		return new EBpTypeName[37]
		{
			EBpTypeName.DataTableUtil_C,
			EBpTypeName.BP_SequenceData_C,
			EBpTypeName.BP_EventManager_C,
			EBpTypeName.BP_GlobalGI_C,
			EBpTypeName.NinjaLive_C,
			EBpTypeName.SModelConfig,
			EBpTypeName.BP_Fx_WayFinding_C,
			EBpTypeName.BP_CloudFuBen_C,
			EBpTypeName.BPL_BulletPreview,
			EBpTypeName.BP_KuroDestructibleActor_Stone_C,
			EBpTypeName.BP_KuroTrackTargetWhileRotate_C,
			EBpTypeName.BP_FollowShooterDeadEyeConfig_C,
			EBpTypeName.PDA_JellyfishReturnLevelConfigData_C,
			EBpTypeName.PDA_FlowerSeaEscapeConfigData_C,
			EBpTypeName.PDA_BubbleBarrierConfig_C,
			EBpTypeName.BP_PhotoCameraConfig_C,
			EBpTypeName.BP_KuroMotorcycleFreezeWaterComponent_C,
			EBpTypeName.BP_KuroMasterSeqEvent_C,
			EBpTypeName.EffectModelPostProcess_C,
			EBpTypeName.PD_CharacterControllerData_C,
			EBpTypeName.Bp_Tetris_C,
			EBpTypeName.BP_FindSunSpiritGlobalConfig_C,
			EBpTypeName.BP_Fever_Bar_C,
			EBpTypeName.MediaPlayForModel_Special_C,
			EBpTypeName.BP_WuWaGo_C,
			EBpTypeName.BP_WuWaGo_LandBox_C,
			EBpTypeName.BP_WuWaGo_WallBox_C,
			EBpTypeName.BP_DollGrabMachineGlobalConfig_C,
			EBpTypeName.BP_DartsGameplayConfig_C,
			EBpTypeName.BP_ZoneFollowCameraController_C,
			EBpTypeName.BP_PlayerElementalCasketConfig_C,
			EBpTypeName.BP_GiantSystem_C,
			EBpTypeName.ABP_GhostTitan_C,
			EBpTypeName.BP_PianoGameplaySetting_C,
			EBpTypeName.BP_SplineScatter_C,
			EBpTypeName.BP_SceneUiAnchor_C,
			EBpTypeName.BP_PlayerFollowerChairConfig_C
		};
	}

	public static string[] GetNames()
	{
		return new string[37]
		{
			"DataTableUtil_C", "BP_SequenceData_C", "BP_EventManager_C", "BP_GlobalGI_C", "NinjaLive_C", "SModelConfig", "BP_Fx_WayFinding_C", "BP_CloudFuBen_C", "BPL_BulletPreview", "BP_KuroDestructibleActor_Stone_C",
			"BP_KuroTrackTargetWhileRotate_C", "BP_FollowShooterDeadEyeConfig_C", "PDA_JellyfishReturnLevelConfigData_C", "PDA_FlowerSeaEscapeConfigData_C", "PDA_BubbleBarrierConfig_C", "BP_PhotoCameraConfig_C", "BP_KuroMotorcycleFreezeWaterComponent_C", "BP_KuroMasterSeqEvent_C", "EffectModelPostProcess_C", "PD_CharacterControllerData_C",
			"Bp_Tetris_C", "BP_FindSunSpiritGlobalConfig_C", "BP_Fever_Bar_C", "MediaPlayForModel_Special_C", "BP_WuWaGo_C", "BP_WuWaGo_LandBox_C", "BP_WuWaGo_WallBox_C", "BP_DollGrabMachineGlobalConfig_C", "BP_DartsGameplayConfig_C", "BP_ZoneFollowCameraController_C",
			"BP_PlayerElementalCasketConfig_C", "BP_GiantSystem_C", "ABP_GhostTitan_C", "BP_PianoGameplaySetting_C", "BP_SplineScatter_C", "BP_SceneUiAnchor_C", "BP_PlayerFollowerChairConfig_C"
		};
	}
}
