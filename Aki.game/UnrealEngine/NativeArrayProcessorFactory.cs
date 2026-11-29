using AkiClient.Game.Aki.AI.AIFunctionCommon.KFCS_WandersData;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera.MovieCamera;
using AkiClient.Game.Aki.Character.Input.Structures;
using AkiClient.Game.Aki.Character.Monster.Common;
using AkiClient.Game.Aki.Character.NPC.GPUNPC.BP.CrowdAi;
using AkiClient.Game.Aki.Core.Fight;
using AkiClient.Game.Aki.Data.AIGearStrategy.AIRaceStrategy;
using AkiClient.Game.Aki.Data.Camera.CameraDebugTool;
using AkiClient.Game.Aki.Data.Common.Struct;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Data.Fight.Struct;
using AkiClient.Game.Aki.Data.Fight.UI;
using AkiClient.Game.Aki.Data.Gameplay.RhythmGame;
using AkiClient.Game.Aki.Data.Gameplay.ZoneFollowCamera;
using AkiClient.Game.Aki.Data.Interaction.Struct;
using AkiClient.Game.Aki.Data.Level.Swing;
using AkiClient.Game.Aki.Data.Level.Vehicle;
using AkiClient.Game.Aki.Data.Manipulate;
using AkiClient.Game.Aki.Data.NPC.SimpleNpcFlow;
using AkiClient.Game.Aki.Data.Qte;
using AkiClient.Game.Aki.Data.QuickTimeAction;
using AkiClient.Game.Aki.Data.QuickTimeAction.Customization;
using AkiClient.Game.Aki.Data.Sequence.Struct;
using AkiClient.Game.Aki.Data.Server.Struct;
using AkiClient.Game.Aki.Data.SpineMouthAnimation.Struct;
using AkiClient.Game.Aki.Editor.ExportServerFightData;
using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Npc;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.ClusteredStuff;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Data;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.WaterInteraction;
using AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interaction;
using AkiClient.Game.Aki.Sequence.Manager;
using AkiClient.Game.Aki.UI.Module.ActiveDebug;

namespace UnrealEngine;

public static class NativeArrayProcessorFactory
{
	private static BlittableUnrealScriptStructArrayProcessor<SCounterAttackBuff> SCounterAttackBuff_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SCounterAttackBuff>();

	private static BlittableUnrealScriptStructArrayProcessor<SSkillBehaviorCue> SSkillBehaviorCue_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SSkillBehaviorCue>();

	private static BlittableUnrealScriptStructArrayProcessor<SInputAction> SInputAction_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SInputAction>();

	private static BlittableUnrealScriptStructArrayProcessor<SAiAttributeRate> SAiAttributeRate_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SAiAttributeRate>();

	private static BlittableUnrealScriptStructArrayProcessor<SFollowShooterEnablePriorityInfo> SFollowShooterEnablePriorityInfo_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SFollowShooterEnablePriorityInfo>();

	private static BlittableUnrealScriptStructArrayProcessor<STeamCoopBulletItem> STeamCoopBulletItem_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<STeamCoopBulletItem>();

	private static BlittableUnrealScriptStructArrayProcessor<SSpecialEnergyBarKey> SSpecialEnergyBarKey_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SSpecialEnergyBarKey>();

	private static BlittableUnrealScriptStructArrayProcessor<SFloatThresholdAndBuff> SFloatThresholdAndBuff_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SFloatThresholdAndBuff>();

	private static BlittableUnrealScriptStructArrayProcessor<SManipulatePointInfo> SManipulatePointInfo_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SManipulatePointInfo>();

	private static BlittableUnrealScriptStructArrayProcessor<SSpineMouthKey> SSpineMouthKey_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SSpineMouthKey>();

	private static BlittableUnrealScriptStructArrayProcessor<SExportBulletDataChildren> SExportBulletDataChildren_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SExportBulletDataChildren>();

	private static BlittableUnrealScriptStructArrayProcessor<SExportEmitterData> SExportEmitterData_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SExportEmitterData>();

	private static BlittableUnrealScriptStructArrayProcessor<SExportGameplayData> SExportGameplayData_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SExportGameplayData>();

	private static BlittableUnrealScriptStructArrayProcessor<SExportMontageSection> SExportMontageSection_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SExportMontageSection>();

	private static BlittableUnrealScriptStructArrayProcessor<SEffectColorParameter> SEffectColorParameter_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SEffectColorParameter>();

	private static BlittableUnrealScriptStructArrayProcessor<SEffectFloatParameter> SEffectFloatParameter_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SEffectFloatParameter>();

	private static BlittableUnrealScriptStructArrayProcessor<SEffectVectorParameter> SEffectVectorParameter_ArrayProcessor => new BlittableUnrealScriptStructArrayProcessor<SEffectVectorParameter>();

	private static UnrealScriptStructProxyArrayProcessor<SCamp> SCamp_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SCamp>();

	private static UnrealScriptStructProxyArrayProcessor<SMovieCameraConfigItem> SMovieCameraConfigItem_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SMovieCameraConfigItem>();

	private static UnrealScriptStructProxyArrayProcessor<SCamera_Setting> SCamera_Setting_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SCamera_Setting>();

	private static UnrealScriptStructProxyArrayProcessor<SCameraConfig> SCameraConfig_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SCameraConfig>();

	private static UnrealScriptStructProxyArrayProcessor<SCameraModifier_Condition> SCameraModifier_Condition_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SCameraModifier_Condition>();

	private static UnrealScriptStructProxyArrayProcessor<SCameraModifier_Settings_ArmLengthDynamicValue> SCameraModifier_Settings_ArmLengthDynamicValue_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SCameraModifier_Settings_ArmLengthDynamicValue>();

	private static UnrealScriptStructProxyArrayProcessor<SCustomValueFormula> SCustomValueFormula_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SCustomValueFormula>();

	private static UnrealScriptStructProxyArrayProcessor<SDangoPerformEffectData> SDangoPerformEffectData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SDangoPerformEffectData>();

	private static UnrealScriptStructProxyArrayProcessor<SGameplayTagProbabilityCooldownInfo> SGameplayTagProbabilityCooldownInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SGameplayTagProbabilityCooldownInfo>();

	private static UnrealScriptStructProxyArrayProcessor<SInputActiveCondition> SInputActiveCondition_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SInputActiveCondition>();

	private static UnrealScriptStructProxyArrayProcessor<SInputBehaviorAction> SInputBehaviorAction_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SInputBehaviorAction>();

	private static UnrealScriptStructProxyArrayProcessor<SInputBehaviorCondition> SInputBehaviorCondition_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SInputBehaviorCondition>();

	private static UnrealScriptStructProxyArrayProcessor<SSkillBehavior> SSkillBehavior_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SSkillBehavior>();

	private static UnrealScriptStructProxyArrayProcessor<SSkillBehaviorAction> SSkillBehaviorAction_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SSkillBehaviorAction>();

	private static UnrealScriptStructProxyArrayProcessor<SSkillBehaviorBullet> SSkillBehaviorBullet_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SSkillBehaviorBullet>();

	private static UnrealScriptStructProxyArrayProcessor<SSkillBehaviorCondition> SSkillBehaviorCondition_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SSkillBehaviorCondition>();

	private static UnrealScriptStructProxyArrayProcessor<SSkillTrigger> SSkillTrigger_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SSkillTrigger>();

	private static UnrealScriptStructProxyArrayProcessor<SWeaponMesh> SWeaponMesh_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SWeaponMesh>();

	private static UnrealScriptStructProxyArrayProcessor<BP_Struct_CrowdAiBoidConfig> BP_Struct_CrowdAiBoidConfig_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<BP_Struct_CrowdAiBoidConfig>();

	private static UnrealScriptStructProxyArrayProcessor<SBulletEffectOnHitConf> SBulletEffectOnHitConf_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SBulletEffectOnHitConf>();

	private static UnrealScriptStructProxyArrayProcessor<SReBulletDataChildren> SReBulletDataChildren_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SReBulletDataChildren>();

	private static UnrealScriptStructProxyArrayProcessor<SAiRaceStrategyOneParamFunction> SAiRaceStrategyOneParamFunction_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SAiRaceStrategyOneParamFunction>();

	private static UnrealScriptStructProxyArrayProcessor<SCameraDebugTool_CameraFrameInfo> SCameraDebugTool_CameraFrameInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SCameraDebugTool_CameraFrameInfo>();

	private static UnrealScriptStructProxyArrayProcessor<SCameraDebugTool_CameraProperty> SCameraDebugTool_CameraProperty_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SCameraDebugTool_CameraProperty>();

	private static UnrealScriptStructProxyArrayProcessor<SCameraDebugTool_ControllerModification> SCameraDebugTool_ControllerModification_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SCameraDebugTool_ControllerModification>();

	private static UnrealScriptStructProxyArrayProcessor<SCameraDebugTool_SubCameraModification> SCameraDebugTool_SubCameraModification_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SCameraDebugTool_SubCameraModification>();

	private static UnrealScriptStructProxyArrayProcessor<SVectorArray> SVectorArray_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SVectorArray>();

	private static UnrealScriptStructProxyArrayProcessor<SDecorationConfig_Effect> SDecorationConfig_Effect_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SDecorationConfig_Effect>();

	private static UnrealScriptStructProxyArrayProcessor<SModelChildMeshConfig> SModelChildMeshConfig_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SModelChildMeshConfig>();

	private static UnrealScriptStructProxyArrayProcessor<SModelDecorationConfig> SModelDecorationConfig_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SModelDecorationConfig>();

	private static UnrealScriptStructProxyArrayProcessor<SAimPart> SAimPart_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SAimPart>();

	private static UnrealScriptStructProxyArrayProcessor<SFollowShooterTagConfig> SFollowShooterTagConfig_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SFollowShooterTagConfig>();

	private static UnrealScriptStructProxyArrayProcessor<SLockOnFollowShooterAutoAim> SLockOnFollowShooterAutoAim_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SLockOnFollowShooterAutoAim>();

	private static UnrealScriptStructProxyArrayProcessor<SLockOnPart> SLockOnPart_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SLockOnPart>();

	private static UnrealScriptStructProxyArrayProcessor<SPartHitEffect> SPartHitEffect_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SPartHitEffect>();

	private static UnrealScriptStructProxyArrayProcessor<SSkillMontage> SSkillMontage_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SSkillMontage>();

	private static UnrealScriptStructProxyArrayProcessor<SPanelQteAction> SPanelQteAction_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SPanelQteAction>();

	private static UnrealScriptStructProxyArrayProcessor<RhythmGameSpeedLevelConfig> RhythmGameSpeedLevelConfig_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<RhythmGameSpeedLevelConfig>();

	private static UnrealScriptStructProxyArrayProcessor<SZoneFollowCameraZoneSetting> SZoneFollowCameraZoneSetting_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SZoneFollowCameraZoneSetting>();

	private static UnrealScriptStructProxyArrayProcessor<SInteractionOption> SInteractionOption_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SInteractionOption>();

	private static UnrealScriptStructProxyArrayProcessor<SRoleSwingConfig> SRoleSwingConfig_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SRoleSwingConfig>();

	private static UnrealScriptStructProxyArrayProcessor<SFloatThresholdAndCameraShake> SFloatThresholdAndCameraShake_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SFloatThresholdAndCameraShake>();

	private static UnrealScriptStructProxyArrayProcessor<SimpleNpcFlowData> SimpleNpcFlowData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SimpleNpcFlowData>();

	private static UnrealScriptStructProxyArrayProcessor<SBattleQteAction> SBattleQteAction_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SBattleQteAction>();

	private static UnrealScriptStructProxyArrayProcessor<SCommonQteButton> SCommonQteButton_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SCommonQteButton>();

	private static UnrealScriptStructProxyArrayProcessor<SQtaCustomizationParam_BgBar> SQtaCustomizationParam_BgBar_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SQtaCustomizationParam_BgBar>();

	private static UnrealScriptStructProxyArrayProcessor<SQtaCustomizationParam_Event> SQtaCustomizationParam_Event_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SQtaCustomizationParam_Event>();

	private static UnrealScriptStructProxyArrayProcessor<SQtaCondition_Content> SQtaCondition_Content_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SQtaCondition_Content>();

	private static UnrealScriptStructProxyArrayProcessor<SQtaPrompt> SQtaPrompt_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SQtaPrompt>();

	private static UnrealScriptStructProxyArrayProcessor<SQtaResultAction> SQtaResultAction_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SQtaResultAction>();

	private static UnrealScriptStructProxyArrayProcessor<SpineThingsInfo> SpineThingsInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SpineThingsInfo>();

	private static UnrealScriptStructProxyArrayProcessor<SServerInfo> SServerInfo_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SServerInfo>();

	private static UnrealScriptStructProxyArrayProcessor<SExportMontageNotifyData> SExportMontageNotifyData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SExportMontageNotifyData>();

	private static UnrealScriptStructProxyArrayProcessor<SExportSkillData> SExportSkillData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SExportSkillData>();

	private static UnrealScriptStructProxyArrayProcessor<SReadTemplate> SReadTemplate_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SReadTemplate>();

	private static UnrealScriptStructProxyArrayProcessor<ST_ConsciousnessManifestBubbleColorRule> ST_ConsciousnessManifestBubbleColorRule_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<ST_ConsciousnessManifestBubbleColorRule>();

	private static UnrealScriptStructProxyArrayProcessor<ST_ConsciousnessManifestBubbleComboStage> ST_ConsciousnessManifestBubbleComboStage_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<ST_ConsciousnessManifestBubbleComboStage>();

	private static UnrealScriptStructProxyArrayProcessor<SMaterialControllerColorParameter> SMaterialControllerColorParameter_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SMaterialControllerColorParameter>();

	private static UnrealScriptStructProxyArrayProcessor<SMaterialControllerFloatParameter> SMaterialControllerFloatParameter_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SMaterialControllerFloatParameter>();

	private static UnrealScriptStructProxyArrayProcessor<SMaterialControllerTextureParameter> SMaterialControllerTextureParameter_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SMaterialControllerTextureParameter>();

	private static UnrealScriptStructProxyArrayProcessor<SNpcChildPart> SNpcChildPart_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SNpcChildPart>();

	private static UnrealScriptStructProxyArrayProcessor<SNpcHookPart> SNpcHookPart_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SNpcHookPart>();

	private static UnrealScriptStructProxyArrayProcessor<SNpcHookPartMaterial> SNpcHookPartMaterial_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SNpcHookPartMaterial>();

	private static UnrealScriptStructProxyArrayProcessor<SFoliageClusteredEffectEntry> SFoliageClusteredEffectEntry_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SFoliageClusteredEffectEntry>();

	private static UnrealScriptStructProxyArrayProcessor<SWaterEffectGroup> SWaterEffectGroup_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SWaterEffectGroup>();

	private static UnrealScriptStructProxyArrayProcessor<SWaterEffectItem> SWaterEffectItem_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SWaterEffectItem>();

	private static UnrealScriptStructProxyArrayProcessor<SSceneInteractionCrossStateEffect> SSceneInteractionCrossStateEffect_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SSceneInteractionCrossStateEffect>();

	private static UnrealScriptStructProxyArrayProcessor<SSceneInteractionMaterialController> SSceneInteractionMaterialController_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SSceneInteractionMaterialController>();

	private static UnrealScriptStructProxyArrayProcessor<SStateBasedEffect> SStateBasedEffect_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SStateBasedEffect>();

	private static UnrealScriptStructProxyArrayProcessor<SSequencesKeyFrames> SSequencesKeyFrames_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<SSequencesKeyFrames>();

	private static UnrealScriptStructProxyArrayProcessor<BvbCardItemData> BvbCardItemData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<BvbCardItemData>();

	private static UnrealScriptStructProxyArrayProcessor<BvbEffectItemData> BvbEffectItemData_ArrayProcessor => new UnrealScriptStructProxyArrayProcessor<BvbEffectItemData>();
}
