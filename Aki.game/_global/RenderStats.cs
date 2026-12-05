using CSharpScript.Core.Common;

[StaticVariableRuleIgnore]
public class RenderStats
{
	private static bool IsInit;

	public static Stat? StatRenderModuleModelAddTickable;

	public static Stat? StatRenderModuleModelTickTickable;

	public static Stat? StatRenderModuleModelTickRenderShell;

	public static Stat? StatBadSignalUpdate;

	public static Stat? StatComplexBrokenUpdate;

	public static Stat? StatCharRenderingComponentAddData;

	public static Stat? StatCharRenderingComponentDataCache;

	public static Stat? StatCharRenderingComponentInit;

	public static Stat? StatCharRenderingComponentUpdate;

	public static Stat? StatCharRenderingComponentDataGroupBeforeUpdate;

	public static Stat? StatCharRenderingComponentDataGroupAfterUpdate;

	public static Stat? StatCharRenderingComponentUpdateInner;

	public static Stat? StatCharRenderingComponentLateUpdate;

	public static Stat? StatCharRenderingComponentRuntimeDataUpdateState;

	public static Stat? StatCharRenderingComponentRuntimeDataUpdateEffect;

	public static Stat? StatCharRenderingComponentRuntimeDataSetSpecified;

	public static Stat? StatCharRenderShellTick;

	public static Stat? StatRenderBillboardTick;

	public static Stat? StatEffectBaseActorTick;

	public static Stat? StatEffectBaseActorInit;

	public static Stat? StatEffectBaseActorComplete;

	public static Stat? StatEffectBaseActorUpdateTime;

	public static Stat? StatEffectBaseActorUpdateNiagara;

	public static Stat? StatEffectBaseActorUpdateTsUpdate;

	public static Stat? StatSceneCharLimbTick;

	public static Stat? StatSceneInteractionManagerTick;

	public static Stat? StatSceneInteractionPc;

	public static Stat? StatSceneInteractionGrass;

	public static Stat? StatSceneInteractionWater;

	public static Stat? StatSceneInteractionOthers;

	public static Stat? StatRenderDataManagerTick;

	public static Stat? StatItemMaterialManagerTick;

	public static Stat? StatItemMaterialControllerCollectParameter;

	public static Stat? StatEffectTick;

	public static Stat? StatFoliageClusteredEffectTick;

	public static Stat? StatAudioVisualizationManagerTick;

	public static Stat? StatCharMaterialControllerUpdateRim;

	public static Stat? StatCharMaterialControllerUpdateDissolve;

	public static Stat? StatCharMaterialControllerUpdateOutline;

	public static Stat? StatCharMaterialControllerUpdateModifyOtherParameters;

	public static Stat? StatCharMaterialControllerUpdateSampleTexture;

	public static Stat? StatCharMaterialControllerUpdateTransfer;

	public static Stat? StatCharMaterialControllerUpdateMotionOffset;

	public static Stat? StatCharMaterialControllerUpdateAbsorbed;

	public static Stat? StatCharMaterialControllerUpdateStripMask;

	public static Stat? StatCharMaterialControllerUpdateDither;

	public static Stat? StatCharMaterialControllerUpdateCustomMaterialEffect;

	public static Stat? StatCharMaterialControllerUpdateHairReplace;

	public static Stat? StatCharMaterialControllerUpdateMaterialReplace;

	public static Stat? StatSceneInteractionActor;

	public static void Init()
	{
		if (!IsInit && Info.Instance.IsGameRunning())
		{
			IsInit = true;
			StatRenderModuleModelAddTickable = Stat.Create("Render_RenderModuleModel_AddTickable", "", "");
			StatRenderModuleModelTickTickable = Stat.Create("Render_RenderModuleModel_TickTickable", "", "");
			StatRenderModuleModelTickRenderShell = Stat.Create("Render_RenderModuleModel_TickRenderShell", "", "");
			StatBadSignalUpdate = Stat.Create("Render_BadSignal_Update", "", "");
			StatComplexBrokenUpdate = Stat.Create("Render_ComplexBroken_Update", "", "");
			StatCharRenderingComponentAddData = Stat.Create("Render_CharRenderComponent_AddMaterialControlData", "", "");
			StatCharRenderingComponentDataCache = Stat.Create("Render_CharRenderComponent_CacheData", "", "");
			StatCharRenderingComponentInit = Stat.Create("Render_CharRenderComponent_Init", "", "");
			StatCharRenderingComponentUpdate = Stat.Create("Render_CharRenderComponent_Update", "", "");
			StatCharRenderingComponentDataGroupBeforeUpdate = Stat.Create("Render_CharRenderComponent_DataGroupBeforeUpdate", "", "");
			StatCharRenderingComponentDataGroupAfterUpdate = Stat.Create("Render_CharRenderComponent_DataGroupAfterUpdate", "", "");
			StatCharRenderingComponentUpdateInner = Stat.Create("Render_CharRenderComponent_UpdateInner", "", "");
			StatCharRenderingComponentLateUpdate = Stat.Create("Render_CharRenderComponent_LateUpdate", "", "");
			StatCharRenderingComponentRuntimeDataUpdateState = Stat.Create("Render_CharRenderComponent_RuntimeDataUpdateState", "", "");
			StatCharRenderingComponentRuntimeDataUpdateEffect = Stat.Create("Render_CharRenderComponent_RuntimeDataUpdateEffect", "", "");
			StatCharRenderingComponentRuntimeDataSetSpecified = Stat.Create("Render_CharRenderComponent_RuntimeDataSetSpecified", "", "");
			StatCharRenderShellTick = Stat.Create("Render_RenderShell_Tick", "", "");
			StatRenderBillboardTick = Stat.Create("Render_Billboard_Tick", "", "");
			StatEffectBaseActorTick = Stat.Create("Render_EffectBaseActor_Tick", "", "");
			StatEffectBaseActorInit = Stat.Create("Render_EffectBaseActor_Init", "", "");
			StatEffectBaseActorComplete = Stat.Create("Render_EffectBaseActor_Complete", "", "");
			StatEffectBaseActorUpdateTime = Stat.Create("Render_EffectBaseActor_UpdateTime", "", "");
			StatEffectBaseActorUpdateNiagara = Stat.Create("Render_EffectBaseActor_UpdateNiagara", "", "");
			StatEffectBaseActorUpdateTsUpdate = Stat.Create("Render_EffectBaseActor_TsUpdate", "", "");
			StatSceneCharLimbTick = Stat.Create("Render_SceneCharLimb_Tick", "", "");
			StatSceneInteractionManagerTick = Stat.Create("Render_SceneInteraction_Tick", "", "");
			StatSceneInteractionGrass = Stat.Create("Render_SceneInteraction_Grass_Tick", "", "");
			StatSceneInteractionPc = Stat.Create("Render_SceneInteraction_PC_Tick", "", "");
			StatSceneInteractionWater = Stat.Create("Render_SceneInteraction_Water_Tick", "", "");
			StatSceneInteractionOthers = Stat.Create("Render_SceneInteraction_Others_Tick", "", "");
			StatRenderDataManagerTick = Stat.Create("Render_RenderDataManager_Tick", "", "");
			StatItemMaterialManagerTick = Stat.Create("Render_ItemMaterialManager_Tick", "", "");
			StatItemMaterialControllerCollectParameter = Stat.Create("Render_ItemMaterialController_CollectParameter", "", "");
			StatEffectTick = Stat.Create("Render_Effect_Tick", "", "");
			StatFoliageClusteredEffectTick = Stat.Create("Render_FoliageClusteredEffect_Tick", "", "");
			StatAudioVisualizationManagerTick = Stat.Create("Render_AudioVisualizationManager_Tick", "", "");
			StatCharMaterialControllerUpdateRim = Stat.Create("Render_StatCharMaterialControllerUpdateRim_Tick", "", "");
			StatCharMaterialControllerUpdateDissolve = Stat.Create("Render_StatCharMaterialControllerUpdateDissolve_Tick", "", "");
			StatCharMaterialControllerUpdateOutline = Stat.Create("Render_StatCharMaterialControllerUpdateOutline_Tick", "", "");
			StatCharMaterialControllerUpdateModifyOtherParameters = Stat.Create("Render_StatCharMaterialControllerUpdateModifyOtherParameters_Tick", "", "");
			StatCharMaterialControllerUpdateSampleTexture = Stat.Create("Render_StatCharMaterialControllerUpdateSampleTexture_Tick", "", "");
			StatCharMaterialControllerUpdateTransfer = Stat.Create("Render_StatCharMaterialControllerUpdateTransfer_Tick", "", "");
			StatCharMaterialControllerUpdateMotionOffset = Stat.Create("Render_StatCharMaterialControllerUpdateMotionOffset_Tick", "", "");
			StatCharMaterialControllerUpdateAbsorbed = Stat.Create("Render_StatCharMaterialControllerUpdateAbsorbed_Tick", "", "");
			StatCharMaterialControllerUpdateStripMask = Stat.Create("Render_StatCharMaterialControllerUpdateStripMask_Tick", "", "");
			StatCharMaterialControllerUpdateDither = Stat.Create("Render_StatCharMaterialControllerUpdateDither_Tick", "", "");
			StatCharMaterialControllerUpdateCustomMaterialEffect = Stat.Create("Render_StatCharMaterialControllerUpdateCustomMaterialEffect_Tick", "", "");
			StatCharMaterialControllerUpdateHairReplace = Stat.Create("Render_StatCharMaterialControllerUpdateHairReplace_Tick", "", "");
			StatCharMaterialControllerUpdateMaterialReplace = Stat.Create("Render_StatCharMaterialControllerUpdateMaterialReplace_Tick", "", "");
		}
	}
}
