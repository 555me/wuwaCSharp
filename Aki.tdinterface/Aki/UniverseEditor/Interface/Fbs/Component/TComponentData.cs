using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct TComponentData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Key
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IComponentBase_Union ValueType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return IComponentBase_Union.NONE;
			}
			return (IComponentBase_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static TComponentData GetRootAsTComponentData(ByteBuffer _bb)
	{
		return GetRootAsTComponentData(_bb, default);
	}

	public static TComponentData GetRootAsTComponentData(ByteBuffer _bb, TComponentData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TComponentData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Value<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IComponentBase ValueAsIComponentBase()
	{
		return this.Value<IComponentBase>().Value;
	}

	public IUnUseComponent ValueAsIUnUseComponent()
	{
		return this.Value<IUnUseComponent>().Value;
	}

	public IInteractiveComponent ValueAsIInteractiveComponent()
	{
		return this.Value<IInteractiveComponent>().Value;
	}

	public ISwitcherComponent ValueAsISwitcherComponent()
	{
		return this.Value<ISwitcherComponent>().Value;
	}

	public IRotatorComponent ValueAsIRotatorComponent()
	{
		return this.Value<IRotatorComponent>().Value;
	}

	public IBehaviorFlowComponent ValueAsIBehaviorFlowComponent()
	{
		return this.Value<IBehaviorFlowComponent>().Value;
	}

	public IFlowComponent ValueAsIFlowComponent()
	{
		return this.Value<IFlowComponent>().Value;
	}

	public ITriggerUe5Component ValueAsITriggerUe5Component()
	{
		return this.Value<ITriggerUe5Component>().Value;
	}

	public IMoveComponent ValueAsIMoveComponent()
	{
		return this.Value<IMoveComponent>().Value;
	}

	public IActorStateComponent ValueAsIActorStateComponent()
	{
		return this.Value<IActorStateComponent>().Value;
	}

	public ICalculateComponent ValueAsICalculateComponent()
	{
		return this.Value<ICalculateComponent>().Value;
	}

	public IRefreshGroup ValueAsIRefreshGroup()
	{
		return this.Value<IRefreshGroup>().Value;
	}

	public IRefreshSingleComponent ValueAsIRefreshSingleComponent()
	{
		return this.Value<IRefreshSingleComponent>().Value;
	}

	public IRotatorComponent2 ValueAsIRotatorComponent2()
	{
		return this.Value<IRotatorComponent2>().Value;
	}

	public ISphereFactoryComponent ValueAsISphereFactoryComponent()
	{
		return this.Value<ISphereFactoryComponent>().Value;
	}

	public ISpringComponent ValueAsISpringComponent()
	{
		return this.Value<ISpringComponent>().Value;
	}

	public ITrampleUe5Component ValueAsITrampleUe5Component()
	{
		return this.Value<ITrampleUe5Component>().Value;
	}

	public IUndergroundComponent ValueAsIUndergroundComponent()
	{
		return this.Value<IUndergroundComponent>().Value;
	}

	public IGrabComponent ValueAsIGrabComponent()
	{
		return this.Value<IGrabComponent>().Value;
	}

	public IInteractComponent ValueAsIInteractComponent()
	{
		return this.Value<IInteractComponent>().Value;
	}

	public IVarComponent ValueAsIVarComponent()
	{
		return this.Value<IVarComponent>().Value;
	}

	public IPatrol ValueAsIPatrol()
	{
		return this.Value<IPatrol>().Value;
	}

	public IAiComponent ValueAsIAiComponent()
	{
		return this.Value<IAiComponent>().Value;
	}

	public IAttributeComponent ValueAsIAttributeComponent()
	{
		return this.Value<IAttributeComponent>().Value;
	}

	public IEditCustomAoiComponent ValueAsIEditCustomAoiComponent()
	{
		return this.Value<IEditCustomAoiComponent>().Value;
	}

	public IBaseInfoComponent ValueAsIBaseInfoComponent()
	{
		return this.Value<IBaseInfoComponent>().Value;
	}

	public IRewardComponent ValueAsIRewardComponent()
	{
		return this.Value<IRewardComponent>().Value;
	}

	public IDynamicEntityRewardComponent ValueAsIDynamicEntityRewardComponent()
	{
		return this.Value<IDynamicEntityRewardComponent>().Value;
	}

	public IIndependentSystemRewardComponent ValueAsIIndependentSystemRewardComponent()
	{
		return this.Value<IIndependentSystemRewardComponent>().Value;
	}

	public IRefreshComponent ValueAsIRefreshComponent()
	{
		return this.Value<IRefreshComponent>().Value;
	}

	public IRefreshGroupComponent ValueAsIRefreshGroupComponent()
	{
		return this.Value<IRefreshGroupComponent>().Value;
	}

	public IEntityBatchRefreshComponent ValueAsIEntityBatchRefreshComponent()
	{
		return this.Value<IEntityBatchRefreshComponent>().Value;
	}

	public ITreasureBoxComponent ValueAsITreasureBoxComponent()
	{
		return this.Value<ITreasureBoxComponent>().Value;
	}

	public ITriggerComponent ValueAsITriggerComponent()
	{
		return this.Value<ITriggerComponent>().Value;
	}

	public IEntityStateComponent ValueAsIEntityStateComponent()
	{
		return this.Value<IEntityStateComponent>().Value;
	}

	public ISceneItemAttributeComponent ValueAsISceneItemAttributeComponent()
	{
		return this.Value<ISceneItemAttributeComponent>().Value;
	}

	public IEntityAudioComponent ValueAsIEntityAudioComponent()
	{
		return this.Value<IEntityAudioComponent>().Value;
	}

	public IEntityStateAudioComponent ValueAsIEntityStateAudioComponent()
	{
		return this.Value<IEntityStateAudioComponent>().Value;
	}

	public IEntityCustomAudioComponent ValueAsIEntityCustomAudioComponent()
	{
		return this.Value<IEntityCustomAudioComponent>().Value;
	}

	public ITrampleComponent ValueAsITrampleComponent()
	{
		return this.Value<ITrampleComponent>().Value;
	}

	public IEntityGroupComponent ValueAsIEntityGroupComponent()
	{
		return this.Value<IEntityGroupComponent>().Value;
	}

	public IHookLockPoint ValueAsIHookLockPoint()
	{
		return this.Value<IHookLockPoint>().Value;
	}

	public IRoleMotionInteractComponent ValueAsIRoleMotionInteractComponent()
	{
		return this.Value<IRoleMotionInteractComponent>().Value;
	}

	public IHookFetchComponent ValueAsIHookFetchComponent()
	{
		return this.Value<IHookFetchComponent>().Value;
	}

	public IItemFoundation ValueAsIItemFoundation()
	{
		return this.Value<IItemFoundation>().Value;
	}

	public IResetEntitiesPosComponent ValueAsIResetEntitiesPosComponent()
	{
		return this.Value<IResetEntitiesPosComponent>().Value;
	}

	public IResetSelfPosComponent ValueAsIResetSelfPosComponent()
	{
		return this.Value<IResetSelfPosComponent>().Value;
	}

	public ICollectComponent ValueAsICollectComponent()
	{
		return this.Value<ICollectComponent>().Value;
	}

	public ITeleControl2 ValueAsITeleControl2()
	{
		return this.Value<ITeleControl2>().Value;
	}

	public IItemFoundation2 ValueAsIItemFoundation2()
	{
		return this.Value<IItemFoundation2>().Value;
	}

	public IPullingFoundation ValueAsIPullingFoundation()
	{
		return this.Value<IPullingFoundation>().Value;
	}

	public ILevelPlayComponent ValueAsILevelPlayComponent()
	{
		return this.Value<ILevelPlayComponent>().Value;
	}

	public IVisionComponent ValueAsIVisionComponent()
	{
		return this.Value<IVisionComponent>().Value;
	}

	public IVisionCaptureComponent ValueAsIVisionCaptureComponent()
	{
		return this.Value<IVisionCaptureComponent>().Value;
	}

	public IAdsorbComponent ValueAsIAdsorbComponent()
	{
		return this.Value<IAdsorbComponent>().Value;
	}

	public ITeleportComponent ValueAsITeleportComponent()
	{
		return this.Value<ITeleportComponent>().Value;
	}

	public ISpawnMonsterComponent ValueAsISpawnMonsterComponent()
	{
		return this.Value<ISpawnMonsterComponent>().Value;
	}

	public IHitComponentBase ValueAsIHitComponentBase()
	{
		return this.Value<IHitComponentBase>().Value;
	}

	public IDestructibleItem ValueAsIDestructibleItem()
	{
		return this.Value<IDestructibleItem>().Value;
	}

	public ITargetGearComponent ValueAsITargetGearComponent()
	{
		return this.Value<ITargetGearComponent>().Value;
	}

	public IProgressBarControlComponent ValueAsIProgressBarControlComponent()
	{
		return this.Value<IProgressBarControlComponent>().Value;
	}

	public IHitComponent ValueAsIHitComponent()
	{
		return this.Value<IHitComponent>().Value;
	}

	public ITargetGearGroupComponent ValueAsITargetGearGroupComponent()
	{
		return this.Value<ITargetGearGroupComponent>().Value;
	}

	public INpcPerformComponent ValueAsINpcPerformComponent()
	{
		return this.Value<INpcPerformComponent>().Value;
	}

	public IInteractGearComponent ValueAsIInteractGearComponent()
	{
		return this.Value<IInteractGearComponent>().Value;
	}

	public ILiftComponent ValueAsILiftComponent()
	{
		return this.Value<ILiftComponent>().Value;
	}

	public IConveyorBeltComponent ValueAsIConveyorBeltComponent()
	{
		return this.Value<IConveyorBeltComponent>().Value;
	}

	public IFollowTrackComponent ValueAsIFollowTrackComponent()
	{
		return this.Value<IFollowTrackComponent>().Value;
	}

	public ISceneItemLifeCycleComponent ValueAsISceneItemLifeCycleComponent()
	{
		return this.Value<ISceneItemLifeCycleComponent>().Value;
	}

	public IFightInteractComponent ValueAsIFightInteractComponent()
	{
		return this.Value<IFightInteractComponent>().Value;
	}

	public IBubbleComponent ValueAsIBubbleComponent()
	{
		return this.Value<IBubbleComponent>().Value;
	}

	public INearbyTrackingComponent ValueAsINearbyTrackingComponent()
	{
		return this.Value<INearbyTrackingComponent>().Value;
	}

	public IEntityPackageComponent ValueAsIEntityPackageComponent()
	{
		return this.Value<IEntityPackageComponent>().Value;
	}

	public ISkyboxComponent ValueAsISkyboxComponent()
	{
		return this.Value<ISkyboxComponent>().Value;
	}

	public IStateHintComponent ValueAsIStateHintComponent()
	{
		return this.Value<IStateHintComponent>().Value;
	}

	public IEntityVisibleComponent ValueAsIEntityVisibleComponent()
	{
		return this.Value<IEntityVisibleComponent>().Value;
	}

	public ICombinedVisibleGroupComponent ValueAsICombinedVisibleGroupComponent()
	{
		return this.Value<ICombinedVisibleGroupComponent>().Value;
	}

	public IWeaponComponent ValueAsIWeaponComponent()
	{
		return this.Value<IWeaponComponent>().Value;
	}

	public IDungeonEntryComponent ValueAsIDungeonEntryComponent()
	{
		return this.Value<IDungeonEntryComponent>().Value;
	}

	public IResurrectionComponent ValueAsIResurrectionComponent()
	{
		return this.Value<IResurrectionComponent>().Value;
	}

	public IBuffProducerComponent ValueAsIBuffProducerComponent()
	{
		return this.Value<IBuffProducerComponent>().Value;
	}

	public IBuffConsumerComponent ValueAsIBuffConsumerComponent()
	{
		return this.Value<IBuffConsumerComponent>().Value;
	}

	public IGuideLineCreatorComponent ValueAsIGuideLineCreatorComponent()
	{
		return this.Value<IGuideLineCreatorComponent>().Value;
	}

	public IInteractAudioComponent ValueAsIInteractAudioComponent()
	{
		return this.Value<IInteractAudioComponent>().Value;
	}

	public IDropComponent ValueAsIDropComponent()
	{
		return this.Value<IDropComponent>().Value;
	}

	public IVisionItemComponent ValueAsIVisionItemComponent()
	{
		return this.Value<IVisionItemComponent>().Value;
	}

	public IAdviseItemComponent ValueAsIAdviseItemComponent()
	{
		return this.Value<IAdviseItemComponent>().Value;
	}

	public IMonsterComponent ValueAsIMonsterComponent()
	{
		return this.Value<IMonsterComponent>().Value;
	}

	public ICombatComponent ValueAsICombatComponent()
	{
		return this.Value<ICombatComponent>().Value;
	}

	public IEntityListComponent ValueAsIEntityListComponent()
	{
		return this.Value<IEntityListComponent>().Value;
	}

	public IAnimalComponent ValueAsIAnimalComponent()
	{
		return this.Value<IAnimalComponent>().Value;
	}

	public ISceneItemMovementComponent ValueAsISceneItemMovementComponent()
	{
		return this.Value<ISceneItemMovementComponent>().Value;
	}

	public IRangeComponent ValueAsIRangeComponent()
	{
		return this.Value<IRangeComponent>().Value;
	}

	public IExtraRangeComponent ValueAsIExtraRangeComponent()
	{
		return this.Value<IExtraRangeComponent>().Value;
	}

	public ITimelineTrackControlComponent ValueAsITimelineTrackControlComponent()
	{
		return this.Value<ITimelineTrackControlComponent>().Value;
	}

	public ISplineComponent ValueAsISplineComponent()
	{
		return this.Value<ISplineComponent>().Value;
	}

	public IAirWallSpawnerComponent ValueAsIAirWallSpawnerComponent()
	{
		return this.Value<IAirWallSpawnerComponent>().Value;
	}

	public ISceneActorRefComponent ValueAsISceneActorRefComponent()
	{
		return this.Value<ISceneActorRefComponent>().Value;
	}

	public ISceneBulletComponent ValueAsISceneBulletComponent()
	{
		return this.Value<ISceneBulletComponent>().Value;
	}

	public ITurntableControlComponent ValueAsITurntableControlComponent()
	{
		return this.Value<ITurntableControlComponent>().Value;
	}

	public IConditionListenerComponent ValueAsIConditionListenerComponent()
	{
		return this.Value<IConditionListenerComponent>().Value;
	}

	public IAttachTargetComponent ValueAsIAttachTargetComponent()
	{
		return this.Value<IAttachTargetComponent>().Value;
	}

	public IReboundComponent ValueAsIReboundComponent()
	{
		return this.Value<IReboundComponent>().Value;
	}

	public IJigsawItem ValueAsIJigsawItem()
	{
		return this.Value<IJigsawItem>().Value;
	}

	public IJigsawFoundation ValueAsIJigsawFoundation()
	{
		return this.Value<IJigsawFoundation>().Value;
	}

	public ILevelAIComponent ValueAsILevelAIComponent()
	{
		return this.Value<ILevelAIComponent>().Value;
	}

	public ILevitateMagnetComponent ValueAsILevitateMagnetComponent()
	{
		return this.Value<ILevitateMagnetComponent>().Value;
	}

	public IPhotoTargetComponent ValueAsIPhotoTargetComponent()
	{
		return this.Value<IPhotoTargetComponent>().Value;
	}

	public IAiAlertNotifyComponent ValueAsIAiAlertNotifyComponent()
	{
		return this.Value<IAiAlertNotifyComponent>().Value;
	}

	public IMonsterGachaItemComponent ValueAsIMonsterGachaItemComponent()
	{
		return this.Value<IMonsterGachaItemComponent>().Value;
	}

	public IMonsterGachaBaseComponent ValueAsIMonsterGachaBaseComponent()
	{
		return this.Value<IMonsterGachaBaseComponent>().Value;
	}

	public IDynamicTeleportComponent ValueAsIDynamicTeleportComponent()
	{
		return this.Value<IDynamicTeleportComponent>().Value;
	}

	public IExploreSkillInteractComponent ValueAsIExploreSkillInteractComponent()
	{
		return this.Value<IExploreSkillInteractComponent>().Value;
	}

	public IExploreSkillInteractGroupComponent ValueAsIExploreSkillInteractGroupComponent()
	{
		return this.Value<IExploreSkillInteractGroupComponent>().Value;
	}

	public IFanComponent ValueAsIFanComponent()
	{
		return this.Value<IFanComponent>().Value;
	}

	public IPasserbyNpcSpawnComponent ValueAsIPasserbyNpcSpawnComponent()
	{
		return this.Value<IPasserbyNpcSpawnComponent>().Value;
	}

	public IModelComponent ValueAsIModelComponent()
	{
		return this.Value<IModelComponent>().Value;
	}

	public IEntityBundleComponent ValueAsIEntityBundleComponent()
	{
		return this.Value<IEntityBundleComponent>().Value;
	}

	public IBeamCastComponent ValueAsIBeamCastComponent()
	{
		return this.Value<IBeamCastComponent>().Value;
	}

	public IBeamReceiveComponent ValueAsIBeamReceiveComponent()
	{
		return this.Value<IBeamReceiveComponent>().Value;
	}

	public ITimeStopComponent ValueAsITimeStopComponent()
	{
		return this.Value<ITimeStopComponent>().Value;
	}

	public IPortalComponent ValueAsIPortalComponent()
	{
		return this.Value<IPortalComponent>().Value;
	}

	public IDynamicPortalCreatorComponent ValueAsIDynamicPortalCreatorComponent()
	{
		return this.Value<IDynamicPortalCreatorComponent>().Value;
	}

	public INoRenderPortalComponent ValueAsINoRenderPortalComponent()
	{
		return this.Value<INoRenderPortalComponent>().Value;
	}

	public IEffectAreaComponent ValueAsIEffectAreaComponent()
	{
		return this.Value<IEffectAreaComponent>().Value;
	}

	public IPhysicsConstraintComponent ValueAsIPhysicsConstraintComponent()
	{
		return this.Value<IPhysicsConstraintComponent>().Value;
	}

	public IFollowDecorationComponent ValueAsIFollowDecorationComponent()
	{
		return this.Value<IFollowDecorationComponent>().Value;
	}

	public IFollowShooterComponent ValueAsIFollowShooterComponent()
	{
		return this.Value<IFollowShooterComponent>().Value;
	}

	public IConnectorComponent ValueAsIConnectorComponent()
	{
		return this.Value<IConnectorComponent>().Value;
	}

	public ISceneTextComponent ValueAsISceneTextComponent()
	{
		return this.Value<ISceneTextComponent>().Value;
	}

	public INavMeshComponent ValueAsINavMeshComponent()
	{
		return this.Value<INavMeshComponent>().Value;
	}

	public ICharacterConnectorComponent ValueAsICharacterConnectorComponent()
	{
		return this.Value<ICharacterConnectorComponent>().Value;
	}

	public IAiGearStrategyComponent ValueAsIAiGearStrategyComponent()
	{
		return this.Value<IAiGearStrategyComponent>().Value;
	}

	public IPickInteractComponent ValueAsIPickInteractComponent()
	{
		return this.Value<IPickInteractComponent>().Value;
	}

	public IChessmanComponent ValueAsIChessmanComponent()
	{
		return this.Value<IChessmanComponent>().Value;
	}

	public IClientTriggerComponent ValueAsIClientTriggerComponent()
	{
		return this.Value<IClientTriggerComponent>().Value;
	}

	public ILocationSafetyComponent ValueAsILocationSafetyComponent()
	{
		return this.Value<ILocationSafetyComponent>().Value;
	}

	public IBatchBulletCasterComponent ValueAsIBatchBulletCasterComponent()
	{
		return this.Value<IBatchBulletCasterComponent>().Value;
	}

	public IVehicleComponent ValueAsIVehicleComponent()
	{
		return this.Value<IVehicleComponent>().Value;
	}

	public IEnrichmentAreaComponent ValueAsIEnrichmentAreaComponent()
	{
		return this.Value<IEnrichmentAreaComponent>().Value;
	}

	public IMonitorComponent ValueAsIMonitorComponent()
	{
		return this.Value<IMonitorComponent>().Value;
	}

	public IGroupAiComponent ValueAsIGroupAiComponent()
	{
		return this.Value<IGroupAiComponent>().Value;
	}

	public IInhalationAbilityComponent ValueAsIInhalationAbilityComponent()
	{
		return this.Value<IInhalationAbilityComponent>().Value;
	}

	public IInhaledItemComponent ValueAsIInhaledItemComponent()
	{
		return this.Value<IInhaledItemComponent>().Value;
	}

	public IAirPassageComponent ValueAsIAirPassageComponent()
	{
		return this.Value<IAirPassageComponent>().Value;
	}

	public IRenderSpecifiedRangeComponent ValueAsIRenderSpecifiedRangeComponent()
	{
		return this.Value<IRenderSpecifiedRangeComponent>().Value;
	}

	public ILevelPrefabPerformComponent ValueAsILevelPrefabPerformComponent()
	{
		return this.Value<ILevelPrefabPerformComponent>().Value;
	}

	public ISceneItemAiComponent ValueAsISceneItemAiComponent()
	{
		return this.Value<ISceneItemAiComponent>().Value;
	}

	public IGravityFlipComponent ValueAsIGravityFlipComponent()
	{
		return this.Value<IGravityFlipComponent>().Value;
	}

	public ILevelSequenceFrameEventComponent ValueAsILevelSequenceFrameEventComponent()
	{
		return this.Value<ILevelSequenceFrameEventComponent>().Value;
	}

	public ILevelQteComponent ValueAsILevelQteComponent()
	{
		return this.Value<ILevelQteComponent>().Value;
	}

	public IWalkingPatternComponent ValueAsIWalkingPatternComponent()
	{
		return this.Value<IWalkingPatternComponent>().Value;
	}

	public ILifePointCenterComponent ValueAsILifePointCenterComponent()
	{
		return this.Value<ILifePointCenterComponent>().Value;
	}

	public IHackManagementComponent ValueAsIHackManagementComponent()
	{
		return this.Value<IHackManagementComponent>().Value;
	}

	public IClientConditionListenerComponent ValueAsIClientConditionListenerComponent()
	{
		return this.Value<IClientConditionListenerComponent>().Value;
	}

	public ITemplateEntitySpawnerComponent ValueAsITemplateEntitySpawnerComponent()
	{
		return this.Value<ITemplateEntitySpawnerComponent>().Value;
	}

	public IWindSourceComponent ValueAsIWindSourceComponent()
	{
		return this.Value<IWindSourceComponent>().Value;
	}

	public ISlideRailComponent ValueAsISlideRailComponent()
	{
		return this.Value<ISlideRailComponent>().Value;
	}

	public ISlidePerformComponent ValueAsISlidePerformComponent()
	{
		return this.Value<ISlidePerformComponent>().Value;
	}

	public IRollBlockComponent ValueAsIRollBlockComponent()
	{
		return this.Value<IRollBlockComponent>().Value;
	}

	public IRollBlockFloorComponent ValueAsIRollBlockFloorComponent()
	{
		return this.Value<IRollBlockFloorComponent>().Value;
	}

	public IRollBlockItemComponent ValueAsIRollBlockItemComponent()
	{
		return this.Value<IRollBlockItemComponent>().Value;
	}

	public ICurveControlComponent ValueAsICurveControlComponent()
	{
		return this.Value<ICurveControlComponent>().Value;
	}

	public ISimpleCombatComponent ValueAsISimpleCombatComponent()
	{
		return this.Value<ISimpleCombatComponent>().Value;
	}

	public IGridObjectComponent ValueAsIGridObjectComponent()
	{
		return this.Value<IGridObjectComponent>().Value;
	}

	public IGodKingFrequencyControllerComponent ValueAsIGodKingFrequencyControllerComponent()
	{
		return this.Value<IGodKingFrequencyControllerComponent>().Value;
	}

	public IPerformanceOptimizationComponent ValueAsIPerformanceOptimizationComponent()
	{
		return this.Value<IPerformanceOptimizationComponent>().Value;
	}

	public ISceneItemEventListenerComponent ValueAsISceneItemEventListenerComponent()
	{
		return this.Value<ISceneItemEventListenerComponent>().Value;
	}

	public IDynamicSpawnMonsterPointComponent ValueAsIDynamicSpawnMonsterPointComponent()
	{
		return this.Value<IDynamicSpawnMonsterPointComponent>().Value;
	}

	public IDynamicSpawnMonsterComponent ValueAsIDynamicSpawnMonsterComponent()
	{
		return this.Value<IDynamicSpawnMonsterComponent>().Value;
	}

	public ISunSpiritCollectComponent ValueAsISunSpiritCollectComponent()
	{
		return this.Value<ISunSpiritCollectComponent>().Value;
	}

	public ISunSpiritLauncherComponent ValueAsISunSpiritLauncherComponent()
	{
		return this.Value<ISunSpiritLauncherComponent>().Value;
	}

	public ISunSpiritGearComponent ValueAsISunSpiritGearComponent()
	{
		return this.Value<ISunSpiritGearComponent>().Value;
	}

	public IMotorSlideComponent ValueAsIMotorSlideComponent()
	{
		return this.Value<IMotorSlideComponent>().Value;
	}

	public IProceduralVisualComponent ValueAsIProceduralVisualComponent()
	{
		return this.Value<IProceduralVisualComponent>().Value;
	}

	public IRoadNetworkNavigationComponent ValueAsIRoadNetworkNavigationComponent()
	{
		return this.Value<IRoadNetworkNavigationComponent>().Value;
	}

	public IFurnitureSlotComponent ValueAsIFurnitureSlotComponent()
	{
		return this.Value<IFurnitureSlotComponent>().Value;
	}

	public IVisionDisplayComponent ValueAsIVisionDisplayComponent()
	{
		return this.Value<IVisionDisplayComponent>().Value;
	}

	public ISystemModuleDataSyncComponent ValueAsISystemModuleDataSyncComponent()
	{
		return this.Value<ISystemModuleDataSyncComponent>().Value;
	}

	public IExhibitComponent ValueAsIExhibitComponent()
	{
		return this.Value<IExhibitComponent>().Value;
	}

	public ITimeScheduleComponent ValueAsITimeScheduleComponent()
	{
		return this.Value<ITimeScheduleComponent>().Value;
	}

	public IProjectorComponent ValueAsIProjectorComponent()
	{
		return this.Value<IProjectorComponent>().Value;
	}

	public IProceduralMaterialComponent ValueAsIProceduralMaterialComponent()
	{
		return this.Value<IProceduralMaterialComponent>().Value;
	}

	public IGameplayDataPersistenceComponent ValueAsIGameplayDataPersistenceComponent()
	{
		return this.Value<IGameplayDataPersistenceComponent>().Value;
	}

	public IFlowerPollutionComponent ValueAsIFlowerPollutionComponent()
	{
		return this.Value<IFlowerPollutionComponent>().Value;
	}

	public IQuickHackComponent ValueAsIQuickHackComponent()
	{
		return this.Value<IQuickHackComponent>().Value;
	}

	public IDollGrabMachineComponent ValueAsIDollGrabMachineComponent()
	{
		return this.Value<IDollGrabMachineComponent>().Value;
	}

	public IDollGrabShowcaseComponent ValueAsIDollGrabShowcaseComponent()
	{
		return this.Value<IDollGrabShowcaseComponent>().Value;
	}

	public IWuWaGoComponent ValueAsIWuWaGoComponent()
	{
		return this.Value<IWuWaGoComponent>().Value;
	}

	public IDragActorPlayComponent ValueAsIDragActorPlayComponent()
	{
		return this.Value<IDragActorPlayComponent>().Value;
	}

	public IPathDrivenActorSpawnerComponent ValueAsIPathDrivenActorSpawnerComponent()
	{
		return this.Value<IPathDrivenActorSpawnerComponent>().Value;
	}

	public IElementalHolderComponent ValueAsIElementalHolderComponent()
	{
		return this.Value<IElementalHolderComponent>().Value;
	}

	public IElementalEffectComponent ValueAsIElementalEffectComponent()
	{
		return this.Value<IElementalEffectComponent>().Value;
	}

	public IElementalBoxFoundationComponent ValueAsIElementalBoxFoundationComponent()
	{
		return this.Value<IElementalBoxFoundationComponent>().Value;
	}

	public IElementalWellComponent ValueAsIElementalWellComponent()
	{
		return this.Value<IElementalWellComponent>().Value;
	}

	public IStreamingSourceTriggerPointComponent ValueAsIStreamingSourceTriggerPointComponent()
	{
		return this.Value<IStreamingSourceTriggerPointComponent>().Value;
	}

	public IGraph3dComponent ValueAsIGraph3dComponent()
	{
		return this.Value<IGraph3dComponent>().Value;
	}

	public IGraph3dEffectComponent ValueAsIGraph3dEffectComponent()
	{
		return this.Value<IGraph3dEffectComponent>().Value;
	}

	public INoiseRemovalComponent ValueAsINoiseRemovalComponent()
	{
		return this.Value<INoiseRemovalComponent>().Value;
	}

	public IFrequencyPaintComponent ValueAsIFrequencyPaintComponent()
	{
		return this.Value<IFrequencyPaintComponent>().Value;
	}

	public ITurntableConnectorComponent ValueAsITurntableConnectorComponent()
	{
		return this.Value<ITurntableConnectorComponent>().Value;
	}

	public IAbilityTransferComponent ValueAsIAbilityTransferComponent()
	{
		return this.Value<IAbilityTransferComponent>().Value;
	}

	public ISceneRadioEmitComponent ValueAsISceneRadioEmitComponent()
	{
		return this.Value<ISceneRadioEmitComponent>().Value;
	}
}
