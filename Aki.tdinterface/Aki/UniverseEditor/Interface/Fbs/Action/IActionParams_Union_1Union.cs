using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActionParams_Union_1Union
{
	public IActionParams_Union_1 Type { get; set; }

	public object Value { get; set; }

	public IActionParams_Union_1Union()
	{
		Type = IActionParams_Union_1.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAxisLockScreenConfigT AsIAxisLockScreenConfig()
	{
		return As<IAxisLockScreenConfigT>();
	}

	public static IActionParams_Union_1Union FromIAxisLockScreenConfig(IAxisLockScreenConfigT _iaxislockscreenconfig)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IAxisLockScreenConfig,
			Value = _iaxislockscreenconfig
		};
	}

	public IAdjustPlayerCameraT AsIAdjustPlayerCamera()
	{
		return As<IAdjustPlayerCameraT>();
	}

	public static IActionParams_Union_1Union FromIAdjustPlayerCamera(IAdjustPlayerCameraT _iadjustplayercamera)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IAdjustPlayerCamera,
			Value = _iadjustplayercamera
		};
	}

	public IRestorePlayerCameraAdjustmentT AsIRestorePlayerCameraAdjustment()
	{
		return As<IRestorePlayerCameraAdjustmentT>();
	}

	public static IActionParams_Union_1Union FromIRestorePlayerCameraAdjustment(IRestorePlayerCameraAdjustmentT _irestoreplayercameraadjustment)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRestorePlayerCameraAdjustment,
			Value = _irestoreplayercameraadjustment
		};
	}

	public IAdjustPlayerCameraGravityT AsIAdjustPlayerCameraGravity()
	{
		return As<IAdjustPlayerCameraGravityT>();
	}

	public static IActionParams_Union_1Union FromIAdjustPlayerCameraGravity(IAdjustPlayerCameraGravityT _iadjustplayercameragravity)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IAdjustPlayerCameraGravity,
			Value = _iadjustplayercameragravity
		};
	}

	public IEnterMovieCameraT AsIEnterMovieCamera()
	{
		return As<IEnterMovieCameraT>();
	}

	public static IActionParams_Union_1Union FromIEnterMovieCamera(IEnterMovieCameraT _ientermoviecamera)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnterMovieCamera,
			Value = _ientermoviecamera
		};
	}

	public IExitMovieCameraT AsIExitMovieCamera()
	{
		return As<IExitMovieCameraT>();
	}

	public static IActionParams_Union_1Union FromIExitMovieCamera(IExitMovieCameraT _iexitmoviecamera)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IExitMovieCamera,
			Value = _iexitmoviecamera
		};
	}

	public IResetPlayerCameraFocusT AsIResetPlayerCameraFocus()
	{
		return As<IResetPlayerCameraFocusT>();
	}

	public static IActionParams_Union_1Union FromIResetPlayerCameraFocus(IResetPlayerCameraFocusT _iresetplayercamerafocus)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IResetPlayerCameraFocus,
			Value = _iresetplayercamerafocus
		};
	}

	public IUsePhantomSkillT AsIUsePhantomSkill()
	{
		return As<IUsePhantomSkillT>();
	}

	public static IActionParams_Union_1Union FromIUsePhantomSkill(IUsePhantomSkillT _iusephantomskill)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IUsePhantomSkill,
			Value = _iusephantomskill
		};
	}

	public IChangePhantomFormationT AsIChangePhantomFormation()
	{
		return As<IChangePhantomFormationT>();
	}

	public static IActionParams_Union_1Union FromIChangePhantomFormation(IChangePhantomFormationT _ichangephantomformation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IChangePhantomFormation,
			Value = _ichangephantomformation
		};
	}

	public IRestorePhantomFormationT AsIRestorePhantomFormation()
	{
		return As<IRestorePhantomFormationT>();
	}

	public static IActionParams_Union_1Union FromIRestorePhantomFormation(IRestorePhantomFormationT _irestorephantomformation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRestorePhantomFormation,
			Value = _irestorephantomformation
		};
	}

	public IEnterOrbitalCameraT AsIEnterOrbitalCamera()
	{
		return As<IEnterOrbitalCameraT>();
	}

	public static IActionParams_Union_1Union FromIEnterOrbitalCamera(IEnterOrbitalCameraT _ienterorbitalcamera)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnterOrbitalCamera,
			Value = _ienterorbitalcamera
		};
	}

	public IExitOrbitalCameraT AsIExitOrbitalCamera()
	{
		return As<IExitOrbitalCameraT>();
	}

	public static IActionParams_Union_1Union FromIExitOrbitalCamera(IExitOrbitalCameraT _iexitorbitalcamera)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IExitOrbitalCamera,
			Value = _iexitorbitalcamera
		};
	}

	public IEnableSplineMoveModelT AsIEnableSplineMoveModel()
	{
		return As<IEnableSplineMoveModelT>();
	}

	public static IActionParams_Union_1Union FromIEnableSplineMoveModel(IEnableSplineMoveModelT _ienablesplinemovemodel)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnableSplineMoveModel,
			Value = _ienablesplinemovemodel
		};
	}

	public IEnableActorT AsIEnableActor()
	{
		return As<IEnableActorT>();
	}

	public static IActionParams_Union_1Union FromIEnableActor(IEnableActorT _ienableactor)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnableActor,
			Value = _ienableactor
		};
	}

	public ISetSportsStateT AsISetSportsState()
	{
		return As<ISetSportsStateT>();
	}

	public static IActionParams_Union_1Union FromISetSportsState(ISetSportsStateT _isetsportsstate)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetSportsState,
			Value = _isetsportsstate
		};
	}

	public ISetExploreStateT AsISetExploreState()
	{
		return As<ISetExploreStateT>();
	}

	public static IActionParams_Union_1Union FromISetExploreState(ISetExploreStateT _isetexplorestate)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetExploreState,
			Value = _isetexplorestate
		};
	}

	public IModifyActorMaterialT AsIModifyActorMaterial()
	{
		return As<IModifyActorMaterialT>();
	}

	public static IActionParams_Union_1Union FromIModifyActorMaterial(IModifyActorMaterialT _imodifyactormaterial)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IModifyActorMaterial,
			Value = _imodifyactormaterial
		};
	}

	public IModifyActorMaterialParamBySplineProgressT AsIModifyActorMaterialParamBySplineProgress()
	{
		return As<IModifyActorMaterialParamBySplineProgressT>();
	}

	public static IActionParams_Union_1Union FromIModifyActorMaterialParamBySplineProgress(IModifyActorMaterialParamBySplineProgressT _imodifyactormaterialparambysplineprogress)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IModifyActorMaterialParamBySplineProgress,
			Value = _imodifyactormaterialparambysplineprogress
		};
	}

	public IModifyActorMediaT AsIModifyActorMedia()
	{
		return As<IModifyActorMediaT>();
	}

	public static IActionParams_Union_1Union FromIModifyActorMedia(IModifyActorMediaT _imodifyactormedia)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IModifyActorMedia,
			Value = _imodifyactormedia
		};
	}

	public IPlayLevelSequenceT AsIPlayLevelSequence()
	{
		return As<IPlayLevelSequenceT>();
	}

	public static IActionParams_Union_1Union FromIPlayLevelSequence(IPlayLevelSequenceT _iplaylevelsequence)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IPlayLevelSequence,
			Value = _iplaylevelsequence
		};
	}

	public IEnableTakePhotoClipT AsIEnableTakePhotoClip()
	{
		return As<IEnableTakePhotoClipT>();
	}

	public static IActionParams_Union_1Union FromIEnableTakePhotoClip(IEnableTakePhotoClipT _ienabletakephotoclip)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnableTakePhotoClip,
			Value = _ienabletakephotoclip
		};
	}

	public IToggleAirWallT AsIToggleAirWall()
	{
		return As<IToggleAirWallT>();
	}

	public static IActionParams_Union_1Union FromIToggleAirWall(IToggleAirWallT _itoggleairwall)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IToggleAirWall,
			Value = _itoggleairwall
		};
	}

	public ITriggerCameraShakeT AsITriggerCameraShake()
	{
		return As<ITriggerCameraShakeT>();
	}

	public static IActionParams_Union_1Union FromITriggerCameraShake(ITriggerCameraShakeT _itriggercamerashake)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ITriggerCameraShake,
			Value = _itriggercamerashake
		};
	}

	public ITriggerGamepadShakeT AsITriggerGamepadShake()
	{
		return As<ITriggerGamepadShakeT>();
	}

	public static IActionParams_Union_1Union FromITriggerGamepadShake(ITriggerGamepadShakeT _itriggergamepadshake)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ITriggerGamepadShake,
			Value = _itriggergamepadshake
		};
	}

	public IPlayRegisteredMontageT AsIPlayRegisteredMontage()
	{
		return As<IPlayRegisteredMontageT>();
	}

	public static IActionParams_Union_1Union FromIPlayRegisteredMontage(IPlayRegisteredMontageT _iplayregisteredmontage)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IPlayRegisteredMontage,
			Value = _iplayregisteredmontage
		};
	}

	public ICreatePrefabT AsICreatePrefab()
	{
		return As<ICreatePrefabT>();
	}

	public static IActionParams_Union_1Union FromICreatePrefab(ICreatePrefabT _icreateprefab)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ICreatePrefab,
			Value = _icreateprefab
		};
	}

	public IDestroyPrefabT AsIDestroyPrefab()
	{
		return As<IDestroyPrefabT>();
	}

	public static IActionParams_Union_1Union FromIDestroyPrefab(IDestroyPrefabT _idestroyprefab)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IDestroyPrefab,
			Value = _idestroyprefab
		};
	}

	public ISetDataLayerTransitionsT AsISetDataLayerTransitions()
	{
		return As<ISetDataLayerTransitionsT>();
	}

	public static IActionParams_Union_1Union FromISetDataLayerTransitions(ISetDataLayerTransitionsT _isetdatalayertransitions)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetDataLayerTransitions,
			Value = _isetdatalayertransitions
		};
	}

	public IEnableAoiNotifyT AsIEnableAoiNotify()
	{
		return As<IEnableAoiNotifyT>();
	}

	public static IActionParams_Union_1Union FromIEnableAoiNotify(IEnableAoiNotifyT _ienableaoinotify)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnableAoiNotify,
			Value = _ienableaoinotify
		};
	}

	public IRecoverDurabilityT AsIRecoverDurability()
	{
		return As<IRecoverDurabilityT>();
	}

	public static IActionParams_Union_1Union FromIRecoverDurability(IRecoverDurabilityT _irecoverdurability)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRecoverDurability,
			Value = _irecoverdurability
		};
	}

	public ISetPlayerOperationRestrictionT AsISetPlayerOperationRestriction()
	{
		return As<ISetPlayerOperationRestrictionT>();
	}

	public static IActionParams_Union_1Union FromISetPlayerOperationRestriction(ISetPlayerOperationRestrictionT _isetplayeroperationrestriction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetPlayerOperationRestriction,
			Value = _isetplayeroperationrestriction
		};
	}

	public IEnableAllPlayerOperationT AsIEnableAllPlayerOperation()
	{
		return As<IEnableAllPlayerOperationT>();
	}

	public static IActionParams_Union_1Union FromIEnableAllPlayerOperation(IEnableAllPlayerOperationT _ienableallplayeroperation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnableAllPlayerOperation,
			Value = _ienableallplayeroperation
		};
	}

	public IDisableAllPlayerOperationT AsIDisableAllPlayerOperation()
	{
		return As<IDisableAllPlayerOperationT>();
	}

	public static IActionParams_Union_1Union FromIDisableAllPlayerOperation(IDisableAllPlayerOperationT _idisableallplayeroperation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IDisableAllPlayerOperation,
			Value = _idisableallplayeroperation
		};
	}

	public IDisableModulePlayerOperationT AsIDisableModulePlayerOperation()
	{
		return As<IDisableModulePlayerOperationT>();
	}

	public static IActionParams_Union_1Union FromIDisableModulePlayerOperation(IDisableModulePlayerOperationT _idisablemoduleplayeroperation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IDisableModulePlayerOperation,
			Value = _idisablemoduleplayeroperation
		};
	}

	public IClientSetPlayerOperationRestrictionT AsIClientSetPlayerOperationRestriction()
	{
		return As<IClientSetPlayerOperationRestrictionT>();
	}

	public static IActionParams_Union_1Union FromIClientSetPlayerOperationRestriction(IClientSetPlayerOperationRestrictionT _iclientsetplayeroperationrestriction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IClientSetPlayerOperationRestriction,
			Value = _iclientsetplayeroperationrestriction
		};
	}

	public IClientEnableAllPlayerOperationT AsIClientEnableAllPlayerOperation()
	{
		return As<IClientEnableAllPlayerOperationT>();
	}

	public static IActionParams_Union_1Union FromIClientEnableAllPlayerOperation(IClientEnableAllPlayerOperationT _iclientenableallplayeroperation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IClientEnableAllPlayerOperation,
			Value = _iclientenableallplayeroperation
		};
	}

	public IClientDisableAllPlayerOperationT AsIClientDisableAllPlayerOperation()
	{
		return As<IClientDisableAllPlayerOperationT>();
	}

	public static IActionParams_Union_1Union FromIClientDisableAllPlayerOperation(IClientDisableAllPlayerOperationT _iclientdisableallplayeroperation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IClientDisableAllPlayerOperation,
			Value = _iclientdisableallplayeroperation
		};
	}

	public IClientDisableModulePlayerOperationT AsIClientDisableModulePlayerOperation()
	{
		return As<IClientDisableModulePlayerOperationT>();
	}

	public static IActionParams_Union_1Union FromIClientDisableModulePlayerOperation(IClientDisableModulePlayerOperationT _iclientdisablemoduleplayeroperation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IClientDisableModulePlayerOperation,
			Value = _iclientdisablemoduleplayeroperation
		};
	}

	public IEnableFunctionT AsIEnableFunction()
	{
		return As<IEnableFunctionT>();
	}

	public static IActionParams_Union_1Union FromIEnableFunction(IEnableFunctionT _ienablefunction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnableFunction,
			Value = _ienablefunction
		};
	}

	public ITeleportDungeonFunctionT AsITeleportDungeonFunction()
	{
		return As<ITeleportDungeonFunctionT>();
	}

	public static IActionParams_Union_1Union FromITeleportDungeonFunction(ITeleportDungeonFunctionT _iteleportdungeonfunction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ITeleportDungeonFunction,
			Value = _iteleportdungeonfunction
		};
	}

	public IMotorRadioUiFunctionT AsIMotorRadioUiFunction()
	{
		return As<IMotorRadioUiFunctionT>();
	}

	public static IActionParams_Union_1Union FromIMotorRadioUiFunction(IMotorRadioUiFunctionT _imotorradiouifunction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IMotorRadioUiFunction,
			Value = _imotorradiouifunction
		};
	}

	public IInteractiveItemsFunctionT AsIInteractiveItemsFunction()
	{
		return As<IInteractiveItemsFunctionT>();
	}

	public static IActionParams_Union_1Union FromIInteractiveItemsFunction(IInteractiveItemsFunctionT _iinteractiveitemsfunction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IInteractiveItemsFunction,
			Value = _iinteractiveitemsfunction
		};
	}

	public IEnableClientFunctionT AsIEnableClientFunction()
	{
		return As<IEnableClientFunctionT>();
	}

	public static IActionParams_Union_1Union FromIEnableClientFunction(IEnableClientFunctionT _ienableclientfunction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnableClientFunction,
			Value = _ienableclientfunction
		};
	}

	public IHealthBarDisplayClientFunctionT AsIHealthBarDisplayClientFunction()
	{
		return As<IHealthBarDisplayClientFunctionT>();
	}

	public static IActionParams_Union_1Union FromIHealthBarDisplayClientFunction(IHealthBarDisplayClientFunctionT _ihealthbardisplayclientfunction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IHealthBarDisplayClientFunction,
			Value = _ihealthbardisplayclientfunction
		};
	}

	public IChangeEntityPrefabPerformanceT AsIChangeEntityPrefabPerformance()
	{
		return As<IChangeEntityPrefabPerformanceT>();
	}

	public static IActionParams_Union_1Union FromIChangeEntityPrefabPerformance(IChangeEntityPrefabPerformanceT _ichangeentityprefabperformance)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IChangeEntityPrefabPerformance,
			Value = _ichangeentityprefabperformance
		};
	}

	public IChangeTargetEntityPrefabPerformanceT AsIChangeTargetEntityPrefabPerformance()
	{
		return As<IChangeTargetEntityPrefabPerformanceT>();
	}

	public static IActionParams_Union_1Union FromIChangeTargetEntityPrefabPerformance(IChangeTargetEntityPrefabPerformanceT _ichangetargetentityprefabperformance)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IChangeTargetEntityPrefabPerformance,
			Value = _ichangetargetentityprefabperformance
		};
	}

	public IChangeSelfEntityPrefabPerformanceT AsIChangeSelfEntityPrefabPerformance()
	{
		return As<IChangeSelfEntityPrefabPerformanceT>();
	}

	public static IActionParams_Union_1Union FromIChangeSelfEntityPrefabPerformance(IChangeSelfEntityPrefabPerformanceT _ichangeselfentityprefabperformance)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IChangeSelfEntityPrefabPerformance,
			Value = _ichangeselfentityprefabperformance
		};
	}

	public IModifySceneItemAttributeTagT AsIModifySceneItemAttributeTag()
	{
		return As<IModifySceneItemAttributeTagT>();
	}

	public static IActionParams_Union_1Union FromIModifySceneItemAttributeTag(IModifySceneItemAttributeTagT _imodifysceneitemattributetag)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IModifySceneItemAttributeTag,
			Value = _imodifysceneitemattributetag
		};
	}

	public IModifySelfSceneItemAttributeTagT AsIModifySelfSceneItemAttributeTag()
	{
		return As<IModifySelfSceneItemAttributeTagT>();
	}

	public static IActionParams_Union_1Union FromIModifySelfSceneItemAttributeTag(IModifySelfSceneItemAttributeTagT _imodifyselfsceneitemattributetag)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IModifySelfSceneItemAttributeTag,
			Value = _imodifyselfsceneitemattributetag
		};
	}

	public IModifyTargetSceneItemAttributeTagT AsIModifyTargetSceneItemAttributeTag()
	{
		return As<IModifyTargetSceneItemAttributeTagT>();
	}

	public static IActionParams_Union_1Union FromIModifyTargetSceneItemAttributeTag(IModifyTargetSceneItemAttributeTagT _imodifytargetsceneitemattributetag)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IModifyTargetSceneItemAttributeTag,
			Value = _imodifytargetsceneitemattributetag
		};
	}

	public IClientModifyTargetTagT AsIClientModifyTargetTag()
	{
		return As<IClientModifyTargetTagT>();
	}

	public static IActionParams_Union_1Union FromIClientModifyTargetTag(IClientModifyTargetTagT _iclientmodifytargettag)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IClientModifyTargetTag,
			Value = _iclientmodifytargettag
		};
	}

	public IToggleMapMarkStateT AsIToggleMapMarkState()
	{
		return As<IToggleMapMarkStateT>();
	}

	public static IActionParams_Union_1Union FromIToggleMapMarkState(IToggleMapMarkStateT _itogglemapmarkstate)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IToggleMapMarkState,
			Value = _itogglemapmarkstate
		};
	}

	public IShowMapMarkT AsIShowMapMark()
	{
		return As<IShowMapMarkT>();
	}

	public static IActionParams_Union_1Union FromIShowMapMark(IShowMapMarkT _ishowmapmark)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IShowMapMark,
			Value = _ishowmapmark
		};
	}

	public IHideMapMarkT AsIHideMapMark()
	{
		return As<IHideMapMarkT>();
	}

	public static IActionParams_Union_1Union FromIHideMapMark(IHideMapMarkT _ihidemapmark)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IHideMapMark,
			Value = _ihidemapmark
		};
	}

	public IDisableMapMarkT AsIDisableMapMark()
	{
		return As<IDisableMapMarkT>();
	}

	public static IActionParams_Union_1Union FromIDisableMapMark(IDisableMapMarkT _idisablemapmark)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IDisableMapMark,
			Value = _idisablemapmark
		};
	}

	public IFocusOnMapMarkActionT AsIFocusOnMapMarkAction()
	{
		return As<IFocusOnMapMarkActionT>();
	}

	public static IActionParams_Union_1Union FromIFocusOnMapMarkAction(IFocusOnMapMarkActionT _ifocusonmapmarkaction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IFocusOnMapMarkAction,
			Value = _ifocusonmapmarkaction
		};
	}

	public IEnableTemporaryTeleportT AsIEnableTemporaryTeleport()
	{
		return As<IEnableTemporaryTeleportT>();
	}

	public static IActionParams_Union_1Union FromIEnableTemporaryTeleport(IEnableTemporaryTeleportT _ienabletemporaryteleport)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnableTemporaryTeleport,
			Value = _ienabletemporaryteleport
		};
	}

	public ISetRegionConfigT AsISetRegionConfig()
	{
		return As<ISetRegionConfigT>();
	}

	public static IActionParams_Union_1Union FromISetRegionConfig(ISetRegionConfigT _isetregionconfig)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetRegionConfig,
			Value = _isetregionconfig
		};
	}

	public ISetRegionMpcT AsISetRegionMpc()
	{
		return As<ISetRegionMpcT>();
	}

	public static IActionParams_Union_1Union FromISetRegionMpc(ISetRegionMpcT _isetregionmpc)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetRegionMpc,
			Value = _isetregionmpc
		};
	}

	public ISetJigsawItemT AsISetJigsawItem()
	{
		return As<ISetJigsawItemT>();
	}

	public static IActionParams_Union_1Union FromISetJigsawItem(ISetJigsawItemT _isetjigsawitem)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetJigsawItem,
			Value = _isetjigsawitem
		};
	}

	public ISetJigsawFoundationT AsISetJigsawFoundation()
	{
		return As<ISetJigsawFoundationT>();
	}

	public static IActionParams_Union_1Union FromISetJigsawFoundation(ISetJigsawFoundationT _isetjigsawfoundation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetJigsawFoundation,
			Value = _isetjigsawfoundation
		};
	}

	public IToggleHighlightExploreUiT AsIToggleHighlightExploreUi()
	{
		return As<IToggleHighlightExploreUiT>();
	}

	public static IActionParams_Union_1Union FromIToggleHighlightExploreUi(IToggleHighlightExploreUiT _itogglehighlightexploreui)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IToggleHighlightExploreUi,
			Value = _itogglehighlightexploreui
		};
	}

	public IShowHighlightExploreSkillIconT AsIShowHighlightExploreSkillIcon()
	{
		return As<IShowHighlightExploreSkillIconT>();
	}

	public static IActionParams_Union_1Union FromIShowHighlightExploreSkillIcon(IShowHighlightExploreSkillIconT _ishowhighlightexploreskillicon)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IShowHighlightExploreSkillIcon,
			Value = _ishowhighlightexploreskillicon
		};
	}

	public IHideHighlightExploreSkillIconT AsIHideHighlightExploreSkillIcon()
	{
		return As<IHideHighlightExploreSkillIconT>();
	}

	public static IActionParams_Union_1Union FromIHideHighlightExploreSkillIcon(IHideHighlightExploreSkillIconT _ihidehighlightexploreskillicon)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IHideHighlightExploreSkillIcon,
			Value = _ihidehighlightexploreskillicon
		};
	}

	public IToggleAndHighlightItemT AsIToggleAndHighlightItem()
	{
		return As<IToggleAndHighlightItemT>();
	}

	public static IActionParams_Union_1Union FromIToggleAndHighlightItem(IToggleAndHighlightItemT _itoggleandhighlightitem)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IToggleAndHighlightItem,
			Value = _itoggleandhighlightitem
		};
	}

	public IResetEntityT AsIResetEntity()
	{
		return As<IResetEntityT>();
	}

	public static IActionParams_Union_1Union FromIResetEntity(IResetEntityT _iresetentity)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IResetEntity,
			Value = _iresetentity
		};
	}

	public IResetLevelPlayT AsIResetLevelPlay()
	{
		return As<IResetLevelPlayT>();
	}

	public static IActionParams_Union_1Union FromIResetLevelPlay(IResetLevelPlayT _iresetlevelplay)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IResetLevelPlay,
			Value = _iresetlevelplay
		};
	}

	public IPlayDynamicSettlementT AsIPlayDynamicSettlement()
	{
		return As<IPlayDynamicSettlementT>();
	}

	public static IActionParams_Union_1Union FromIPlayDynamicSettlement(IPlayDynamicSettlementT _iplaydynamicsettlement)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IPlayDynamicSettlement,
			Value = _iplaydynamicsettlement
		};
	}

	public ISetInteractionLockStateT AsISetInteractionLockState()
	{
		return As<ISetInteractionLockStateT>();
	}

	public static IActionParams_Union_1Union FromISetInteractionLockState(ISetInteractionLockStateT _isetinteractionlockstate)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetInteractionLockState,
			Value = _isetinteractionlockstate
		};
	}

	public ISetAudioStateT AsISetAudioState()
	{
		return As<ISetAudioStateT>();
	}

	public static IActionParams_Union_1Union FromISetAudioState(ISetAudioStateT _isetaudiostate)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetAudioState,
			Value = _isetaudiostate
		};
	}

	public ISendBattleTagT AsISendBattleTag()
	{
		return As<ISendBattleTagT>();
	}

	public static IActionParams_Union_1Union FromISendBattleTag(ISendBattleTagT _isendbattletag)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISendBattleTag,
			Value = _isendbattletag
		};
	}

	public IPerformerAiSplineMoveT AsIPerformerAiSplineMove()
	{
		return As<IPerformerAiSplineMoveT>();
	}

	public static IActionParams_Union_1Union FromIPerformerAiSplineMove(IPerformerAiSplineMoveT _iperformeraisplinemove)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IPerformerAiSplineMove,
			Value = _iperformeraisplinemove
		};
	}

	public IPerformerAiMoveToT AsIPerformerAiMoveTo()
	{
		return As<IPerformerAiMoveToT>();
	}

	public static IActionParams_Union_1Union FromIPerformerAiMoveTo(IPerformerAiMoveToT _iperformeraimoveto)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IPerformerAiMoveTo,
			Value = _iperformeraimoveto
		};
	}

	public IAddTrialFollowShooterT AsIAddTrialFollowShooter()
	{
		return As<IAddTrialFollowShooterT>();
	}

	public static IActionParams_Union_1Union FromIAddTrialFollowShooter(IAddTrialFollowShooterT _iaddtrialfollowshooter)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IAddTrialFollowShooter,
			Value = _iaddtrialfollowshooter
		};
	}

	public IRemoveTrialFollowShooterT AsIRemoveTrialFollowShooter()
	{
		return As<IRemoveTrialFollowShooterT>();
	}

	public static IActionParams_Union_1Union FromIRemoveTrialFollowShooter(IRemoveTrialFollowShooterT _iremovetrialfollowshooter)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRemoveTrialFollowShooter,
			Value = _iremovetrialfollowshooter
		};
	}

	public IEnableFollowShooterAbilityT AsIEnableFollowShooterAbility()
	{
		return As<IEnableFollowShooterAbilityT>();
	}

	public static IActionParams_Union_1Union FromIEnableFollowShooterAbility(IEnableFollowShooterAbilityT _ienablefollowshooterability)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnableFollowShooterAbility,
			Value = _ienablefollowshooterability
		};
	}

	public IFollowShooterLeisureInteractT AsIFollowShooterLeisureInteract()
	{
		return As<IFollowShooterLeisureInteractT>();
	}

	public static IActionParams_Union_1Union FromIFollowShooterLeisureInteract(IFollowShooterLeisureInteractT _ifollowshooterleisureinteract)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IFollowShooterLeisureInteract,
			Value = _ifollowshooterleisureinteract
		};
	}

	public IClientFollowShooterLeisureInteractT AsIClientFollowShooterLeisureInteract()
	{
		return As<IClientFollowShooterLeisureInteractT>();
	}

	public static IActionParams_Union_1Union FromIClientFollowShooterLeisureInteract(IClientFollowShooterLeisureInteractT _iclientfollowshooterleisureinteract)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IClientFollowShooterLeisureInteract,
			Value = _iclientfollowshooterleisureinteract
		};
	}

	public ICustomJsonT AsICustomJson()
	{
		return As<ICustomJsonT>();
	}

	public static IActionParams_Union_1Union FromICustomJson(ICustomJsonT _icustomjson)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ICustomJson,
			Value = _icustomjson
		};
	}

	public IExecResurrectionT AsIExecResurrection()
	{
		return As<IExecResurrectionT>();
	}

	public static IActionParams_Union_1Union FromIExecResurrection(IExecResurrectionT _iexecresurrection)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IExecResurrection,
			Value = _iexecresurrection
		};
	}

	public IOpenSystemBoardWithReturnT AsIOpenSystemBoardWithReturn()
	{
		return As<IOpenSystemBoardWithReturnT>();
	}

	public static IActionParams_Union_1Union FromIOpenSystemBoardWithReturn(IOpenSystemBoardWithReturnT _iopensystemboardwithreturn)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IOpenSystemBoardWithReturn,
			Value = _iopensystemboardwithreturn
		};
	}

	public IResumeSystemRewardPopupT AsIResumeSystemRewardPopup()
	{
		return As<IResumeSystemRewardPopupT>();
	}

	public static IActionParams_Union_1Union FromIResumeSystemRewardPopup(IResumeSystemRewardPopupT _iresumesystemrewardpopup)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IResumeSystemRewardPopup,
			Value = _iresumesystemrewardpopup
		};
	}

	public IExecRiskHarvestEffectT AsIExecRiskHarvestEffect()
	{
		return As<IExecRiskHarvestEffectT>();
	}

	public static IActionParams_Union_1Union FromIExecRiskHarvestEffect(IExecRiskHarvestEffectT _iexecriskharvesteffect)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IExecRiskHarvestEffect,
			Value = _iexecriskharvesteffect
		};
	}

	public ISetTeleControlT AsISetTeleControl()
	{
		return As<ISetTeleControlT>();
	}

	public static IActionParams_Union_1Union FromISetTeleControl(ISetTeleControlT _isettelecontrol)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetTeleControl,
			Value = _isettelecontrol
		};
	}

	public IMowingTowerGotoNextFloorT AsIMowingTowerGotoNextFloor()
	{
		return As<IMowingTowerGotoNextFloorT>();
	}

	public static IActionParams_Union_1Union FromIMowingTowerGotoNextFloor(IMowingTowerGotoNextFloorT _imowingtowergotonextfloor)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IMowingTowerGotoNextFloor,
			Value = _imowingtowergotonextfloor
		};
	}

	public ISlashAndTowerGotoNextFloorT AsISlashAndTowerGotoNextFloor()
	{
		return As<ISlashAndTowerGotoNextFloorT>();
	}

	public static IActionParams_Union_1Union FromISlashAndTowerGotoNextFloor(ISlashAndTowerGotoNextFloorT _islashandtowergotonextfloor)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISlashAndTowerGotoNextFloor,
			Value = _islashandtowergotonextfloor
		};
	}

	public IRoleTowerGotoNextFloorT AsIRoleTowerGotoNextFloor()
	{
		return As<IRoleTowerGotoNextFloorT>();
	}

	public static IActionParams_Union_1Union FromIRoleTowerGotoNextFloor(IRoleTowerGotoNextFloorT _iroletowergotonextfloor)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRoleTowerGotoNextFloor,
			Value = _iroletowergotonextfloor
		};
	}

	public IVehicleEnterT AsIVehicleEnter()
	{
		return As<IVehicleEnterT>();
	}

	public static IActionParams_Union_1Union FromIVehicleEnter(IVehicleEnterT _ivehicleenter)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IVehicleEnter,
			Value = _ivehicleenter
		};
	}

	public IEnterNpcVehicleT AsIEnterNpcVehicle()
	{
		return As<IEnterNpcVehicleT>();
	}

	public static IActionParams_Union_1Union FromIEnterNpcVehicle(IEnterNpcVehicleT _ienternpcvehicle)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnterNpcVehicle,
			Value = _ienternpcvehicle
		};
	}

	public IVehicleExitPlayerT AsIVehicleExitPlayer()
	{
		return As<IVehicleExitPlayerT>();
	}

	public static IActionParams_Union_1Union FromIVehicleExitPlayer(IVehicleExitPlayerT _ivehicleexitplayer)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IVehicleExitPlayer,
			Value = _ivehicleexitplayer
		};
	}

	public IVehicleExitNpcT AsIVehicleExitNpc()
	{
		return As<IVehicleExitNpcT>();
	}

	public static IActionParams_Union_1Union FromIVehicleExitNpc(IVehicleExitNpcT _ivehicleexitnpc)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IVehicleExitNpc,
			Value = _ivehicleexitnpc
		};
	}

	public ITeleportVehicleT AsITeleportVehicle()
	{
		return As<ITeleportVehicleT>();
	}

	public static IActionParams_Union_1Union FromITeleportVehicle(ITeleportVehicleT _iteleportvehicle)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ITeleportVehicle,
			Value = _iteleportvehicle
		};
	}

	public IClientTeleportVehicleT AsIClientTeleportVehicle()
	{
		return As<IClientTeleportVehicleT>();
	}

	public static IActionParams_Union_1Union FromIClientTeleportVehicle(IClientTeleportVehicleT _iclientteleportvehicle)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IClientTeleportVehicle,
			Value = _iclientteleportvehicle
		};
	}

	public IVehiclePlayPassengerVoiceT AsIVehiclePlayPassengerVoice()
	{
		return As<IVehiclePlayPassengerVoiceT>();
	}

	public static IActionParams_Union_1Union FromIVehiclePlayPassengerVoice(IVehiclePlayPassengerVoiceT _ivehicleplaypassengervoice)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IVehiclePlayPassengerVoice,
			Value = _ivehicleplaypassengervoice
		};
	}

	public IVehicleWaterfallClimbingT AsIVehicleWaterfallClimbing()
	{
		return As<IVehicleWaterfallClimbingT>();
	}

	public static IActionParams_Union_1Union FromIVehicleWaterfallClimbing(IVehicleWaterfallClimbingT _ivehiclewaterfallclimbing)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IVehicleWaterfallClimbing,
			Value = _ivehiclewaterfallclimbing
		};
	}

	public ITeleportToAndEnterVehicleT AsITeleportToAndEnterVehicle()
	{
		return As<ITeleportToAndEnterVehicleT>();
	}

	public static IActionParams_Union_1Union FromITeleportToAndEnterVehicle(ITeleportToAndEnterVehicleT _iteleporttoandentervehicle)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ITeleportToAndEnterVehicle,
			Value = _iteleporttoandentervehicle
		};
	}

	public IVehicleMoveWithPathLineT AsIVehicleMoveWithPathLine()
	{
		return As<IVehicleMoveWithPathLineT>();
	}

	public static IActionParams_Union_1Union FromIVehicleMoveWithPathLine(IVehicleMoveWithPathLineT _ivehiclemovewithpathline)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IVehicleMoveWithPathLine,
			Value = _ivehiclemovewithpathline
		};
	}

	public IVehicleSprintT AsIVehicleSprint()
	{
		return As<IVehicleSprintT>();
	}

	public static IActionParams_Union_1Union FromIVehicleSprint(IVehicleSprintT _ivehiclesprint)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IVehicleSprint,
			Value = _ivehiclesprint
		};
	}

	public IOpenQteActionT AsIOpenQteAction()
	{
		return As<IOpenQteActionT>();
	}

	public static IActionParams_Union_1Union FromIOpenQteAction(IOpenQteActionT _iopenqteaction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IOpenQteAction,
			Value = _iopenqteaction
		};
	}

	public IPlayerInputT AsIPlayerInput()
	{
		return As<IPlayerInputT>();
	}

	public static IActionParams_Union_1Union FromIPlayerInput(IPlayerInputT _iplayerinput)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IPlayerInput,
			Value = _iplayerinput
		};
	}

	public IPreloadActionT AsIPreloadAction()
	{
		return As<IPreloadActionT>();
	}

	public static IActionParams_Union_1Union FromIPreloadAction(IPreloadActionT _ipreloadaction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IPreloadAction,
			Value = _ipreloadaction
		};
	}

	public IRemovePreloadResourceActionT AsIRemovePreloadResourceAction()
	{
		return As<IRemovePreloadResourceActionT>();
	}

	public static IActionParams_Union_1Union FromIRemovePreloadResourceAction(IRemovePreloadResourceActionT _iremovepreloadresourceaction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRemovePreloadResourceAction,
			Value = _iremovepreloadresourceaction
		};
	}

	public IExecAlertSystemActionT AsIExecAlertSystemAction()
	{
		return As<IExecAlertSystemActionT>();
	}

	public static IActionParams_Union_1Union FromIExecAlertSystemAction(IExecAlertSystemActionT _iexecalertsystemaction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IExecAlertSystemAction,
			Value = _iexecalertsystemaction
		};
	}

	public ISetSpineAnimationT AsISetSpineAnimation()
	{
		return As<ISetSpineAnimationT>();
	}

	public static IActionParams_Union_1Union FromISetSpineAnimation(ISetSpineAnimationT _isetspineanimation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetSpineAnimation,
			Value = _isetspineanimation
		};
	}

	public IChangeEntityCampT AsIChangeEntityCamp()
	{
		return As<IChangeEntityCampT>();
	}

	public static IActionParams_Union_1Union FromIChangeEntityCamp(IChangeEntityCampT _ichangeentitycamp)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IChangeEntityCamp,
			Value = _ichangeentitycamp
		};
	}

	public IRecordDungeonEventT AsIRecordDungeonEvent()
	{
		return As<IRecordDungeonEventT>();
	}

	public static IActionParams_Union_1Union FromIRecordDungeonEvent(IRecordDungeonEventT _irecorddungeonevent)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRecordDungeonEvent,
			Value = _irecorddungeonevent
		};
	}

	public IDangoAbyssGotoNextFloorT AsIDangoAbyssGotoNextFloor()
	{
		return As<IDangoAbyssGotoNextFloorT>();
	}

	public static IActionParams_Union_1Union FromIDangoAbyssGotoNextFloor(IDangoAbyssGotoNextFloorT _idangoabyssgotonextfloor)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IDangoAbyssGotoNextFloor,
			Value = _idangoabyssgotonextfloor
		};
	}

	public IDangoAbyssCreateRewardTreasureBoxT AsIDangoAbyssCreateRewardTreasureBox()
	{
		return As<IDangoAbyssCreateRewardTreasureBoxT>();
	}

	public static IActionParams_Union_1Union FromIDangoAbyssCreateRewardTreasureBox(IDangoAbyssCreateRewardTreasureBoxT _idangoabysscreaterewardtreasurebox)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IDangoAbyssCreateRewardTreasureBox,
			Value = _idangoabysscreaterewardtreasurebox
		};
	}

	public IDangoAbyssActivatePortalT AsIDangoAbyssActivatePortal()
	{
		return As<IDangoAbyssActivatePortalT>();
	}

	public static IActionParams_Union_1Union FromIDangoAbyssActivatePortal(IDangoAbyssActivatePortalT _idangoabyssactivateportal)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IDangoAbyssActivatePortal,
			Value = _idangoabyssactivateportal
		};
	}

	public IDangoAbyssReceiveRewardT AsIDangoAbyssReceiveReward()
	{
		return As<IDangoAbyssReceiveRewardT>();
	}

	public static IActionParams_Union_1Union FromIDangoAbyssReceiveReward(IDangoAbyssReceiveRewardT _idangoabyssreceivereward)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IDangoAbyssReceiveReward,
			Value = _idangoabyssreceivereward
		};
	}

	public IRoverRogueActivateT AsIRoverRogueActivate()
	{
		return As<IRoverRogueActivateT>();
	}

	public static IActionParams_Union_1Union FromIRoverRogueActivate(IRoverRogueActivateT _iroverrogueactivate)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRoverRogueActivate,
			Value = _iroverrogueactivate
		};
	}

	public IRoverRogueRoomFinishT AsIRoverRogueRoomFinish()
	{
		return As<IRoverRogueRoomFinishT>();
	}

	public static IActionParams_Union_1Union FromIRoverRogueRoomFinish(IRoverRogueRoomFinishT _iroverrogueroomfinish)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRoverRogueRoomFinish,
			Value = _iroverrogueroomfinish
		};
	}

	public IRoverRogueCreateRoomRewardT AsIRoverRogueCreateRoomReward()
	{
		return As<IRoverRogueCreateRoomRewardT>();
	}

	public static IActionParams_Union_1Union FromIRoverRogueCreateRoomReward(IRoverRogueCreateRoomRewardT _iroverroguecreateroomreward)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRoverRogueCreateRoomReward,
			Value = _iroverroguecreateroomreward
		};
	}

	public IGuestOperateUiAnimationT AsIGuestOperateUiAnimation()
	{
		return As<IGuestOperateUiAnimationT>();
	}

	public static IActionParams_Union_1Union FromIGuestOperateUiAnimation(IGuestOperateUiAnimationT _iguestoperateuianimation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IGuestOperateUiAnimation,
			Value = _iguestoperateuianimation
		};
	}

	public ISlideRailStartT AsISlideRailStart()
	{
		return As<ISlideRailStartT>();
	}

	public static IActionParams_Union_1Union FromISlideRailStart(ISlideRailStartT _isliderailstart)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISlideRailStart,
			Value = _isliderailstart
		};
	}

	public ISlideRailEndT AsISlideRailEnd()
	{
		return As<ISlideRailEndT>();
	}

	public static IActionParams_Union_1Union FromISlideRailEnd(ISlideRailEndT _isliderailend)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISlideRailEnd,
			Value = _isliderailend
		};
	}

	public ISlidePerformStartT AsISlidePerformStart()
	{
		return As<ISlidePerformStartT>();
	}

	public static IActionParams_Union_1Union FromISlidePerformStart(ISlidePerformStartT _islideperformstart)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISlidePerformStart,
			Value = _islideperformstart
		};
	}

	public IBvbSendSystemEventT AsIBvbSendSystemEvent()
	{
		return As<IBvbSendSystemEventT>();
	}

	public static IActionParams_Union_1Union FromIBvbSendSystemEvent(IBvbSendSystemEventT _ibvbsendsystemevent)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IBvbSendSystemEvent,
			Value = _ibvbsendsystemevent
		};
	}

	public IBvbSendAiEventT AsIBvbSendAiEvent()
	{
		return As<IBvbSendAiEventT>();
	}

	public static IActionParams_Union_1Union FromIBvbSendAiEvent(IBvbSendAiEventT _ibvbsendaievent)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IBvbSendAiEvent,
			Value = _ibvbsendaievent
		};
	}

	public IBvbPlayDialogT AsIBvbPlayDialog()
	{
		return As<IBvbPlayDialogT>();
	}

	public static IActionParams_Union_1Union FromIBvbPlayDialog(IBvbPlayDialogT _ibvbplaydialog)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IBvbPlayDialog,
			Value = _ibvbplaydialog
		};
	}

	public IBvbPlayerOperationConstraintT AsIBvbPlayerOperationConstraint()
	{
		return As<IBvbPlayerOperationConstraintT>();
	}

	public static IActionParams_Union_1Union FromIBvbPlayerOperationConstraint(IBvbPlayerOperationConstraintT _ibvbplayeroperationconstraint)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IBvbPlayerOperationConstraint,
			Value = _ibvbplayeroperationconstraint
		};
	}

	public IBvbSkipChallengeT AsIBvbSkipChallenge()
	{
		return As<IBvbSkipChallengeT>();
	}

	public static IActionParams_Union_1Union FromIBvbSkipChallenge(IBvbSkipChallengeT _ibvbskipchallenge)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IBvbSkipChallenge,
			Value = _ibvbskipchallenge
		};
	}

	public IActiveAntiGravitySafePointT AsIActiveAntiGravitySafePoint()
	{
		return As<IActiveAntiGravitySafePointT>();
	}

	public static IActionParams_Union_1Union FromIActiveAntiGravitySafePoint(IActiveAntiGravitySafePointT _iactiveantigravitysafepoint)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IActiveAntiGravitySafePoint,
			Value = _iactiveantigravitysafepoint
		};
	}

	public ISummonEntityT AsISummonEntity()
	{
		return As<ISummonEntityT>();
	}

	public static IActionParams_Union_1Union FromISummonEntity(ISummonEntityT _isummonentity)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISummonEntity,
			Value = _isummonentity
		};
	}

	public IDestroySummonedEntitiesT AsIDestroySummonedEntities()
	{
		return As<IDestroySummonedEntitiesT>();
	}

	public static IActionParams_Union_1Union FromIDestroySummonedEntities(IDestroySummonedEntitiesT _idestroysummonedentities)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IDestroySummonedEntities,
			Value = _idestroysummonedentities
		};
	}

	public ISetupMoraleSystemT AsISetupMoraleSystem()
	{
		return As<ISetupMoraleSystemT>();
	}

	public static IActionParams_Union_1Union FromISetupMoraleSystem(ISetupMoraleSystemT _isetupmoralesystem)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetupMoraleSystem,
			Value = _isetupmoralesystem
		};
	}

	public IGiantToggleModelT AsIGiantToggleModel()
	{
		return As<IGiantToggleModelT>();
	}

	public static IActionParams_Union_1Union FromIGiantToggleModel(IGiantToggleModelT _igianttogglemodel)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IGiantToggleModel,
			Value = _igianttogglemodel
		};
	}

	public IGiantTriggerResponseT AsIGiantTriggerResponse()
	{
		return As<IGiantTriggerResponseT>();
	}

	public static IActionParams_Union_1Union FromIGiantTriggerResponse(IGiantTriggerResponseT _igianttriggerresponse)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IGiantTriggerResponse,
			Value = _igianttriggerresponse
		};
	}

	public IActivateGiantTotalProgressNodeT AsIActivateGiantTotalProgressNode()
	{
		return As<IActivateGiantTotalProgressNodeT>();
	}

	public static IActionParams_Union_1Union FromIActivateGiantTotalProgressNode(IActivateGiantTotalProgressNodeT _iactivategianttotalprogressnode)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IActivateGiantTotalProgressNode,
			Value = _iactivategianttotalprogressnode
		};
	}

	public IRunActorCustomEventT AsIRunActorCustomEvent()
	{
		return As<IRunActorCustomEventT>();
	}

	public static IActionParams_Union_1Union FromIRunActorCustomEvent(IRunActorCustomEventT _irunactorcustomevent)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRunActorCustomEvent,
			Value = _irunactorcustomevent
		};
	}

	public ITriggerSpecificScanEffectT AsITriggerSpecificScanEffect()
	{
		return As<ITriggerSpecificScanEffectT>();
	}

	public static IActionParams_Union_1Union FromITriggerSpecificScanEffect(ITriggerSpecificScanEffectT _itriggerspecificscaneffect)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ITriggerSpecificScanEffect,
			Value = _itriggerspecificscaneffect
		};
	}

	public ISendClientEventT AsISendClientEvent()
	{
		return As<ISendClientEventT>();
	}

	public static IActionParams_Union_1Union FromISendClientEvent(ISendClientEventT _isendclientevent)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISendClientEvent,
			Value = _isendclientevent
		};
	}

	public IScanEnrichmentAreaT AsIScanEnrichmentArea()
	{
		return As<IScanEnrichmentAreaT>();
	}

	public static IActionParams_Union_1Union FromIScanEnrichmentArea(IScanEnrichmentAreaT _iscanenrichmentarea)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IScanEnrichmentArea,
			Value = _iscanenrichmentarea
		};
	}

	public IRequestSystemFunctionT AsIRequestSystemFunction()
	{
		return As<IRequestSystemFunctionT>();
	}

	public static IActionParams_Union_1Union FromIRequestSystemFunction(IRequestSystemFunctionT _irequestsystemfunction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRequestSystemFunction,
			Value = _irequestsystemfunction
		};
	}

	public IReignsSetPropertyVisibleT AsIReignsSetPropertyVisible()
	{
		return As<IReignsSetPropertyVisibleT>();
	}

	public static IActionParams_Union_1Union FromIReignsSetPropertyVisible(IReignsSetPropertyVisibleT _ireignssetpropertyvisible)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IReignsSetPropertyVisible,
			Value = _ireignssetpropertyvisible
		};
	}

	public IReignsChangeBackgroundT AsIReignsChangeBackground()
	{
		return As<IReignsChangeBackgroundT>();
	}

	public static IActionParams_Union_1Union FromIReignsChangeBackground(IReignsChangeBackgroundT _ireignschangebackground)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IReignsChangeBackground,
			Value = _ireignschangebackground
		};
	}

	public IReignsSetUiEffectT AsIReignsSetUiEffect()
	{
		return As<IReignsSetUiEffectT>();
	}

	public static IActionParams_Union_1Union FromIReignsSetUiEffect(IReignsSetUiEffectT _ireignssetuieffect)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IReignsSetUiEffect,
			Value = _ireignssetuieffect
		};
	}

	public IReignsChangePlayerNameT AsIReignsChangePlayerName()
	{
		return As<IReignsChangePlayerNameT>();
	}

	public static IActionParams_Union_1Union FromIReignsChangePlayerName(IReignsChangePlayerNameT _ireignschangeplayername)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IReignsChangePlayerName,
			Value = _ireignschangeplayername
		};
	}

	public IReignsCallCardT AsIReignsCallCard()
	{
		return As<IReignsCallCardT>();
	}

	public static IActionParams_Union_1Union FromIReignsCallCard(IReignsCallCardT _ireignscallcard)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IReignsCallCard,
			Value = _ireignscallcard
		};
	}

	public IReignsTriggerGuideT AsIReignsTriggerGuide()
	{
		return As<IReignsTriggerGuideT>();
	}

	public static IActionParams_Union_1Union FromIReignsTriggerGuide(IReignsTriggerGuideT _ireignstriggerguide)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IReignsTriggerGuide,
			Value = _ireignstriggerguide
		};
	}

	public IReignsAddBuffT AsIReignsAddBuff()
	{
		return As<IReignsAddBuffT>();
	}

	public static IActionParams_Union_1Union FromIReignsAddBuff(IReignsAddBuffT _ireignsaddbuff)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IReignsAddBuff,
			Value = _ireignsaddbuff
		};
	}

	public IReignsCheckSettleT AsIReignsCheckSettle()
	{
		return As<IReignsCheckSettleT>();
	}

	public static IActionParams_Union_1Union FromIReignsCheckSettle(IReignsCheckSettleT _ireignschecksettle)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IReignsCheckSettle,
			Value = _ireignschecksettle
		};
	}

	public ISetNpcGroupPerformT AsISetNpcGroupPerform()
	{
		return As<ISetNpcGroupPerformT>();
	}

	public static IActionParams_Union_1Union FromISetNpcGroupPerform(ISetNpcGroupPerformT _isetnpcgroupperform)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetNpcGroupPerform,
			Value = _isetnpcgroupperform
		};
	}

	public IRemoveNpcGroupPerformT AsIRemoveNpcGroupPerform()
	{
		return As<IRemoveNpcGroupPerformT>();
	}

	public static IActionParams_Union_1Union FromIRemoveNpcGroupPerform(IRemoveNpcGroupPerformT _iremovenpcgroupperform)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRemoveNpcGroupPerform,
			Value = _iremovenpcgroupperform
		};
	}

	public IEnableEntityLookAtT AsIEnableEntityLookAt()
	{
		return As<IEnableEntityLookAtT>();
	}

	public static IActionParams_Union_1Union FromIEnableEntityLookAt(IEnableEntityLookAtT _ienableentitylookat)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnableEntityLookAt,
			Value = _ienableentitylookat
		};
	}

	public IDisableEntityLookAtT AsIDisableEntityLookAt()
	{
		return As<IDisableEntityLookAtT>();
	}

	public static IActionParams_Union_1Union FromIDisableEntityLookAt(IDisableEntityLookAtT _idisableentitylookat)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IDisableEntityLookAt,
			Value = _idisableentitylookat
		};
	}

	public IOverrideAiBehaviorTreeT AsIOverrideAiBehaviorTree()
	{
		return As<IOverrideAiBehaviorTreeT>();
	}

	public static IActionParams_Union_1Union FromIOverrideAiBehaviorTree(IOverrideAiBehaviorTreeT _ioverrideaibehaviortree)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IOverrideAiBehaviorTree,
			Value = _ioverrideaibehaviortree
		};
	}

	public IRestoreAiBehaviorTreeT AsIRestoreAiBehaviorTree()
	{
		return As<IRestoreAiBehaviorTreeT>();
	}

	public static IActionParams_Union_1Union FromIRestoreAiBehaviorTree(IRestoreAiBehaviorTreeT _irestoreaibehaviortree)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRestoreAiBehaviorTree,
			Value = _irestoreaibehaviortree
		};
	}

	public IFlowDefineNpcGroupPerformT AsIFlowDefineNpcGroupPerform()
	{
		return As<IFlowDefineNpcGroupPerformT>();
	}

	public static IActionParams_Union_1Union FromIFlowDefineNpcGroupPerform(IFlowDefineNpcGroupPerformT _iflowdefinenpcgroupperform)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IFlowDefineNpcGroupPerform,
			Value = _iflowdefinenpcgroupperform
		};
	}

	public ISeqEventAddTagToSelfT AsISeqEventAddTagToSelf()
	{
		return As<ISeqEventAddTagToSelfT>();
	}

	public static IActionParams_Union_1Union FromISeqEventAddTagToSelf(ISeqEventAddTagToSelfT _iseqeventaddtagtoself)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISeqEventAddTagToSelf,
			Value = _iseqeventaddtagtoself
		};
	}

	public ISeqEventFireBulletT AsISeqEventFireBullet()
	{
		return As<ISeqEventFireBulletT>();
	}

	public static IActionParams_Union_1Union FromISeqEventFireBullet(ISeqEventFireBulletT _iseqeventfirebullet)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISeqEventFireBullet,
			Value = _iseqeventfirebullet
		};
	}

	public ITrapDefenseChangeMiniMapT AsITrapDefenseChangeMiniMap()
	{
		return As<ITrapDefenseChangeMiniMapT>();
	}

	public static IActionParams_Union_1Union FromITrapDefenseChangeMiniMap(ITrapDefenseChangeMiniMapT _itrapdefensechangeminimap)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ITrapDefenseChangeMiniMap,
			Value = _itrapdefensechangeminimap
		};
	}

	public ITrapDefensePlayerOperationConstraintT AsITrapDefensePlayerOperationConstraint()
	{
		return As<ITrapDefensePlayerOperationConstraintT>();
	}

	public static IActionParams_Union_1Union FromITrapDefensePlayerOperationConstraint(ITrapDefensePlayerOperationConstraintT _itrapdefenseplayeroperationconstraint)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ITrapDefensePlayerOperationConstraint,
			Value = _itrapdefenseplayeroperationconstraint
		};
	}

	public IHonamiStoryInteractPickUpT AsIHonamiStoryInteractPickUp()
	{
		return As<IHonamiStoryInteractPickUpT>();
	}

	public static IActionParams_Union_1Union FromIHonamiStoryInteractPickUp(IHonamiStoryInteractPickUpT _ihonamistoryinteractpickup)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IHonamiStoryInteractPickUp,
			Value = _ihonamistoryinteractpickup
		};
	}

	public IHonamiStoryReceiveCorruptedChestRewardT AsIHonamiStoryReceiveCorruptedChestReward()
	{
		return As<IHonamiStoryReceiveCorruptedChestRewardT>();
	}

	public static IActionParams_Union_1Union FromIHonamiStoryReceiveCorruptedChestReward(IHonamiStoryReceiveCorruptedChestRewardT _ihonamistoryreceivecorruptedchestreward)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IHonamiStoryReceiveCorruptedChestReward,
			Value = _ihonamistoryreceivecorruptedchestreward
		};
	}

	public IHonamiStoryActivateSafeEvacuationT AsIHonamiStoryActivateSafeEvacuation()
	{
		return As<IHonamiStoryActivateSafeEvacuationT>();
	}

	public static IActionParams_Union_1Union FromIHonamiStoryActivateSafeEvacuation(IHonamiStoryActivateSafeEvacuationT _ihonamistoryactivatesafeevacuation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IHonamiStoryActivateSafeEvacuation,
			Value = _ihonamistoryactivatesafeevacuation
		};
	}

	public IHonamiStorySetFormationT AsIHonamiStorySetFormation()
	{
		return As<IHonamiStorySetFormationT>();
	}

	public static IActionParams_Union_1Union FromIHonamiStorySetFormation(IHonamiStorySetFormationT _ihonamistorysetformation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IHonamiStorySetFormation,
			Value = _ihonamistorysetformation
		};
	}

	public IHonamiStoryGetItemT AsIHonamiStoryGetItem()
	{
		return As<IHonamiStoryGetItemT>();
	}

	public static IActionParams_Union_1Union FromIHonamiStoryGetItem(IHonamiStoryGetItemT _ihonamistorygetitem)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IHonamiStoryGetItem,
			Value = _ihonamistorygetitem
		};
	}

	public IInfrActivityUpgradeInfrastructureT AsIInfrActivityUpgradeInfrastructure()
	{
		return As<IInfrActivityUpgradeInfrastructureT>();
	}

	public static IActionParams_Union_1Union FromIInfrActivityUpgradeInfrastructure(IInfrActivityUpgradeInfrastructureT _iinfractivityupgradeinfrastructure)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IInfrActivityUpgradeInfrastructure,
			Value = _iinfractivityupgradeinfrastructure
		};
	}

	public IPlayWalkingOverlayMontageT AsIPlayWalkingOverlayMontage()
	{
		return As<IPlayWalkingOverlayMontageT>();
	}

	public static IActionParams_Union_1Union FromIPlayWalkingOverlayMontage(IPlayWalkingOverlayMontageT _iplaywalkingoverlaymontage)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IPlayWalkingOverlayMontage,
			Value = _iplaywalkingoverlaymontage
		};
	}

	public IEnableKey4FuncT AsIEnableKey4Func()
	{
		return As<IEnableKey4FuncT>();
	}

	public static IActionParams_Union_1Union FromIEnableKey4Func(IEnableKey4FuncT _ienablekey4func)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnableKey4Func,
			Value = _ienablekey4func
		};
	}

	public IChangeNpcAbpStateT AsIChangeNpcAbpState()
	{
		return As<IChangeNpcAbpStateT>();
	}

	public static IActionParams_Union_1Union FromIChangeNpcAbpState(IChangeNpcAbpStateT _ichangenpcabpstate)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IChangeNpcAbpState,
			Value = _ichangenpcabpstate
		};
	}

	public IOverrideAbpAnimSchemeT AsIOverrideAbpAnimScheme()
	{
		return As<IOverrideAbpAnimSchemeT>();
	}

	public static IActionParams_Union_1Union FromIOverrideAbpAnimScheme(IOverrideAbpAnimSchemeT _ioverrideabpanimscheme)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IOverrideAbpAnimScheme,
			Value = _ioverrideabpanimscheme
		};
	}

	public ICloseWalkingOverlayMontageT AsICloseWalkingOverlayMontage()
	{
		return As<ICloseWalkingOverlayMontageT>();
	}

	public static IActionParams_Union_1Union FromICloseWalkingOverlayMontage(ICloseWalkingOverlayMontageT _iclosewalkingoverlaymontage)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ICloseWalkingOverlayMontage,
			Value = _iclosewalkingoverlaymontage
		};
	}

	public ISetMotorSpeedT AsISetMotorSpeed()
	{
		return As<ISetMotorSpeedT>();
	}

	public static IActionParams_Union_1Union FromISetMotorSpeed(ISetMotorSpeedT _isetmotorspeed)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetMotorSpeed,
			Value = _isetmotorspeed
		};
	}

	public IVehicleSetSpeedImmediatelyT AsIVehicleSetSpeedImmediately()
	{
		return As<IVehicleSetSpeedImmediatelyT>();
	}

	public static IActionParams_Union_1Union FromIVehicleSetSpeedImmediately(IVehicleSetSpeedImmediatelyT _ivehiclesetspeedimmediately)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IVehicleSetSpeedImmediately,
			Value = _ivehiclesetspeedimmediately
		};
	}

	public IStartMotorCruiseT AsIStartMotorCruise()
	{
		return As<IStartMotorCruiseT>();
	}

	public static IActionParams_Union_1Union FromIStartMotorCruise(IStartMotorCruiseT _istartmotorcruise)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IStartMotorCruise,
			Value = _istartmotorcruise
		};
	}

	public IStopMotorCruiseT AsIStopMotorCruise()
	{
		return As<IStopMotorCruiseT>();
	}

	public static IActionParams_Union_1Union FromIStopMotorCruise(IStopMotorCruiseT _istopmotorcruise)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IStopMotorCruise,
			Value = _istopmotorcruise
		};
	}

	public IDriveMotorInSpecConfigT AsIDriveMotorInSpecConfig()
	{
		return As<IDriveMotorInSpecConfigT>();
	}

	public static IActionParams_Union_1Union FromIDriveMotorInSpecConfig(IDriveMotorInSpecConfigT _idrivemotorinspecconfig)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IDriveMotorInSpecConfig,
			Value = _idrivemotorinspecconfig
		};
	}

	public IMotorSoarInWindFieldT AsIMotorSoarInWindField()
	{
		return As<IMotorSoarInWindFieldT>();
	}

	public static IActionParams_Union_1Union FromIMotorSoarInWindField(IMotorSoarInWindFieldT _imotorsoarinwindfield)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IMotorSoarInWindField,
			Value = _imotorsoarinwindfield
		};
	}

	public ISetSkillBtnEffectT AsISetSkillBtnEffect()
	{
		return As<ISetSkillBtnEffectT>();
	}

	public static IActionParams_Union_1Union FromISetSkillBtnEffect(ISetSkillBtnEffectT _isetskillbtneffect)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetSkillBtnEffect,
			Value = _isetskillbtneffect
		};
	}

	public ICollectSunSpiritT AsICollectSunSpirit()
	{
		return As<ICollectSunSpiritT>();
	}

	public static IActionParams_Union_1Union FromICollectSunSpirit(ICollectSunSpiritT _icollectsunspirit)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ICollectSunSpirit,
			Value = _icollectsunspirit
		};
	}

	public IPerformSunSpiritGearRoundTripT AsIPerformSunSpiritGearRoundTrip()
	{
		return As<IPerformSunSpiritGearRoundTripT>();
	}

	public static IActionParams_Union_1Union FromIPerformSunSpiritGearRoundTrip(IPerformSunSpiritGearRoundTripT _iperformsunspiritgearroundtrip)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IPerformSunSpiritGearRoundTrip,
			Value = _iperformsunspiritgearroundtrip
		};
	}

	public ITriggerDeadeyeModeT AsITriggerDeadeyeMode()
	{
		return As<ITriggerDeadeyeModeT>();
	}

	public static IActionParams_Union_1Union FromITriggerDeadeyeMode(ITriggerDeadeyeModeT _itriggerdeadeyemode)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ITriggerDeadeyeMode,
			Value = _itriggerdeadeyemode
		};
	}

	public ITriggerSystemRandomPlotT AsITriggerSystemRandomPlot()
	{
		return As<ITriggerSystemRandomPlotT>();
	}

	public static IActionParams_Union_1Union FromITriggerSystemRandomPlot(ITriggerSystemRandomPlotT _itriggersystemrandomplot)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ITriggerSystemRandomPlot,
			Value = _itriggersystemrandomplot
		};
	}

	public ISetAudioEnableT AsISetAudioEnable()
	{
		return As<ISetAudioEnableT>();
	}

	public static IActionParams_Union_1Union FromISetAudioEnable(ISetAudioEnableT _isetaudioenable)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetAudioEnable,
			Value = _isetaudioenable
		};
	}

	public IPhoneSystemInteractT AsIPhoneSystemInteract()
	{
		return As<IPhoneSystemInteractT>();
	}

	public static IActionParams_Union_1Union FromIPhoneSystemInteract(IPhoneSystemInteractT _iphonesysteminteract)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IPhoneSystemInteract,
			Value = _iphonesysteminteract
		};
	}

	public IRollBlockGetRewardT AsIRollBlockGetReward()
	{
		return As<IRollBlockGetRewardT>();
	}

	public static IActionParams_Union_1Union FromIRollBlockGetReward(IRollBlockGetRewardT _irollblockgetreward)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IRollBlockGetReward,
			Value = _irollblockgetreward
		};
	}

	public IEnterMovieModeT AsIEnterMovieMode()
	{
		return As<IEnterMovieModeT>();
	}

	public static IActionParams_Union_1Union FromIEnterMovieMode(IEnterMovieModeT _ientermoviemode)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnterMovieMode,
			Value = _ientermoviemode
		};
	}

	public IExitMovieModeT AsIExitMovieMode()
	{
		return As<IExitMovieModeT>();
	}

	public static IActionParams_Union_1Union FromIExitMovieMode(IExitMovieModeT _iexitmoviemode)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IExitMovieMode,
			Value = _iexitmoviemode
		};
	}

	public IStartRoadNetworkNavigationT AsIStartRoadNetworkNavigation()
	{
		return As<IStartRoadNetworkNavigationT>();
	}

	public static IActionParams_Union_1Union FromIStartRoadNetworkNavigation(IStartRoadNetworkNavigationT _istartroadnetworknavigation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IStartRoadNetworkNavigation,
			Value = _istartroadnetworknavigation
		};
	}

	public ISetWayOccupancyStateT AsISetWayOccupancyState()
	{
		return As<ISetWayOccupancyStateT>();
	}

	public static IActionParams_Union_1Union FromISetWayOccupancyState(ISetWayOccupancyStateT _isetwayoccupancystate)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetWayOccupancyState,
			Value = _isetwayoccupancystate
		};
	}

	public IEnterPatrolStateT AsIEnterPatrolState()
	{
		return As<IEnterPatrolStateT>();
	}

	public static IActionParams_Union_1Union FromIEnterPatrolState(IEnterPatrolStateT _ienterpatrolstate)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IEnterPatrolState,
			Value = _ienterpatrolstate
		};
	}

	public IPerformAiHideSelfT AsIPerformAiHideSelf()
	{
		return As<IPerformAiHideSelfT>();
	}

	public static IActionParams_Union_1Union FromIPerformAiHideSelf(IPerformAiHideSelfT _iperformaihideself)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IPerformAiHideSelf,
			Value = _iperformaihideself
		};
	}

	public ISendSceneActorEventT AsISendSceneActorEvent()
	{
		return As<ISendSceneActorEventT>();
	}

	public static IActionParams_Union_1Union FromISendSceneActorEvent(ISendSceneActorEventT _isendsceneactorevent)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISendSceneActorEvent,
			Value = _isendsceneactorevent
		};
	}

	public IExecBpActorFuncT AsIExecBpActorFunc()
	{
		return As<IExecBpActorFuncT>();
	}

	public static IActionParams_Union_1Union FromIExecBpActorFunc(IExecBpActorFuncT _iexecbpactorfunc)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IExecBpActorFunc,
			Value = _iexecbpactorfunc
		};
	}

	public IResetPlayerPosWithPresentationT AsIResetPlayerPosWithPresentation()
	{
		return As<IResetPlayerPosWithPresentationT>();
	}

	public static IActionParams_Union_1Union FromIResetPlayerPosWithPresentation(IResetPlayerPosWithPresentationT _iresetplayerposwithpresentation)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IResetPlayerPosWithPresentation,
			Value = _iresetplayerposwithpresentation
		};
	}

	public IDrinksRollRoleRequirementT AsIDrinksRollRoleRequirement()
	{
		return As<IDrinksRollRoleRequirementT>();
	}

	public static IActionParams_Union_1Union FromIDrinksRollRoleRequirement(IDrinksRollRoleRequirementT _idrinksrollrolerequirement)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IDrinksRollRoleRequirement,
			Value = _idrinksrollrolerequirement
		};
	}

	public ISetBlendAnimT AsISetBlendAnim()
	{
		return As<ISetBlendAnimT>();
	}

	public static IActionParams_Union_1Union FromISetBlendAnim(ISetBlendAnimT _isetblendanim)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetBlendAnim,
			Value = _isetblendanim
		};
	}

	public IReportTrackingEventT AsIReportTrackingEvent()
	{
		return As<IReportTrackingEventT>();
	}

	public static IActionParams_Union_1Union FromIReportTrackingEvent(IReportTrackingEventT _ireporttrackingevent)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IReportTrackingEvent,
			Value = _ireporttrackingevent
		};
	}

	public ITetrisThrowBlockT AsITetrisThrowBlock()
	{
		return As<ITetrisThrowBlockT>();
	}

	public static IActionParams_Union_1Union FromITetrisThrowBlock(ITetrisThrowBlockT _itetristhrowblock)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ITetrisThrowBlock,
			Value = _itetristhrowblock
		};
	}

	public ITetrisGameCompleteT AsITetrisGameComplete()
	{
		return As<ITetrisGameCompleteT>();
	}

	public static IActionParams_Union_1Union FromITetrisGameComplete(ITetrisGameCompleteT _itetrisgamecomplete)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ITetrisGameComplete,
			Value = _itetrisgamecomplete
		};
	}

	public ITetrisTriggerDelayFallT AsITetrisTriggerDelayFall()
	{
		return As<ITetrisTriggerDelayFallT>();
	}

	public static IActionParams_Union_1Union FromITetrisTriggerDelayFall(ITetrisTriggerDelayFallT _itetristriggerdelayfall)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ITetrisTriggerDelayFall,
			Value = _itetristriggerdelayfall
		};
	}

	public IBossPilingRandomBuffT AsIBossPilingRandomBuff()
	{
		return As<IBossPilingRandomBuffT>();
	}

	public static IActionParams_Union_1Union FromIBossPilingRandomBuff(IBossPilingRandomBuffT _ibosspilingrandombuff)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IBossPilingRandomBuff,
			Value = _ibosspilingrandombuff
		};
	}

	public IBossPilingEnterNextInstT AsIBossPilingEnterNextInst()
	{
		return As<IBossPilingEnterNextInstT>();
	}

	public static IActionParams_Union_1Union FromIBossPilingEnterNextInst(IBossPilingEnterNextInstT _ibosspilingenternextinst)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IBossPilingEnterNextInst,
			Value = _ibosspilingenternextinst
		};
	}

	public IOpenQuickHackSystemT AsIOpenQuickHackSystem()
	{
		return As<IOpenQuickHackSystemT>();
	}

	public static IActionParams_Union_1Union FromIOpenQuickHackSystem(IOpenQuickHackSystemT _iopenquickhacksystem)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IOpenQuickHackSystem,
			Value = _iopenquickhacksystem
		};
	}

	public IDollGrabItemDeliveryT AsIDollGrabItemDelivery()
	{
		return As<IDollGrabItemDeliveryT>();
	}

	public static IActionParams_Union_1Union FromIDollGrabItemDelivery(IDollGrabItemDeliveryT _idollgrabitemdelivery)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IDollGrabItemDelivery,
			Value = _idollgrabitemdelivery
		};
	}

	public ISheriffUnlockClueT AsISheriffUnlockClue()
	{
		return As<ISheriffUnlockClueT>();
	}

	public static IActionParams_Union_1Union FromISheriffUnlockClue(ISheriffUnlockClueT _isheriffunlockclue)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISheriffUnlockClue,
			Value = _isheriffunlockclue
		};
	}

	public ISheriffUnlockProgressT AsISheriffUnlockProgress()
	{
		return As<ISheriffUnlockProgressT>();
	}

	public static IActionParams_Union_1Union FromISheriffUnlockProgress(ISheriffUnlockProgressT _isheriffunlockprogress)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISheriffUnlockProgress,
			Value = _isheriffunlockprogress
		};
	}

	public ISheriffChangeCriminalStateT AsISheriffChangeCriminalState()
	{
		return As<ISheriffChangeCriminalStateT>();
	}

	public static IActionParams_Union_1Union FromISheriffChangeCriminalState(ISheriffChangeCriminalStateT _isheriffchangecriminalstate)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISheriffChangeCriminalState,
			Value = _isheriffchangecriminalstate
		};
	}

	public ISheriffChangeCriminalIdentityT AsISheriffChangeCriminalIdentity()
	{
		return As<ISheriffChangeCriminalIdentityT>();
	}

	public static IActionParams_Union_1Union FromISheriffChangeCriminalIdentity(ISheriffChangeCriminalIdentityT _isheriffchangecriminalidentity)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISheriffChangeCriminalIdentity,
			Value = _isheriffchangecriminalidentity
		};
	}

	public ISheriffUnlockEndingT AsISheriffUnlockEnding()
	{
		return As<ISheriffUnlockEndingT>();
	}

	public static IActionParams_Union_1Union FromISheriffUnlockEnding(ISheriffUnlockEndingT _isheriffunlockending)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISheriffUnlockEnding,
			Value = _isheriffunlockending
		};
	}

	public ISetTargetElementalAbilityT AsISetTargetElementalAbility()
	{
		return As<ISetTargetElementalAbilityT>();
	}

	public static IActionParams_Union_1Union FromISetTargetElementalAbility(ISetTargetElementalAbilityT _isettargetelementalability)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetTargetElementalAbility,
			Value = _isettargetelementalability
		};
	}

	public IToggleEntityElementalAbilityT AsIToggleEntityElementalAbility()
	{
		return As<IToggleEntityElementalAbilityT>();
	}

	public static IActionParams_Union_1Union FromIToggleEntityElementalAbility(IToggleEntityElementalAbilityT _itoggleentityelementalability)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IToggleEntityElementalAbility,
			Value = _itoggleentityelementalability
		};
	}

	public ICaptureElementalBoxT AsICaptureElementalBox()
	{
		return As<ICaptureElementalBoxT>();
	}

	public static IActionParams_Union_1Union FromICaptureElementalBox(ICaptureElementalBoxT _icaptureelementalbox)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ICaptureElementalBox,
			Value = _icaptureelementalbox
		};
	}

	public IChangeElementalBoxStateT AsIChangeElementalBoxState()
	{
		return As<IChangeElementalBoxStateT>();
	}

	public static IActionParams_Union_1Union FromIChangeElementalBoxState(IChangeElementalBoxStateT _ichangeelementalboxstate)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IChangeElementalBoxState,
			Value = _ichangeelementalboxstate
		};
	}

	public ISetElementalBoxToTargetT AsISetElementalBoxToTarget()
	{
		return As<ISetElementalBoxToTargetT>();
	}

	public static IActionParams_Union_1Union FromISetElementalBoxToTarget(ISetElementalBoxToTargetT _isetelementalboxtotarget)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISetElementalBoxToTarget,
			Value = _isetelementalboxtotarget
		};
	}

	public ISeasonWeatherSetRotationLockT AsISeasonWeatherSetRotationLock()
	{
		return As<ISeasonWeatherSetRotationLockT>();
	}

	public static IActionParams_Union_1Union FromISeasonWeatherSetRotationLock(ISeasonWeatherSetRotationLockT _iseasonweathersetrotationlock)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISeasonWeatherSetRotationLock,
			Value = _iseasonweathersetrotationlock
		};
	}

	public ISeasonWeatherChangeToT AsISeasonWeatherChangeTo()
	{
		return As<ISeasonWeatherChangeToT>();
	}

	public static IActionParams_Union_1Union FromISeasonWeatherChangeTo(ISeasonWeatherChangeToT _iseasonweatherchangeto)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISeasonWeatherChangeTo,
			Value = _iseasonweatherchangeto
		};
	}

	public ISeasonWeatherUnlockSpecialT AsISeasonWeatherUnlockSpecial()
	{
		return As<ISeasonWeatherUnlockSpecialT>();
	}

	public static IActionParams_Union_1Union FromISeasonWeatherUnlockSpecial(ISeasonWeatherUnlockSpecialT _iseasonweatherunlockspecial)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ISeasonWeatherUnlockSpecial,
			Value = _iseasonweatherunlockspecial
		};
	}

	public IHandBookModifySystemProgressT AsIHandBookModifySystemProgress()
	{
		return As<IHandBookModifySystemProgressT>();
	}

	public static IActionParams_Union_1Union FromIHandBookModifySystemProgress(IHandBookModifySystemProgressT _ihandbookmodifysystemprogress)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IHandBookModifySystemProgress,
			Value = _ihandbookmodifysystemprogress
		};
	}

	public IClientExecEntityPrefabActionT AsIClientExecEntityPrefabAction()
	{
		return As<IClientExecEntityPrefabActionT>();
	}

	public static IActionParams_Union_1Union FromIClientExecEntityPrefabAction(IClientExecEntityPrefabActionT _iclientexecentityprefabaction)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.IClientExecEntityPrefabAction,
			Value = _iclientexecentityprefabaction
		};
	}

	public ILiveSetUiT AsILiveSetUi()
	{
		return As<ILiveSetUiT>();
	}

	public static IActionParams_Union_1Union FromILiveSetUi(ILiveSetUiT _ilivesetui)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ILiveSetUi,
			Value = _ilivesetui
		};
	}

	public ILiveSetDanmakuT AsILiveSetDanmaku()
	{
		return As<ILiveSetDanmakuT>();
	}

	public static IActionParams_Union_1Union FromILiveSetDanmaku(ILiveSetDanmakuT _ilivesetdanmaku)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ILiveSetDanmaku,
			Value = _ilivesetdanmaku
		};
	}

	public ILiveSetParamT AsILiveSetParam()
	{
		return As<ILiveSetParamT>();
	}

	public static IActionParams_Union_1Union FromILiveSetParam(ILiveSetParamT _ilivesetparam)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ILiveSetParam,
			Value = _ilivesetparam
		};
	}

	public ILiveSetScT AsILiveSetSc()
	{
		return As<ILiveSetScT>();
	}

	public static IActionParams_Union_1Union FromILiveSetSc(ILiveSetScT _ilivesetsc)
	{
		return new IActionParams_Union_1Union
		{
			Type = IActionParams_Union_1.ILiveSetSc,
			Value = _ilivesetsc
		};
	}

	public static int Pack(FlatBufferBuilder builder, IActionParams_Union_1Union _o)
	{
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_055e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0720: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0744: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Unknown result type (might be due to invalid IL or missing references)
		//IL_082e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_0876: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_08be: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0906: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_092a: Unknown result type (might be due to invalid IL or missing references)
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		//IL_094e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0960: Unknown result type (might be due to invalid IL or missing references)
		//IL_0972: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_0996: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09de: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ada: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0daa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffc: Unknown result type (might be due to invalid IL or missing references)
		//IL_100e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1020: Unknown result type (might be due to invalid IL or missing references)
		//IL_1032: Unknown result type (might be due to invalid IL or missing references)
		//IL_1044: Unknown result type (might be due to invalid IL or missing references)
		//IL_1056: Unknown result type (might be due to invalid IL or missing references)
		//IL_1068: Unknown result type (might be due to invalid IL or missing references)
		//IL_107a: Unknown result type (might be due to invalid IL or missing references)
		//IL_108c: Unknown result type (might be due to invalid IL or missing references)
		//IL_109e: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_110a: Unknown result type (might be due to invalid IL or missing references)
		//IL_111c: Unknown result type (might be due to invalid IL or missing references)
		//IL_112e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1140: Unknown result type (might be due to invalid IL or missing references)
		//IL_1152: Unknown result type (might be due to invalid IL or missing references)
		//IL_1164: Unknown result type (might be due to invalid IL or missing references)
		//IL_1176: Unknown result type (might be due to invalid IL or missing references)
		//IL_1188: Unknown result type (might be due to invalid IL or missing references)
		//IL_119a: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_11be: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1206: Unknown result type (might be due to invalid IL or missing references)
		//IL_1218: Unknown result type (might be due to invalid IL or missing references)
		//IL_122a: Unknown result type (might be due to invalid IL or missing references)
		//IL_123c: Unknown result type (might be due to invalid IL or missing references)
		//IL_124e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1260: Unknown result type (might be due to invalid IL or missing references)
		//IL_1272: Unknown result type (might be due to invalid IL or missing references)
		//IL_1284: Unknown result type (might be due to invalid IL or missing references)
		//IL_1296: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IActionParams_Union_1.IAxisLockScreenConfig => IAxisLockScreenConfig.Pack(builder, _o.AsIAxisLockScreenConfig()).Value, 
			IActionParams_Union_1.IAdjustPlayerCamera => IAdjustPlayerCamera.Pack(builder, _o.AsIAdjustPlayerCamera()).Value, 
			IActionParams_Union_1.IRestorePlayerCameraAdjustment => IRestorePlayerCameraAdjustment.Pack(builder, _o.AsIRestorePlayerCameraAdjustment()).Value, 
			IActionParams_Union_1.IAdjustPlayerCameraGravity => IAdjustPlayerCameraGravity.Pack(builder, _o.AsIAdjustPlayerCameraGravity()).Value, 
			IActionParams_Union_1.IEnterMovieCamera => IEnterMovieCamera.Pack(builder, _o.AsIEnterMovieCamera()).Value, 
			IActionParams_Union_1.IExitMovieCamera => IExitMovieCamera.Pack(builder, _o.AsIExitMovieCamera()).Value, 
			IActionParams_Union_1.IResetPlayerCameraFocus => IResetPlayerCameraFocus.Pack(builder, _o.AsIResetPlayerCameraFocus()).Value, 
			IActionParams_Union_1.IUsePhantomSkill => IUsePhantomSkill.Pack(builder, _o.AsIUsePhantomSkill()).Value, 
			IActionParams_Union_1.IChangePhantomFormation => IChangePhantomFormation.Pack(builder, _o.AsIChangePhantomFormation()).Value, 
			IActionParams_Union_1.IRestorePhantomFormation => IRestorePhantomFormation.Pack(builder, _o.AsIRestorePhantomFormation()).Value, 
			IActionParams_Union_1.IEnterOrbitalCamera => IEnterOrbitalCamera.Pack(builder, _o.AsIEnterOrbitalCamera()).Value, 
			IActionParams_Union_1.IExitOrbitalCamera => IExitOrbitalCamera.Pack(builder, _o.AsIExitOrbitalCamera()).Value, 
			IActionParams_Union_1.IEnableSplineMoveModel => IEnableSplineMoveModel.Pack(builder, _o.AsIEnableSplineMoveModel()).Value, 
			IActionParams_Union_1.IEnableActor => IEnableActor.Pack(builder, _o.AsIEnableActor()).Value, 
			IActionParams_Union_1.ISetSportsState => ISetSportsState.Pack(builder, _o.AsISetSportsState()).Value, 
			IActionParams_Union_1.ISetExploreState => ISetExploreState.Pack(builder, _o.AsISetExploreState()).Value, 
			IActionParams_Union_1.IModifyActorMaterial => IModifyActorMaterial.Pack(builder, _o.AsIModifyActorMaterial()).Value, 
			IActionParams_Union_1.IModifyActorMaterialParamBySplineProgress => IModifyActorMaterialParamBySplineProgress.Pack(builder, _o.AsIModifyActorMaterialParamBySplineProgress()).Value, 
			IActionParams_Union_1.IModifyActorMedia => IModifyActorMedia.Pack(builder, _o.AsIModifyActorMedia()).Value, 
			IActionParams_Union_1.IPlayLevelSequence => IPlayLevelSequence.Pack(builder, _o.AsIPlayLevelSequence()).Value, 
			IActionParams_Union_1.IEnableTakePhotoClip => IEnableTakePhotoClip.Pack(builder, _o.AsIEnableTakePhotoClip()).Value, 
			IActionParams_Union_1.IToggleAirWall => IToggleAirWall.Pack(builder, _o.AsIToggleAirWall()).Value, 
			IActionParams_Union_1.ITriggerCameraShake => ITriggerCameraShake.Pack(builder, _o.AsITriggerCameraShake()).Value, 
			IActionParams_Union_1.ITriggerGamepadShake => ITriggerGamepadShake.Pack(builder, _o.AsITriggerGamepadShake()).Value, 
			IActionParams_Union_1.IPlayRegisteredMontage => IPlayRegisteredMontage.Pack(builder, _o.AsIPlayRegisteredMontage()).Value, 
			IActionParams_Union_1.ICreatePrefab => ICreatePrefab.Pack(builder, _o.AsICreatePrefab()).Value, 
			IActionParams_Union_1.IDestroyPrefab => IDestroyPrefab.Pack(builder, _o.AsIDestroyPrefab()).Value, 
			IActionParams_Union_1.ISetDataLayerTransitions => ISetDataLayerTransitions.Pack(builder, _o.AsISetDataLayerTransitions()).Value, 
			IActionParams_Union_1.IEnableAoiNotify => IEnableAoiNotify.Pack(builder, _o.AsIEnableAoiNotify()).Value, 
			IActionParams_Union_1.IRecoverDurability => IRecoverDurability.Pack(builder, _o.AsIRecoverDurability()).Value, 
			IActionParams_Union_1.ISetPlayerOperationRestriction => ISetPlayerOperationRestriction.Pack(builder, _o.AsISetPlayerOperationRestriction()).Value, 
			IActionParams_Union_1.IEnableAllPlayerOperation => IEnableAllPlayerOperation.Pack(builder, _o.AsIEnableAllPlayerOperation()).Value, 
			IActionParams_Union_1.IDisableAllPlayerOperation => IDisableAllPlayerOperation.Pack(builder, _o.AsIDisableAllPlayerOperation()).Value, 
			IActionParams_Union_1.IDisableModulePlayerOperation => IDisableModulePlayerOperation.Pack(builder, _o.AsIDisableModulePlayerOperation()).Value, 
			IActionParams_Union_1.IClientSetPlayerOperationRestriction => IClientSetPlayerOperationRestriction.Pack(builder, _o.AsIClientSetPlayerOperationRestriction()).Value, 
			IActionParams_Union_1.IClientEnableAllPlayerOperation => IClientEnableAllPlayerOperation.Pack(builder, _o.AsIClientEnableAllPlayerOperation()).Value, 
			IActionParams_Union_1.IClientDisableAllPlayerOperation => IClientDisableAllPlayerOperation.Pack(builder, _o.AsIClientDisableAllPlayerOperation()).Value, 
			IActionParams_Union_1.IClientDisableModulePlayerOperation => IClientDisableModulePlayerOperation.Pack(builder, _o.AsIClientDisableModulePlayerOperation()).Value, 
			IActionParams_Union_1.IEnableFunction => IEnableFunction.Pack(builder, _o.AsIEnableFunction()).Value, 
			IActionParams_Union_1.ITeleportDungeonFunction => ITeleportDungeonFunction.Pack(builder, _o.AsITeleportDungeonFunction()).Value, 
			IActionParams_Union_1.IMotorRadioUiFunction => IMotorRadioUiFunction.Pack(builder, _o.AsIMotorRadioUiFunction()).Value, 
			IActionParams_Union_1.IInteractiveItemsFunction => IInteractiveItemsFunction.Pack(builder, _o.AsIInteractiveItemsFunction()).Value, 
			IActionParams_Union_1.IEnableClientFunction => IEnableClientFunction.Pack(builder, _o.AsIEnableClientFunction()).Value, 
			IActionParams_Union_1.IHealthBarDisplayClientFunction => IHealthBarDisplayClientFunction.Pack(builder, _o.AsIHealthBarDisplayClientFunction()).Value, 
			IActionParams_Union_1.IChangeEntityPrefabPerformance => IChangeEntityPrefabPerformance.Pack(builder, _o.AsIChangeEntityPrefabPerformance()).Value, 
			IActionParams_Union_1.IChangeTargetEntityPrefabPerformance => IChangeTargetEntityPrefabPerformance.Pack(builder, _o.AsIChangeTargetEntityPrefabPerformance()).Value, 
			IActionParams_Union_1.IChangeSelfEntityPrefabPerformance => IChangeSelfEntityPrefabPerformance.Pack(builder, _o.AsIChangeSelfEntityPrefabPerformance()).Value, 
			IActionParams_Union_1.IModifySceneItemAttributeTag => IModifySceneItemAttributeTag.Pack(builder, _o.AsIModifySceneItemAttributeTag()).Value, 
			IActionParams_Union_1.IModifySelfSceneItemAttributeTag => IModifySelfSceneItemAttributeTag.Pack(builder, _o.AsIModifySelfSceneItemAttributeTag()).Value, 
			IActionParams_Union_1.IModifyTargetSceneItemAttributeTag => IModifyTargetSceneItemAttributeTag.Pack(builder, _o.AsIModifyTargetSceneItemAttributeTag()).Value, 
			IActionParams_Union_1.IClientModifyTargetTag => IClientModifyTargetTag.Pack(builder, _o.AsIClientModifyTargetTag()).Value, 
			IActionParams_Union_1.IToggleMapMarkState => IToggleMapMarkState.Pack(builder, _o.AsIToggleMapMarkState()).Value, 
			IActionParams_Union_1.IShowMapMark => IShowMapMark.Pack(builder, _o.AsIShowMapMark()).Value, 
			IActionParams_Union_1.IHideMapMark => IHideMapMark.Pack(builder, _o.AsIHideMapMark()).Value, 
			IActionParams_Union_1.IDisableMapMark => IDisableMapMark.Pack(builder, _o.AsIDisableMapMark()).Value, 
			IActionParams_Union_1.IFocusOnMapMarkAction => IFocusOnMapMarkAction.Pack(builder, _o.AsIFocusOnMapMarkAction()).Value, 
			IActionParams_Union_1.IEnableTemporaryTeleport => IEnableTemporaryTeleport.Pack(builder, _o.AsIEnableTemporaryTeleport()).Value, 
			IActionParams_Union_1.ISetRegionConfig => ISetRegionConfig.Pack(builder, _o.AsISetRegionConfig()).Value, 
			IActionParams_Union_1.ISetRegionMpc => ISetRegionMpc.Pack(builder, _o.AsISetRegionMpc()).Value, 
			IActionParams_Union_1.ISetJigsawItem => ISetJigsawItem.Pack(builder, _o.AsISetJigsawItem()).Value, 
			IActionParams_Union_1.ISetJigsawFoundation => ISetJigsawFoundation.Pack(builder, _o.AsISetJigsawFoundation()).Value, 
			IActionParams_Union_1.IToggleHighlightExploreUi => IToggleHighlightExploreUi.Pack(builder, _o.AsIToggleHighlightExploreUi()).Value, 
			IActionParams_Union_1.IShowHighlightExploreSkillIcon => IShowHighlightExploreSkillIcon.Pack(builder, _o.AsIShowHighlightExploreSkillIcon()).Value, 
			IActionParams_Union_1.IHideHighlightExploreSkillIcon => IHideHighlightExploreSkillIcon.Pack(builder, _o.AsIHideHighlightExploreSkillIcon()).Value, 
			IActionParams_Union_1.IToggleAndHighlightItem => IToggleAndHighlightItem.Pack(builder, _o.AsIToggleAndHighlightItem()).Value, 
			IActionParams_Union_1.IResetEntity => IResetEntity.Pack(builder, _o.AsIResetEntity()).Value, 
			IActionParams_Union_1.IResetLevelPlay => IResetLevelPlay.Pack(builder, _o.AsIResetLevelPlay()).Value, 
			IActionParams_Union_1.IPlayDynamicSettlement => IPlayDynamicSettlement.Pack(builder, _o.AsIPlayDynamicSettlement()).Value, 
			IActionParams_Union_1.ISetInteractionLockState => ISetInteractionLockState.Pack(builder, _o.AsISetInteractionLockState()).Value, 
			IActionParams_Union_1.ISetAudioState => ISetAudioState.Pack(builder, _o.AsISetAudioState()).Value, 
			IActionParams_Union_1.ISendBattleTag => ISendBattleTag.Pack(builder, _o.AsISendBattleTag()).Value, 
			IActionParams_Union_1.IPerformerAiSplineMove => IPerformerAiSplineMove.Pack(builder, _o.AsIPerformerAiSplineMove()).Value, 
			IActionParams_Union_1.IPerformerAiMoveTo => IPerformerAiMoveTo.Pack(builder, _o.AsIPerformerAiMoveTo()).Value, 
			IActionParams_Union_1.IAddTrialFollowShooter => IAddTrialFollowShooter.Pack(builder, _o.AsIAddTrialFollowShooter()).Value, 
			IActionParams_Union_1.IRemoveTrialFollowShooter => IRemoveTrialFollowShooter.Pack(builder, _o.AsIRemoveTrialFollowShooter()).Value, 
			IActionParams_Union_1.IEnableFollowShooterAbility => IEnableFollowShooterAbility.Pack(builder, _o.AsIEnableFollowShooterAbility()).Value, 
			IActionParams_Union_1.IFollowShooterLeisureInteract => IFollowShooterLeisureInteract.Pack(builder, _o.AsIFollowShooterLeisureInteract()).Value, 
			IActionParams_Union_1.IClientFollowShooterLeisureInteract => IClientFollowShooterLeisureInteract.Pack(builder, _o.AsIClientFollowShooterLeisureInteract()).Value, 
			IActionParams_Union_1.ICustomJson => ICustomJson.Pack(builder, _o.AsICustomJson()).Value, 
			IActionParams_Union_1.IExecResurrection => IExecResurrection.Pack(builder, _o.AsIExecResurrection()).Value, 
			IActionParams_Union_1.IOpenSystemBoardWithReturn => IOpenSystemBoardWithReturn.Pack(builder, _o.AsIOpenSystemBoardWithReturn()).Value, 
			IActionParams_Union_1.IResumeSystemRewardPopup => IResumeSystemRewardPopup.Pack(builder, _o.AsIResumeSystemRewardPopup()).Value, 
			IActionParams_Union_1.IExecRiskHarvestEffect => IExecRiskHarvestEffect.Pack(builder, _o.AsIExecRiskHarvestEffect()).Value, 
			IActionParams_Union_1.ISetTeleControl => ISetTeleControl.Pack(builder, _o.AsISetTeleControl()).Value, 
			IActionParams_Union_1.IMowingTowerGotoNextFloor => IMowingTowerGotoNextFloor.Pack(builder, _o.AsIMowingTowerGotoNextFloor()).Value, 
			IActionParams_Union_1.ISlashAndTowerGotoNextFloor => ISlashAndTowerGotoNextFloor.Pack(builder, _o.AsISlashAndTowerGotoNextFloor()).Value, 
			IActionParams_Union_1.IRoleTowerGotoNextFloor => IRoleTowerGotoNextFloor.Pack(builder, _o.AsIRoleTowerGotoNextFloor()).Value, 
			IActionParams_Union_1.IVehicleEnter => IVehicleEnter.Pack(builder, _o.AsIVehicleEnter()).Value, 
			IActionParams_Union_1.IEnterNpcVehicle => IEnterNpcVehicle.Pack(builder, _o.AsIEnterNpcVehicle()).Value, 
			IActionParams_Union_1.IVehicleExitPlayer => IVehicleExitPlayer.Pack(builder, _o.AsIVehicleExitPlayer()).Value, 
			IActionParams_Union_1.IVehicleExitNpc => IVehicleExitNpc.Pack(builder, _o.AsIVehicleExitNpc()).Value, 
			IActionParams_Union_1.ITeleportVehicle => ITeleportVehicle.Pack(builder, _o.AsITeleportVehicle()).Value, 
			IActionParams_Union_1.IClientTeleportVehicle => IClientTeleportVehicle.Pack(builder, _o.AsIClientTeleportVehicle()).Value, 
			IActionParams_Union_1.IVehiclePlayPassengerVoice => IVehiclePlayPassengerVoice.Pack(builder, _o.AsIVehiclePlayPassengerVoice()).Value, 
			IActionParams_Union_1.IVehicleWaterfallClimbing => IVehicleWaterfallClimbing.Pack(builder, _o.AsIVehicleWaterfallClimbing()).Value, 
			IActionParams_Union_1.ITeleportToAndEnterVehicle => ITeleportToAndEnterVehicle.Pack(builder, _o.AsITeleportToAndEnterVehicle()).Value, 
			IActionParams_Union_1.IVehicleMoveWithPathLine => IVehicleMoveWithPathLine.Pack(builder, _o.AsIVehicleMoveWithPathLine()).Value, 
			IActionParams_Union_1.IVehicleSprint => IVehicleSprint.Pack(builder, _o.AsIVehicleSprint()).Value, 
			IActionParams_Union_1.IOpenQteAction => IOpenQteAction.Pack(builder, _o.AsIOpenQteAction()).Value, 
			IActionParams_Union_1.IPlayerInput => IPlayerInput.Pack(builder, _o.AsIPlayerInput()).Value, 
			IActionParams_Union_1.IPreloadAction => IPreloadAction.Pack(builder, _o.AsIPreloadAction()).Value, 
			IActionParams_Union_1.IRemovePreloadResourceAction => IRemovePreloadResourceAction.Pack(builder, _o.AsIRemovePreloadResourceAction()).Value, 
			IActionParams_Union_1.IExecAlertSystemAction => IExecAlertSystemAction.Pack(builder, _o.AsIExecAlertSystemAction()).Value, 
			IActionParams_Union_1.ISetSpineAnimation => ISetSpineAnimation.Pack(builder, _o.AsISetSpineAnimation()).Value, 
			IActionParams_Union_1.IChangeEntityCamp => IChangeEntityCamp.Pack(builder, _o.AsIChangeEntityCamp()).Value, 
			IActionParams_Union_1.IRecordDungeonEvent => IRecordDungeonEvent.Pack(builder, _o.AsIRecordDungeonEvent()).Value, 
			IActionParams_Union_1.IDangoAbyssGotoNextFloor => IDangoAbyssGotoNextFloor.Pack(builder, _o.AsIDangoAbyssGotoNextFloor()).Value, 
			IActionParams_Union_1.IDangoAbyssCreateRewardTreasureBox => IDangoAbyssCreateRewardTreasureBox.Pack(builder, _o.AsIDangoAbyssCreateRewardTreasureBox()).Value, 
			IActionParams_Union_1.IDangoAbyssActivatePortal => IDangoAbyssActivatePortal.Pack(builder, _o.AsIDangoAbyssActivatePortal()).Value, 
			IActionParams_Union_1.IDangoAbyssReceiveReward => IDangoAbyssReceiveReward.Pack(builder, _o.AsIDangoAbyssReceiveReward()).Value, 
			IActionParams_Union_1.IRoverRogueActivate => IRoverRogueActivate.Pack(builder, _o.AsIRoverRogueActivate()).Value, 
			IActionParams_Union_1.IRoverRogueRoomFinish => IRoverRogueRoomFinish.Pack(builder, _o.AsIRoverRogueRoomFinish()).Value, 
			IActionParams_Union_1.IRoverRogueCreateRoomReward => IRoverRogueCreateRoomReward.Pack(builder, _o.AsIRoverRogueCreateRoomReward()).Value, 
			IActionParams_Union_1.IGuestOperateUiAnimation => IGuestOperateUiAnimation.Pack(builder, _o.AsIGuestOperateUiAnimation()).Value, 
			IActionParams_Union_1.ISlideRailStart => ISlideRailStart.Pack(builder, _o.AsISlideRailStart()).Value, 
			IActionParams_Union_1.ISlideRailEnd => ISlideRailEnd.Pack(builder, _o.AsISlideRailEnd()).Value, 
			IActionParams_Union_1.ISlidePerformStart => ISlidePerformStart.Pack(builder, _o.AsISlidePerformStart()).Value, 
			IActionParams_Union_1.IBvbSendSystemEvent => IBvbSendSystemEvent.Pack(builder, _o.AsIBvbSendSystemEvent()).Value, 
			IActionParams_Union_1.IBvbSendAiEvent => IBvbSendAiEvent.Pack(builder, _o.AsIBvbSendAiEvent()).Value, 
			IActionParams_Union_1.IBvbPlayDialog => IBvbPlayDialog.Pack(builder, _o.AsIBvbPlayDialog()).Value, 
			IActionParams_Union_1.IBvbPlayerOperationConstraint => IBvbPlayerOperationConstraint.Pack(builder, _o.AsIBvbPlayerOperationConstraint()).Value, 
			IActionParams_Union_1.IBvbSkipChallenge => IBvbSkipChallenge.Pack(builder, _o.AsIBvbSkipChallenge()).Value, 
			IActionParams_Union_1.IActiveAntiGravitySafePoint => IActiveAntiGravitySafePoint.Pack(builder, _o.AsIActiveAntiGravitySafePoint()).Value, 
			IActionParams_Union_1.ISummonEntity => ISummonEntity.Pack(builder, _o.AsISummonEntity()).Value, 
			IActionParams_Union_1.IDestroySummonedEntities => IDestroySummonedEntities.Pack(builder, _o.AsIDestroySummonedEntities()).Value, 
			IActionParams_Union_1.ISetupMoraleSystem => ISetupMoraleSystem.Pack(builder, _o.AsISetupMoraleSystem()).Value, 
			IActionParams_Union_1.IGiantToggleModel => IGiantToggleModel.Pack(builder, _o.AsIGiantToggleModel()).Value, 
			IActionParams_Union_1.IGiantTriggerResponse => IGiantTriggerResponse.Pack(builder, _o.AsIGiantTriggerResponse()).Value, 
			IActionParams_Union_1.IActivateGiantTotalProgressNode => IActivateGiantTotalProgressNode.Pack(builder, _o.AsIActivateGiantTotalProgressNode()).Value, 
			IActionParams_Union_1.IRunActorCustomEvent => IRunActorCustomEvent.Pack(builder, _o.AsIRunActorCustomEvent()).Value, 
			IActionParams_Union_1.ITriggerSpecificScanEffect => ITriggerSpecificScanEffect.Pack(builder, _o.AsITriggerSpecificScanEffect()).Value, 
			IActionParams_Union_1.ISendClientEvent => ISendClientEvent.Pack(builder, _o.AsISendClientEvent()).Value, 
			IActionParams_Union_1.IScanEnrichmentArea => IScanEnrichmentArea.Pack(builder, _o.AsIScanEnrichmentArea()).Value, 
			IActionParams_Union_1.IRequestSystemFunction => IRequestSystemFunction.Pack(builder, _o.AsIRequestSystemFunction()).Value, 
			IActionParams_Union_1.IReignsSetPropertyVisible => IReignsSetPropertyVisible.Pack(builder, _o.AsIReignsSetPropertyVisible()).Value, 
			IActionParams_Union_1.IReignsChangeBackground => IReignsChangeBackground.Pack(builder, _o.AsIReignsChangeBackground()).Value, 
			IActionParams_Union_1.IReignsSetUiEffect => IReignsSetUiEffect.Pack(builder, _o.AsIReignsSetUiEffect()).Value, 
			IActionParams_Union_1.IReignsChangePlayerName => IReignsChangePlayerName.Pack(builder, _o.AsIReignsChangePlayerName()).Value, 
			IActionParams_Union_1.IReignsCallCard => IReignsCallCard.Pack(builder, _o.AsIReignsCallCard()).Value, 
			IActionParams_Union_1.IReignsTriggerGuide => IReignsTriggerGuide.Pack(builder, _o.AsIReignsTriggerGuide()).Value, 
			IActionParams_Union_1.IReignsAddBuff => IReignsAddBuff.Pack(builder, _o.AsIReignsAddBuff()).Value, 
			IActionParams_Union_1.IReignsCheckSettle => IReignsCheckSettle.Pack(builder, _o.AsIReignsCheckSettle()).Value, 
			IActionParams_Union_1.ISetNpcGroupPerform => ISetNpcGroupPerform.Pack(builder, _o.AsISetNpcGroupPerform()).Value, 
			IActionParams_Union_1.IRemoveNpcGroupPerform => IRemoveNpcGroupPerform.Pack(builder, _o.AsIRemoveNpcGroupPerform()).Value, 
			IActionParams_Union_1.IEnableEntityLookAt => IEnableEntityLookAt.Pack(builder, _o.AsIEnableEntityLookAt()).Value, 
			IActionParams_Union_1.IDisableEntityLookAt => IDisableEntityLookAt.Pack(builder, _o.AsIDisableEntityLookAt()).Value, 
			IActionParams_Union_1.IOverrideAiBehaviorTree => IOverrideAiBehaviorTree.Pack(builder, _o.AsIOverrideAiBehaviorTree()).Value, 
			IActionParams_Union_1.IRestoreAiBehaviorTree => IRestoreAiBehaviorTree.Pack(builder, _o.AsIRestoreAiBehaviorTree()).Value, 
			IActionParams_Union_1.IFlowDefineNpcGroupPerform => IFlowDefineNpcGroupPerform.Pack(builder, _o.AsIFlowDefineNpcGroupPerform()).Value, 
			IActionParams_Union_1.ISeqEventAddTagToSelf => ISeqEventAddTagToSelf.Pack(builder, _o.AsISeqEventAddTagToSelf()).Value, 
			IActionParams_Union_1.ISeqEventFireBullet => ISeqEventFireBullet.Pack(builder, _o.AsISeqEventFireBullet()).Value, 
			IActionParams_Union_1.ITrapDefenseChangeMiniMap => ITrapDefenseChangeMiniMap.Pack(builder, _o.AsITrapDefenseChangeMiniMap()).Value, 
			IActionParams_Union_1.ITrapDefensePlayerOperationConstraint => ITrapDefensePlayerOperationConstraint.Pack(builder, _o.AsITrapDefensePlayerOperationConstraint()).Value, 
			IActionParams_Union_1.IHonamiStoryInteractPickUp => IHonamiStoryInteractPickUp.Pack(builder, _o.AsIHonamiStoryInteractPickUp()).Value, 
			IActionParams_Union_1.IHonamiStoryReceiveCorruptedChestReward => IHonamiStoryReceiveCorruptedChestReward.Pack(builder, _o.AsIHonamiStoryReceiveCorruptedChestReward()).Value, 
			IActionParams_Union_1.IHonamiStoryActivateSafeEvacuation => IHonamiStoryActivateSafeEvacuation.Pack(builder, _o.AsIHonamiStoryActivateSafeEvacuation()).Value, 
			IActionParams_Union_1.IHonamiStorySetFormation => IHonamiStorySetFormation.Pack(builder, _o.AsIHonamiStorySetFormation()).Value, 
			IActionParams_Union_1.IHonamiStoryGetItem => IHonamiStoryGetItem.Pack(builder, _o.AsIHonamiStoryGetItem()).Value, 
			IActionParams_Union_1.IInfrActivityUpgradeInfrastructure => IInfrActivityUpgradeInfrastructure.Pack(builder, _o.AsIInfrActivityUpgradeInfrastructure()).Value, 
			IActionParams_Union_1.IPlayWalkingOverlayMontage => IPlayWalkingOverlayMontage.Pack(builder, _o.AsIPlayWalkingOverlayMontage()).Value, 
			IActionParams_Union_1.IEnableKey4Func => IEnableKey4Func.Pack(builder, _o.AsIEnableKey4Func()).Value, 
			IActionParams_Union_1.IChangeNpcAbpState => IChangeNpcAbpState.Pack(builder, _o.AsIChangeNpcAbpState()).Value, 
			IActionParams_Union_1.IOverrideAbpAnimScheme => IOverrideAbpAnimScheme.Pack(builder, _o.AsIOverrideAbpAnimScheme()).Value, 
			IActionParams_Union_1.ICloseWalkingOverlayMontage => ICloseWalkingOverlayMontage.Pack(builder, _o.AsICloseWalkingOverlayMontage()).Value, 
			IActionParams_Union_1.ISetMotorSpeed => ISetMotorSpeed.Pack(builder, _o.AsISetMotorSpeed()).Value, 
			IActionParams_Union_1.IVehicleSetSpeedImmediately => IVehicleSetSpeedImmediately.Pack(builder, _o.AsIVehicleSetSpeedImmediately()).Value, 
			IActionParams_Union_1.IStartMotorCruise => IStartMotorCruise.Pack(builder, _o.AsIStartMotorCruise()).Value, 
			IActionParams_Union_1.IStopMotorCruise => IStopMotorCruise.Pack(builder, _o.AsIStopMotorCruise()).Value, 
			IActionParams_Union_1.IDriveMotorInSpecConfig => IDriveMotorInSpecConfig.Pack(builder, _o.AsIDriveMotorInSpecConfig()).Value, 
			IActionParams_Union_1.IMotorSoarInWindField => IMotorSoarInWindField.Pack(builder, _o.AsIMotorSoarInWindField()).Value, 
			IActionParams_Union_1.ISetSkillBtnEffect => ISetSkillBtnEffect.Pack(builder, _o.AsISetSkillBtnEffect()).Value, 
			IActionParams_Union_1.ICollectSunSpirit => ICollectSunSpirit.Pack(builder, _o.AsICollectSunSpirit()).Value, 
			IActionParams_Union_1.IPerformSunSpiritGearRoundTrip => IPerformSunSpiritGearRoundTrip.Pack(builder, _o.AsIPerformSunSpiritGearRoundTrip()).Value, 
			IActionParams_Union_1.ITriggerDeadeyeMode => ITriggerDeadeyeMode.Pack(builder, _o.AsITriggerDeadeyeMode()).Value, 
			IActionParams_Union_1.ITriggerSystemRandomPlot => ITriggerSystemRandomPlot.Pack(builder, _o.AsITriggerSystemRandomPlot()).Value, 
			IActionParams_Union_1.ISetAudioEnable => ISetAudioEnable.Pack(builder, _o.AsISetAudioEnable()).Value, 
			IActionParams_Union_1.IPhoneSystemInteract => IPhoneSystemInteract.Pack(builder, _o.AsIPhoneSystemInteract()).Value, 
			IActionParams_Union_1.IRollBlockGetReward => IRollBlockGetReward.Pack(builder, _o.AsIRollBlockGetReward()).Value, 
			IActionParams_Union_1.IEnterMovieMode => IEnterMovieMode.Pack(builder, _o.AsIEnterMovieMode()).Value, 
			IActionParams_Union_1.IExitMovieMode => IExitMovieMode.Pack(builder, _o.AsIExitMovieMode()).Value, 
			IActionParams_Union_1.IStartRoadNetworkNavigation => IStartRoadNetworkNavigation.Pack(builder, _o.AsIStartRoadNetworkNavigation()).Value, 
			IActionParams_Union_1.ISetWayOccupancyState => ISetWayOccupancyState.Pack(builder, _o.AsISetWayOccupancyState()).Value, 
			IActionParams_Union_1.IEnterPatrolState => IEnterPatrolState.Pack(builder, _o.AsIEnterPatrolState()).Value, 
			IActionParams_Union_1.IPerformAiHideSelf => IPerformAiHideSelf.Pack(builder, _o.AsIPerformAiHideSelf()).Value, 
			IActionParams_Union_1.ISendSceneActorEvent => ISendSceneActorEvent.Pack(builder, _o.AsISendSceneActorEvent()).Value, 
			IActionParams_Union_1.IExecBpActorFunc => IExecBpActorFunc.Pack(builder, _o.AsIExecBpActorFunc()).Value, 
			IActionParams_Union_1.IResetPlayerPosWithPresentation => IResetPlayerPosWithPresentation.Pack(builder, _o.AsIResetPlayerPosWithPresentation()).Value, 
			IActionParams_Union_1.IDrinksRollRoleRequirement => IDrinksRollRoleRequirement.Pack(builder, _o.AsIDrinksRollRoleRequirement()).Value, 
			IActionParams_Union_1.ISetBlendAnim => ISetBlendAnim.Pack(builder, _o.AsISetBlendAnim()).Value, 
			IActionParams_Union_1.IReportTrackingEvent => IReportTrackingEvent.Pack(builder, _o.AsIReportTrackingEvent()).Value, 
			IActionParams_Union_1.ITetrisThrowBlock => ITetrisThrowBlock.Pack(builder, _o.AsITetrisThrowBlock()).Value, 
			IActionParams_Union_1.ITetrisGameComplete => ITetrisGameComplete.Pack(builder, _o.AsITetrisGameComplete()).Value, 
			IActionParams_Union_1.ITetrisTriggerDelayFall => ITetrisTriggerDelayFall.Pack(builder, _o.AsITetrisTriggerDelayFall()).Value, 
			IActionParams_Union_1.IBossPilingRandomBuff => IBossPilingRandomBuff.Pack(builder, _o.AsIBossPilingRandomBuff()).Value, 
			IActionParams_Union_1.IBossPilingEnterNextInst => IBossPilingEnterNextInst.Pack(builder, _o.AsIBossPilingEnterNextInst()).Value, 
			IActionParams_Union_1.IOpenQuickHackSystem => IOpenQuickHackSystem.Pack(builder, _o.AsIOpenQuickHackSystem()).Value, 
			IActionParams_Union_1.IDollGrabItemDelivery => IDollGrabItemDelivery.Pack(builder, _o.AsIDollGrabItemDelivery()).Value, 
			IActionParams_Union_1.ISheriffUnlockClue => ISheriffUnlockClue.Pack(builder, _o.AsISheriffUnlockClue()).Value, 
			IActionParams_Union_1.ISheriffUnlockProgress => ISheriffUnlockProgress.Pack(builder, _o.AsISheriffUnlockProgress()).Value, 
			IActionParams_Union_1.ISheriffChangeCriminalState => ISheriffChangeCriminalState.Pack(builder, _o.AsISheriffChangeCriminalState()).Value, 
			IActionParams_Union_1.ISheriffChangeCriminalIdentity => ISheriffChangeCriminalIdentity.Pack(builder, _o.AsISheriffChangeCriminalIdentity()).Value, 
			IActionParams_Union_1.ISheriffUnlockEnding => ISheriffUnlockEnding.Pack(builder, _o.AsISheriffUnlockEnding()).Value, 
			IActionParams_Union_1.ISetTargetElementalAbility => ISetTargetElementalAbility.Pack(builder, _o.AsISetTargetElementalAbility()).Value, 
			IActionParams_Union_1.IToggleEntityElementalAbility => IToggleEntityElementalAbility.Pack(builder, _o.AsIToggleEntityElementalAbility()).Value, 
			IActionParams_Union_1.ICaptureElementalBox => ICaptureElementalBox.Pack(builder, _o.AsICaptureElementalBox()).Value, 
			IActionParams_Union_1.IChangeElementalBoxState => IChangeElementalBoxState.Pack(builder, _o.AsIChangeElementalBoxState()).Value, 
			IActionParams_Union_1.ISetElementalBoxToTarget => ISetElementalBoxToTarget.Pack(builder, _o.AsISetElementalBoxToTarget()).Value, 
			IActionParams_Union_1.ISeasonWeatherSetRotationLock => ISeasonWeatherSetRotationLock.Pack(builder, _o.AsISeasonWeatherSetRotationLock()).Value, 
			IActionParams_Union_1.ISeasonWeatherChangeTo => ISeasonWeatherChangeTo.Pack(builder, _o.AsISeasonWeatherChangeTo()).Value, 
			IActionParams_Union_1.ISeasonWeatherUnlockSpecial => ISeasonWeatherUnlockSpecial.Pack(builder, _o.AsISeasonWeatherUnlockSpecial()).Value, 
			IActionParams_Union_1.IHandBookModifySystemProgress => IHandBookModifySystemProgress.Pack(builder, _o.AsIHandBookModifySystemProgress()).Value, 
			IActionParams_Union_1.IClientExecEntityPrefabAction => IClientExecEntityPrefabAction.Pack(builder, _o.AsIClientExecEntityPrefabAction()).Value, 
			IActionParams_Union_1.ILiveSetUi => ILiveSetUi.Pack(builder, _o.AsILiveSetUi()).Value, 
			IActionParams_Union_1.ILiveSetDanmaku => ILiveSetDanmaku.Pack(builder, _o.AsILiveSetDanmaku()).Value, 
			IActionParams_Union_1.ILiveSetParam => ILiveSetParam.Pack(builder, _o.AsILiveSetParam()).Value, 
			IActionParams_Union_1.ILiveSetSc => ILiveSetSc.Pack(builder, _o.AsILiveSetSc()).Value, 
			_ => 0, 
		};
	}
}
