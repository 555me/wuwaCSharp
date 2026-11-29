using System;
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public Span<byte> GetKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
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

	public IDynamicLevelPlayComponent ValueAsIDynamicLevelPlayComponent()
	{
		return this.Value<IDynamicLevelPlayComponent>().Value;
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

	public IDynamicLevelPlayRandomPointComponent ValueAsIDynamicLevelPlayRandomPointComponent()
	{
		return this.Value<IDynamicLevelPlayRandomPointComponent>().Value;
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

	public static Offset<TComponentData> CreateTComponentData(FlatBufferBuilder builder, StringOffset keyOffset = default(StringOffset), IComponentBase_Union value_type = IComponentBase_Union.NONE, int valueOffset = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddValue(builder, valueOffset);
		AddKey(builder, keyOffset);
		AddValueType(builder, value_type);
		return EndTComponentData(builder);
	}

	public static void StartTComponentData(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddKey(FlatBufferBuilder builder, StringOffset keyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, keyOffset.Value, 0);
	}

	public static void AddValueType(FlatBufferBuilder builder, IComponentBase_Union valueType)
	{
		builder.AddByte(1, (byte)valueType, (byte)0);
	}

	public static void AddValue(FlatBufferBuilder builder, int valueOffset)
	{
		builder.AddOffset(2, valueOffset, 0);
	}

	public static Offset<TComponentData> EndTComponentData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<TComponentData>(builder.EndTable());
	}

	public TComponentDataT UnPack()
	{
		TComponentDataT tComponentDataT = new TComponentDataT();
		UnPackTo(tComponentDataT);
		return tComponentDataT;
	}

	public void UnPackTo(TComponentDataT _o)
	{
		_o.Key = Key;
		_o.Value = new IComponentBase_UnionUnion();
		_o.Value.Type = ValueType;
		switch (ValueType)
		{
		case IComponentBase_Union.IComponentBase:
			_o.Value.Value = (this.Value<IComponentBase>().HasValue ? this.Value<IComponentBase>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IUnUseComponent:
			_o.Value.Value = (this.Value<IUnUseComponent>().HasValue ? this.Value<IUnUseComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IInteractiveComponent:
			_o.Value.Value = (this.Value<IInteractiveComponent>().HasValue ? this.Value<IInteractiveComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISwitcherComponent:
			_o.Value.Value = (this.Value<ISwitcherComponent>().HasValue ? this.Value<ISwitcherComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRotatorComponent:
			_o.Value.Value = (this.Value<IRotatorComponent>().HasValue ? this.Value<IRotatorComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IBehaviorFlowComponent:
			_o.Value.Value = (this.Value<IBehaviorFlowComponent>().HasValue ? this.Value<IBehaviorFlowComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IFlowComponent:
			_o.Value.Value = (this.Value<IFlowComponent>().HasValue ? this.Value<IFlowComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITriggerUe5Component:
			_o.Value.Value = (this.Value<ITriggerUe5Component>().HasValue ? this.Value<ITriggerUe5Component>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IMoveComponent:
			_o.Value.Value = (this.Value<IMoveComponent>().HasValue ? this.Value<IMoveComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IActorStateComponent:
			_o.Value.Value = (this.Value<IActorStateComponent>().HasValue ? this.Value<IActorStateComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ICalculateComponent:
			_o.Value.Value = (this.Value<ICalculateComponent>().HasValue ? this.Value<ICalculateComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRefreshGroup:
			_o.Value.Value = (this.Value<IRefreshGroup>().HasValue ? this.Value<IRefreshGroup>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRefreshSingleComponent:
			_o.Value.Value = (this.Value<IRefreshSingleComponent>().HasValue ? this.Value<IRefreshSingleComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRotatorComponent2:
			_o.Value.Value = (this.Value<IRotatorComponent2>().HasValue ? this.Value<IRotatorComponent2>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISphereFactoryComponent:
			_o.Value.Value = (this.Value<ISphereFactoryComponent>().HasValue ? this.Value<ISphereFactoryComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISpringComponent:
			_o.Value.Value = (this.Value<ISpringComponent>().HasValue ? this.Value<ISpringComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITrampleUe5Component:
			_o.Value.Value = (this.Value<ITrampleUe5Component>().HasValue ? this.Value<ITrampleUe5Component>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IUndergroundComponent:
			_o.Value.Value = (this.Value<IUndergroundComponent>().HasValue ? this.Value<IUndergroundComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IGrabComponent:
			_o.Value.Value = (this.Value<IGrabComponent>().HasValue ? this.Value<IGrabComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IInteractComponent:
			_o.Value.Value = (this.Value<IInteractComponent>().HasValue ? this.Value<IInteractComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IVarComponent:
			_o.Value.Value = (this.Value<IVarComponent>().HasValue ? this.Value<IVarComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IPatrol:
			_o.Value.Value = (this.Value<IPatrol>().HasValue ? this.Value<IPatrol>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IAiComponent:
			_o.Value.Value = (this.Value<IAiComponent>().HasValue ? this.Value<IAiComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IAttributeComponent:
			_o.Value.Value = (this.Value<IAttributeComponent>().HasValue ? this.Value<IAttributeComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IEditCustomAoiComponent:
			_o.Value.Value = (this.Value<IEditCustomAoiComponent>().HasValue ? this.Value<IEditCustomAoiComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IBaseInfoComponent:
			_o.Value.Value = (this.Value<IBaseInfoComponent>().HasValue ? this.Value<IBaseInfoComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRewardComponent:
			_o.Value.Value = (this.Value<IRewardComponent>().HasValue ? this.Value<IRewardComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IDynamicEntityRewardComponent:
			_o.Value.Value = (this.Value<IDynamicEntityRewardComponent>().HasValue ? this.Value<IDynamicEntityRewardComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IIndependentSystemRewardComponent:
			_o.Value.Value = (this.Value<IIndependentSystemRewardComponent>().HasValue ? this.Value<IIndependentSystemRewardComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRefreshComponent:
			_o.Value.Value = (this.Value<IRefreshComponent>().HasValue ? this.Value<IRefreshComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRefreshGroupComponent:
			_o.Value.Value = (this.Value<IRefreshGroupComponent>().HasValue ? this.Value<IRefreshGroupComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IEntityBatchRefreshComponent:
			_o.Value.Value = (this.Value<IEntityBatchRefreshComponent>().HasValue ? this.Value<IEntityBatchRefreshComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITreasureBoxComponent:
			_o.Value.Value = (this.Value<ITreasureBoxComponent>().HasValue ? this.Value<ITreasureBoxComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITriggerComponent:
			_o.Value.Value = (this.Value<ITriggerComponent>().HasValue ? this.Value<ITriggerComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IEntityStateComponent:
			_o.Value.Value = (this.Value<IEntityStateComponent>().HasValue ? this.Value<IEntityStateComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISceneItemAttributeComponent:
			_o.Value.Value = (this.Value<ISceneItemAttributeComponent>().HasValue ? this.Value<ISceneItemAttributeComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IEntityAudioComponent:
			_o.Value.Value = (this.Value<IEntityAudioComponent>().HasValue ? this.Value<IEntityAudioComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IEntityStateAudioComponent:
			_o.Value.Value = (this.Value<IEntityStateAudioComponent>().HasValue ? this.Value<IEntityStateAudioComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IEntityCustomAudioComponent:
			_o.Value.Value = (this.Value<IEntityCustomAudioComponent>().HasValue ? this.Value<IEntityCustomAudioComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITrampleComponent:
			_o.Value.Value = (this.Value<ITrampleComponent>().HasValue ? this.Value<ITrampleComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IEntityGroupComponent:
			_o.Value.Value = (this.Value<IEntityGroupComponent>().HasValue ? this.Value<IEntityGroupComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IHookLockPoint:
			_o.Value.Value = (this.Value<IHookLockPoint>().HasValue ? this.Value<IHookLockPoint>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRoleMotionInteractComponent:
			_o.Value.Value = (this.Value<IRoleMotionInteractComponent>().HasValue ? this.Value<IRoleMotionInteractComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IHookFetchComponent:
			_o.Value.Value = (this.Value<IHookFetchComponent>().HasValue ? this.Value<IHookFetchComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IItemFoundation:
			_o.Value.Value = (this.Value<IItemFoundation>().HasValue ? this.Value<IItemFoundation>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IResetEntitiesPosComponent:
			_o.Value.Value = (this.Value<IResetEntitiesPosComponent>().HasValue ? this.Value<IResetEntitiesPosComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IResetSelfPosComponent:
			_o.Value.Value = (this.Value<IResetSelfPosComponent>().HasValue ? this.Value<IResetSelfPosComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ICollectComponent:
			_o.Value.Value = (this.Value<ICollectComponent>().HasValue ? this.Value<ICollectComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITeleControl2:
			_o.Value.Value = (this.Value<ITeleControl2>().HasValue ? this.Value<ITeleControl2>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IItemFoundation2:
			_o.Value.Value = (this.Value<IItemFoundation2>().HasValue ? this.Value<IItemFoundation2>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IPullingFoundation:
			_o.Value.Value = (this.Value<IPullingFoundation>().HasValue ? this.Value<IPullingFoundation>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ILevelPlayComponent:
			_o.Value.Value = (this.Value<ILevelPlayComponent>().HasValue ? this.Value<ILevelPlayComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IDynamicLevelPlayComponent:
			_o.Value.Value = (this.Value<IDynamicLevelPlayComponent>().HasValue ? this.Value<IDynamicLevelPlayComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IVisionComponent:
			_o.Value.Value = (this.Value<IVisionComponent>().HasValue ? this.Value<IVisionComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IVisionCaptureComponent:
			_o.Value.Value = (this.Value<IVisionCaptureComponent>().HasValue ? this.Value<IVisionCaptureComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IAdsorbComponent:
			_o.Value.Value = (this.Value<IAdsorbComponent>().HasValue ? this.Value<IAdsorbComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITeleportComponent:
			_o.Value.Value = (this.Value<ITeleportComponent>().HasValue ? this.Value<ITeleportComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISpawnMonsterComponent:
			_o.Value.Value = (this.Value<ISpawnMonsterComponent>().HasValue ? this.Value<ISpawnMonsterComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IHitComponentBase:
			_o.Value.Value = (this.Value<IHitComponentBase>().HasValue ? this.Value<IHitComponentBase>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IDestructibleItem:
			_o.Value.Value = (this.Value<IDestructibleItem>().HasValue ? this.Value<IDestructibleItem>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITargetGearComponent:
			_o.Value.Value = (this.Value<ITargetGearComponent>().HasValue ? this.Value<ITargetGearComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IProgressBarControlComponent:
			_o.Value.Value = (this.Value<IProgressBarControlComponent>().HasValue ? this.Value<IProgressBarControlComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IHitComponent:
			_o.Value.Value = (this.Value<IHitComponent>().HasValue ? this.Value<IHitComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITargetGearGroupComponent:
			_o.Value.Value = (this.Value<ITargetGearGroupComponent>().HasValue ? this.Value<ITargetGearGroupComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.INpcPerformComponent:
			_o.Value.Value = (this.Value<INpcPerformComponent>().HasValue ? this.Value<INpcPerformComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IInteractGearComponent:
			_o.Value.Value = (this.Value<IInteractGearComponent>().HasValue ? this.Value<IInteractGearComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ILiftComponent:
			_o.Value.Value = (this.Value<ILiftComponent>().HasValue ? this.Value<ILiftComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IConveyorBeltComponent:
			_o.Value.Value = (this.Value<IConveyorBeltComponent>().HasValue ? this.Value<IConveyorBeltComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IFollowTrackComponent:
			_o.Value.Value = (this.Value<IFollowTrackComponent>().HasValue ? this.Value<IFollowTrackComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISceneItemLifeCycleComponent:
			_o.Value.Value = (this.Value<ISceneItemLifeCycleComponent>().HasValue ? this.Value<ISceneItemLifeCycleComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IFightInteractComponent:
			_o.Value.Value = (this.Value<IFightInteractComponent>().HasValue ? this.Value<IFightInteractComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IBubbleComponent:
			_o.Value.Value = (this.Value<IBubbleComponent>().HasValue ? this.Value<IBubbleComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.INearbyTrackingComponent:
			_o.Value.Value = (this.Value<INearbyTrackingComponent>().HasValue ? this.Value<INearbyTrackingComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IEntityPackageComponent:
			_o.Value.Value = (this.Value<IEntityPackageComponent>().HasValue ? this.Value<IEntityPackageComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISkyboxComponent:
			_o.Value.Value = (this.Value<ISkyboxComponent>().HasValue ? this.Value<ISkyboxComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IStateHintComponent:
			_o.Value.Value = (this.Value<IStateHintComponent>().HasValue ? this.Value<IStateHintComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IEntityVisibleComponent:
			_o.Value.Value = (this.Value<IEntityVisibleComponent>().HasValue ? this.Value<IEntityVisibleComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ICombinedVisibleGroupComponent:
			_o.Value.Value = (this.Value<ICombinedVisibleGroupComponent>().HasValue ? this.Value<ICombinedVisibleGroupComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IWeaponComponent:
			_o.Value.Value = (this.Value<IWeaponComponent>().HasValue ? this.Value<IWeaponComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IDungeonEntryComponent:
			_o.Value.Value = (this.Value<IDungeonEntryComponent>().HasValue ? this.Value<IDungeonEntryComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IResurrectionComponent:
			_o.Value.Value = (this.Value<IResurrectionComponent>().HasValue ? this.Value<IResurrectionComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IBuffProducerComponent:
			_o.Value.Value = (this.Value<IBuffProducerComponent>().HasValue ? this.Value<IBuffProducerComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IBuffConsumerComponent:
			_o.Value.Value = (this.Value<IBuffConsumerComponent>().HasValue ? this.Value<IBuffConsumerComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IGuideLineCreatorComponent:
			_o.Value.Value = (this.Value<IGuideLineCreatorComponent>().HasValue ? this.Value<IGuideLineCreatorComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IInteractAudioComponent:
			_o.Value.Value = (this.Value<IInteractAudioComponent>().HasValue ? this.Value<IInteractAudioComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IDropComponent:
			_o.Value.Value = (this.Value<IDropComponent>().HasValue ? this.Value<IDropComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IVisionItemComponent:
			_o.Value.Value = (this.Value<IVisionItemComponent>().HasValue ? this.Value<IVisionItemComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IAdviseItemComponent:
			_o.Value.Value = (this.Value<IAdviseItemComponent>().HasValue ? this.Value<IAdviseItemComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IMonsterComponent:
			_o.Value.Value = (this.Value<IMonsterComponent>().HasValue ? this.Value<IMonsterComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ICombatComponent:
			_o.Value.Value = (this.Value<ICombatComponent>().HasValue ? this.Value<ICombatComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IEntityListComponent:
			_o.Value.Value = (this.Value<IEntityListComponent>().HasValue ? this.Value<IEntityListComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IAnimalComponent:
			_o.Value.Value = (this.Value<IAnimalComponent>().HasValue ? this.Value<IAnimalComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISceneItemMovementComponent:
			_o.Value.Value = (this.Value<ISceneItemMovementComponent>().HasValue ? this.Value<ISceneItemMovementComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRangeComponent:
			_o.Value.Value = (this.Value<IRangeComponent>().HasValue ? this.Value<IRangeComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IExtraRangeComponent:
			_o.Value.Value = (this.Value<IExtraRangeComponent>().HasValue ? this.Value<IExtraRangeComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITimelineTrackControlComponent:
			_o.Value.Value = (this.Value<ITimelineTrackControlComponent>().HasValue ? this.Value<ITimelineTrackControlComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISplineComponent:
			_o.Value.Value = (this.Value<ISplineComponent>().HasValue ? this.Value<ISplineComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IAirWallSpawnerComponent:
			_o.Value.Value = (this.Value<IAirWallSpawnerComponent>().HasValue ? this.Value<IAirWallSpawnerComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISceneActorRefComponent:
			_o.Value.Value = (this.Value<ISceneActorRefComponent>().HasValue ? this.Value<ISceneActorRefComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISceneBulletComponent:
			_o.Value.Value = (this.Value<ISceneBulletComponent>().HasValue ? this.Value<ISceneBulletComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITurntableControlComponent:
			_o.Value.Value = (this.Value<ITurntableControlComponent>().HasValue ? this.Value<ITurntableControlComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IConditionListenerComponent:
			_o.Value.Value = (this.Value<IConditionListenerComponent>().HasValue ? this.Value<IConditionListenerComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IAttachTargetComponent:
			_o.Value.Value = (this.Value<IAttachTargetComponent>().HasValue ? this.Value<IAttachTargetComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IReboundComponent:
			_o.Value.Value = (this.Value<IReboundComponent>().HasValue ? this.Value<IReboundComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IJigsawItem:
			_o.Value.Value = (this.Value<IJigsawItem>().HasValue ? this.Value<IJigsawItem>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IJigsawFoundation:
			_o.Value.Value = (this.Value<IJigsawFoundation>().HasValue ? this.Value<IJigsawFoundation>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ILevelAIComponent:
			_o.Value.Value = (this.Value<ILevelAIComponent>().HasValue ? this.Value<ILevelAIComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ILevitateMagnetComponent:
			_o.Value.Value = (this.Value<ILevitateMagnetComponent>().HasValue ? this.Value<ILevitateMagnetComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IPhotoTargetComponent:
			_o.Value.Value = (this.Value<IPhotoTargetComponent>().HasValue ? this.Value<IPhotoTargetComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IAiAlertNotifyComponent:
			_o.Value.Value = (this.Value<IAiAlertNotifyComponent>().HasValue ? this.Value<IAiAlertNotifyComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IMonsterGachaItemComponent:
			_o.Value.Value = (this.Value<IMonsterGachaItemComponent>().HasValue ? this.Value<IMonsterGachaItemComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IMonsterGachaBaseComponent:
			_o.Value.Value = (this.Value<IMonsterGachaBaseComponent>().HasValue ? this.Value<IMonsterGachaBaseComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IDynamicTeleportComponent:
			_o.Value.Value = (this.Value<IDynamicTeleportComponent>().HasValue ? this.Value<IDynamicTeleportComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IExploreSkillInteractComponent:
			_o.Value.Value = (this.Value<IExploreSkillInteractComponent>().HasValue ? this.Value<IExploreSkillInteractComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IExploreSkillInteractGroupComponent:
			_o.Value.Value = (this.Value<IExploreSkillInteractGroupComponent>().HasValue ? this.Value<IExploreSkillInteractGroupComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IFanComponent:
			_o.Value.Value = (this.Value<IFanComponent>().HasValue ? this.Value<IFanComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IPasserbyNpcSpawnComponent:
			_o.Value.Value = (this.Value<IPasserbyNpcSpawnComponent>().HasValue ? this.Value<IPasserbyNpcSpawnComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IModelComponent:
			_o.Value.Value = (this.Value<IModelComponent>().HasValue ? this.Value<IModelComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IEntityBundleComponent:
			_o.Value.Value = (this.Value<IEntityBundleComponent>().HasValue ? this.Value<IEntityBundleComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IBeamCastComponent:
			_o.Value.Value = (this.Value<IBeamCastComponent>().HasValue ? this.Value<IBeamCastComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IBeamReceiveComponent:
			_o.Value.Value = (this.Value<IBeamReceiveComponent>().HasValue ? this.Value<IBeamReceiveComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITimeStopComponent:
			_o.Value.Value = (this.Value<ITimeStopComponent>().HasValue ? this.Value<ITimeStopComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IPortalComponent:
			_o.Value.Value = (this.Value<IPortalComponent>().HasValue ? this.Value<IPortalComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IDynamicPortalCreatorComponent:
			_o.Value.Value = (this.Value<IDynamicPortalCreatorComponent>().HasValue ? this.Value<IDynamicPortalCreatorComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.INoRenderPortalComponent:
			_o.Value.Value = (this.Value<INoRenderPortalComponent>().HasValue ? this.Value<INoRenderPortalComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IEffectAreaComponent:
			_o.Value.Value = (this.Value<IEffectAreaComponent>().HasValue ? this.Value<IEffectAreaComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IPhysicsConstraintComponent:
			_o.Value.Value = (this.Value<IPhysicsConstraintComponent>().HasValue ? this.Value<IPhysicsConstraintComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IFollowDecorationComponent:
			_o.Value.Value = (this.Value<IFollowDecorationComponent>().HasValue ? this.Value<IFollowDecorationComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IFollowShooterComponent:
			_o.Value.Value = (this.Value<IFollowShooterComponent>().HasValue ? this.Value<IFollowShooterComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IConnectorComponent:
			_o.Value.Value = (this.Value<IConnectorComponent>().HasValue ? this.Value<IConnectorComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISceneTextComponent:
			_o.Value.Value = (this.Value<ISceneTextComponent>().HasValue ? this.Value<ISceneTextComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.INavMeshComponent:
			_o.Value.Value = (this.Value<INavMeshComponent>().HasValue ? this.Value<INavMeshComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IDynamicLevelPlayRandomPointComponent:
			_o.Value.Value = (this.Value<IDynamicLevelPlayRandomPointComponent>().HasValue ? this.Value<IDynamicLevelPlayRandomPointComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ICharacterConnectorComponent:
			_o.Value.Value = (this.Value<ICharacterConnectorComponent>().HasValue ? this.Value<ICharacterConnectorComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IAiGearStrategyComponent:
			_o.Value.Value = (this.Value<IAiGearStrategyComponent>().HasValue ? this.Value<IAiGearStrategyComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IPickInteractComponent:
			_o.Value.Value = (this.Value<IPickInteractComponent>().HasValue ? this.Value<IPickInteractComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IChessmanComponent:
			_o.Value.Value = (this.Value<IChessmanComponent>().HasValue ? this.Value<IChessmanComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IClientTriggerComponent:
			_o.Value.Value = (this.Value<IClientTriggerComponent>().HasValue ? this.Value<IClientTriggerComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ILocationSafetyComponent:
			_o.Value.Value = (this.Value<ILocationSafetyComponent>().HasValue ? this.Value<ILocationSafetyComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IBatchBulletCasterComponent:
			_o.Value.Value = (this.Value<IBatchBulletCasterComponent>().HasValue ? this.Value<IBatchBulletCasterComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IVehicleComponent:
			_o.Value.Value = (this.Value<IVehicleComponent>().HasValue ? this.Value<IVehicleComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IEnrichmentAreaComponent:
			_o.Value.Value = (this.Value<IEnrichmentAreaComponent>().HasValue ? this.Value<IEnrichmentAreaComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IMonitorComponent:
			_o.Value.Value = (this.Value<IMonitorComponent>().HasValue ? this.Value<IMonitorComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IGroupAiComponent:
			_o.Value.Value = (this.Value<IGroupAiComponent>().HasValue ? this.Value<IGroupAiComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IInhalationAbilityComponent:
			_o.Value.Value = (this.Value<IInhalationAbilityComponent>().HasValue ? this.Value<IInhalationAbilityComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IInhaledItemComponent:
			_o.Value.Value = (this.Value<IInhaledItemComponent>().HasValue ? this.Value<IInhaledItemComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IAirPassageComponent:
			_o.Value.Value = (this.Value<IAirPassageComponent>().HasValue ? this.Value<IAirPassageComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRenderSpecifiedRangeComponent:
			_o.Value.Value = (this.Value<IRenderSpecifiedRangeComponent>().HasValue ? this.Value<IRenderSpecifiedRangeComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ILevelPrefabPerformComponent:
			_o.Value.Value = (this.Value<ILevelPrefabPerformComponent>().HasValue ? this.Value<ILevelPrefabPerformComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISceneItemAiComponent:
			_o.Value.Value = (this.Value<ISceneItemAiComponent>().HasValue ? this.Value<ISceneItemAiComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IGravityFlipComponent:
			_o.Value.Value = (this.Value<IGravityFlipComponent>().HasValue ? this.Value<IGravityFlipComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ILevelSequenceFrameEventComponent:
			_o.Value.Value = (this.Value<ILevelSequenceFrameEventComponent>().HasValue ? this.Value<ILevelSequenceFrameEventComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ILevelQteComponent:
			_o.Value.Value = (this.Value<ILevelQteComponent>().HasValue ? this.Value<ILevelQteComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IWalkingPatternComponent:
			_o.Value.Value = (this.Value<IWalkingPatternComponent>().HasValue ? this.Value<IWalkingPatternComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ILifePointCenterComponent:
			_o.Value.Value = (this.Value<ILifePointCenterComponent>().HasValue ? this.Value<ILifePointCenterComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IHackManagementComponent:
			_o.Value.Value = (this.Value<IHackManagementComponent>().HasValue ? this.Value<IHackManagementComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IClientConditionListenerComponent:
			_o.Value.Value = (this.Value<IClientConditionListenerComponent>().HasValue ? this.Value<IClientConditionListenerComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITemplateEntitySpawnerComponent:
			_o.Value.Value = (this.Value<ITemplateEntitySpawnerComponent>().HasValue ? this.Value<ITemplateEntitySpawnerComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IWindSourceComponent:
			_o.Value.Value = (this.Value<IWindSourceComponent>().HasValue ? this.Value<IWindSourceComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISlideRailComponent:
			_o.Value.Value = (this.Value<ISlideRailComponent>().HasValue ? this.Value<ISlideRailComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISlidePerformComponent:
			_o.Value.Value = (this.Value<ISlidePerformComponent>().HasValue ? this.Value<ISlidePerformComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRollBlockComponent:
			_o.Value.Value = (this.Value<IRollBlockComponent>().HasValue ? this.Value<IRollBlockComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRollBlockFloorComponent:
			_o.Value.Value = (this.Value<IRollBlockFloorComponent>().HasValue ? this.Value<IRollBlockFloorComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRollBlockItemComponent:
			_o.Value.Value = (this.Value<IRollBlockItemComponent>().HasValue ? this.Value<IRollBlockItemComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ICurveControlComponent:
			_o.Value.Value = (this.Value<ICurveControlComponent>().HasValue ? this.Value<ICurveControlComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISimpleCombatComponent:
			_o.Value.Value = (this.Value<ISimpleCombatComponent>().HasValue ? this.Value<ISimpleCombatComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IGridObjectComponent:
			_o.Value.Value = (this.Value<IGridObjectComponent>().HasValue ? this.Value<IGridObjectComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IGodKingFrequencyControllerComponent:
			_o.Value.Value = (this.Value<IGodKingFrequencyControllerComponent>().HasValue ? this.Value<IGodKingFrequencyControllerComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IPerformanceOptimizationComponent:
			_o.Value.Value = (this.Value<IPerformanceOptimizationComponent>().HasValue ? this.Value<IPerformanceOptimizationComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISceneItemEventListenerComponent:
			_o.Value.Value = (this.Value<ISceneItemEventListenerComponent>().HasValue ? this.Value<ISceneItemEventListenerComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IDynamicSpawnMonsterPointComponent:
			_o.Value.Value = (this.Value<IDynamicSpawnMonsterPointComponent>().HasValue ? this.Value<IDynamicSpawnMonsterPointComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IDynamicSpawnMonsterComponent:
			_o.Value.Value = (this.Value<IDynamicSpawnMonsterComponent>().HasValue ? this.Value<IDynamicSpawnMonsterComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISunSpiritCollectComponent:
			_o.Value.Value = (this.Value<ISunSpiritCollectComponent>().HasValue ? this.Value<ISunSpiritCollectComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISunSpiritLauncherComponent:
			_o.Value.Value = (this.Value<ISunSpiritLauncherComponent>().HasValue ? this.Value<ISunSpiritLauncherComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISunSpiritGearComponent:
			_o.Value.Value = (this.Value<ISunSpiritGearComponent>().HasValue ? this.Value<ISunSpiritGearComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IMotorSlideComponent:
			_o.Value.Value = (this.Value<IMotorSlideComponent>().HasValue ? this.Value<IMotorSlideComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IProceduralVisualComponent:
			_o.Value.Value = (this.Value<IProceduralVisualComponent>().HasValue ? this.Value<IProceduralVisualComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IRoadNetworkNavigationComponent:
			_o.Value.Value = (this.Value<IRoadNetworkNavigationComponent>().HasValue ? this.Value<IRoadNetworkNavigationComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IFurnitureSlotComponent:
			_o.Value.Value = (this.Value<IFurnitureSlotComponent>().HasValue ? this.Value<IFurnitureSlotComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IVisionDisplayComponent:
			_o.Value.Value = (this.Value<IVisionDisplayComponent>().HasValue ? this.Value<IVisionDisplayComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ISystemModuleDataSyncComponent:
			_o.Value.Value = (this.Value<ISystemModuleDataSyncComponent>().HasValue ? this.Value<ISystemModuleDataSyncComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IExhibitComponent:
			_o.Value.Value = (this.Value<IExhibitComponent>().HasValue ? this.Value<IExhibitComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITimeScheduleComponent:
			_o.Value.Value = (this.Value<ITimeScheduleComponent>().HasValue ? this.Value<ITimeScheduleComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IProjectorComponent:
			_o.Value.Value = (this.Value<IProjectorComponent>().HasValue ? this.Value<IProjectorComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IProceduralMaterialComponent:
			_o.Value.Value = (this.Value<IProceduralMaterialComponent>().HasValue ? this.Value<IProceduralMaterialComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IGameplayDataPersistenceComponent:
			_o.Value.Value = (this.Value<IGameplayDataPersistenceComponent>().HasValue ? this.Value<IGameplayDataPersistenceComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IFlowerPollutionComponent:
			_o.Value.Value = (this.Value<IFlowerPollutionComponent>().HasValue ? this.Value<IFlowerPollutionComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IQuickHackComponent:
			_o.Value.Value = (this.Value<IQuickHackComponent>().HasValue ? this.Value<IQuickHackComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IDollGrabMachineComponent:
			_o.Value.Value = (this.Value<IDollGrabMachineComponent>().HasValue ? this.Value<IDollGrabMachineComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IDollGrabShowcaseComponent:
			_o.Value.Value = (this.Value<IDollGrabShowcaseComponent>().HasValue ? this.Value<IDollGrabShowcaseComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IWuWaGoComponent:
			_o.Value.Value = (this.Value<IWuWaGoComponent>().HasValue ? this.Value<IWuWaGoComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IDragActorPlayComponent:
			_o.Value.Value = (this.Value<IDragActorPlayComponent>().HasValue ? this.Value<IDragActorPlayComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IPathDrivenActorSpawnerComponent:
			_o.Value.Value = (this.Value<IPathDrivenActorSpawnerComponent>().HasValue ? this.Value<IPathDrivenActorSpawnerComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IElementalHolderComponent:
			_o.Value.Value = (this.Value<IElementalHolderComponent>().HasValue ? this.Value<IElementalHolderComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IElementalEffectComponent:
			_o.Value.Value = (this.Value<IElementalEffectComponent>().HasValue ? this.Value<IElementalEffectComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IElementalBoxFoundationComponent:
			_o.Value.Value = (this.Value<IElementalBoxFoundationComponent>().HasValue ? this.Value<IElementalBoxFoundationComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IElementalWellComponent:
			_o.Value.Value = (this.Value<IElementalWellComponent>().HasValue ? this.Value<IElementalWellComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IStreamingSourceTriggerPointComponent:
			_o.Value.Value = (this.Value<IStreamingSourceTriggerPointComponent>().HasValue ? this.Value<IStreamingSourceTriggerPointComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IGraph3dComponent:
			_o.Value.Value = (this.Value<IGraph3dComponent>().HasValue ? this.Value<IGraph3dComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IGraph3dEffectComponent:
			_o.Value.Value = (this.Value<IGraph3dEffectComponent>().HasValue ? this.Value<IGraph3dEffectComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.INoiseRemovalComponent:
			_o.Value.Value = (this.Value<INoiseRemovalComponent>().HasValue ? this.Value<INoiseRemovalComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.IFrequencyPaintComponent:
			_o.Value.Value = (this.Value<IFrequencyPaintComponent>().HasValue ? this.Value<IFrequencyPaintComponent>().Value.UnPack() : null);
			break;
		case IComponentBase_Union.ITurntableConnectorComponent:
			_o.Value.Value = (this.Value<ITurntableConnectorComponent>().HasValue ? this.Value<ITurntableConnectorComponent>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<TComponentData> Pack(FlatBufferBuilder builder, TComponentDataT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset keyOffset = ((_o.Key == null) ? default(StringOffset) : builder.CreateString(_o.Key));
		IComponentBase_Union value_type = ((_o.Value != null) ? _o.Value.Type : IComponentBase_Union.NONE);
		int valueOffset = ((_o.Value != null) ? IComponentBase_UnionUnion.Pack(builder, _o.Value) : 0);
		return CreateTComponentData(builder, keyOffset, value_type, valueOffset);
	}
}
