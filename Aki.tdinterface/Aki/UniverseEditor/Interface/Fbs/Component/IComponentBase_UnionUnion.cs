using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IComponentBase_UnionUnion
{
	public IComponentBase_Union Type { get; set; }

	public object Value { get; set; }

	public IComponentBase_UnionUnion()
	{
		Type = IComponentBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IComponentBaseT AsIComponentBase()
	{
		return As<IComponentBaseT>();
	}

	public static IComponentBase_UnionUnion FromIComponentBase(IComponentBaseT _icomponentbase)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IComponentBase,
			Value = _icomponentbase
		};
	}

	public IUnUseComponentT AsIUnUseComponent()
	{
		return As<IUnUseComponentT>();
	}

	public static IComponentBase_UnionUnion FromIUnUseComponent(IUnUseComponentT _iunusecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IUnUseComponent,
			Value = _iunusecomponent
		};
	}

	public IInteractiveComponentT AsIInteractiveComponent()
	{
		return As<IInteractiveComponentT>();
	}

	public static IComponentBase_UnionUnion FromIInteractiveComponent(IInteractiveComponentT _iinteractivecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IInteractiveComponent,
			Value = _iinteractivecomponent
		};
	}

	public ISwitcherComponentT AsISwitcherComponent()
	{
		return As<ISwitcherComponentT>();
	}

	public static IComponentBase_UnionUnion FromISwitcherComponent(ISwitcherComponentT _iswitchercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISwitcherComponent,
			Value = _iswitchercomponent
		};
	}

	public IRotatorComponentT AsIRotatorComponent()
	{
		return As<IRotatorComponentT>();
	}

	public static IComponentBase_UnionUnion FromIRotatorComponent(IRotatorComponentT _irotatorcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRotatorComponent,
			Value = _irotatorcomponent
		};
	}

	public IBehaviorFlowComponentT AsIBehaviorFlowComponent()
	{
		return As<IBehaviorFlowComponentT>();
	}

	public static IComponentBase_UnionUnion FromIBehaviorFlowComponent(IBehaviorFlowComponentT _ibehaviorflowcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IBehaviorFlowComponent,
			Value = _ibehaviorflowcomponent
		};
	}

	public IFlowComponentT AsIFlowComponent()
	{
		return As<IFlowComponentT>();
	}

	public static IComponentBase_UnionUnion FromIFlowComponent(IFlowComponentT _iflowcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IFlowComponent,
			Value = _iflowcomponent
		};
	}

	public ITriggerUe5ComponentT AsITriggerUe5Component()
	{
		return As<ITriggerUe5ComponentT>();
	}

	public static IComponentBase_UnionUnion FromITriggerUe5Component(ITriggerUe5ComponentT _itriggerue5component)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITriggerUe5Component,
			Value = _itriggerue5component
		};
	}

	public IMoveComponentT AsIMoveComponent()
	{
		return As<IMoveComponentT>();
	}

	public static IComponentBase_UnionUnion FromIMoveComponent(IMoveComponentT _imovecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IMoveComponent,
			Value = _imovecomponent
		};
	}

	public IActorStateComponentT AsIActorStateComponent()
	{
		return As<IActorStateComponentT>();
	}

	public static IComponentBase_UnionUnion FromIActorStateComponent(IActorStateComponentT _iactorstatecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IActorStateComponent,
			Value = _iactorstatecomponent
		};
	}

	public ICalculateComponentT AsICalculateComponent()
	{
		return As<ICalculateComponentT>();
	}

	public static IComponentBase_UnionUnion FromICalculateComponent(ICalculateComponentT _icalculatecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ICalculateComponent,
			Value = _icalculatecomponent
		};
	}

	public IRefreshGroupT AsIRefreshGroup()
	{
		return As<IRefreshGroupT>();
	}

	public static IComponentBase_UnionUnion FromIRefreshGroup(IRefreshGroupT _irefreshgroup)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRefreshGroup,
			Value = _irefreshgroup
		};
	}

	public IRefreshSingleComponentT AsIRefreshSingleComponent()
	{
		return As<IRefreshSingleComponentT>();
	}

	public static IComponentBase_UnionUnion FromIRefreshSingleComponent(IRefreshSingleComponentT _irefreshsinglecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRefreshSingleComponent,
			Value = _irefreshsinglecomponent
		};
	}

	public IRotatorComponent2T AsIRotatorComponent2()
	{
		return As<IRotatorComponent2T>();
	}

	public static IComponentBase_UnionUnion FromIRotatorComponent2(IRotatorComponent2T _irotatorcomponent2)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRotatorComponent2,
			Value = _irotatorcomponent2
		};
	}

	public ISphereFactoryComponentT AsISphereFactoryComponent()
	{
		return As<ISphereFactoryComponentT>();
	}

	public static IComponentBase_UnionUnion FromISphereFactoryComponent(ISphereFactoryComponentT _ispherefactorycomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISphereFactoryComponent,
			Value = _ispherefactorycomponent
		};
	}

	public ISpringComponentT AsISpringComponent()
	{
		return As<ISpringComponentT>();
	}

	public static IComponentBase_UnionUnion FromISpringComponent(ISpringComponentT _ispringcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISpringComponent,
			Value = _ispringcomponent
		};
	}

	public ITrampleUe5ComponentT AsITrampleUe5Component()
	{
		return As<ITrampleUe5ComponentT>();
	}

	public static IComponentBase_UnionUnion FromITrampleUe5Component(ITrampleUe5ComponentT _itrampleue5component)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITrampleUe5Component,
			Value = _itrampleue5component
		};
	}

	public IUndergroundComponentT AsIUndergroundComponent()
	{
		return As<IUndergroundComponentT>();
	}

	public static IComponentBase_UnionUnion FromIUndergroundComponent(IUndergroundComponentT _iundergroundcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IUndergroundComponent,
			Value = _iundergroundcomponent
		};
	}

	public IGrabComponentT AsIGrabComponent()
	{
		return As<IGrabComponentT>();
	}

	public static IComponentBase_UnionUnion FromIGrabComponent(IGrabComponentT _igrabcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IGrabComponent,
			Value = _igrabcomponent
		};
	}

	public IInteractComponentT AsIInteractComponent()
	{
		return As<IInteractComponentT>();
	}

	public static IComponentBase_UnionUnion FromIInteractComponent(IInteractComponentT _iinteractcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IInteractComponent,
			Value = _iinteractcomponent
		};
	}

	public IVarComponentT AsIVarComponent()
	{
		return As<IVarComponentT>();
	}

	public static IComponentBase_UnionUnion FromIVarComponent(IVarComponentT _ivarcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IVarComponent,
			Value = _ivarcomponent
		};
	}

	public IPatrolT AsIPatrol()
	{
		return As<IPatrolT>();
	}

	public static IComponentBase_UnionUnion FromIPatrol(IPatrolT _ipatrol)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IPatrol,
			Value = _ipatrol
		};
	}

	public IAiComponentT AsIAiComponent()
	{
		return As<IAiComponentT>();
	}

	public static IComponentBase_UnionUnion FromIAiComponent(IAiComponentT _iaicomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IAiComponent,
			Value = _iaicomponent
		};
	}

	public IAttributeComponentT AsIAttributeComponent()
	{
		return As<IAttributeComponentT>();
	}

	public static IComponentBase_UnionUnion FromIAttributeComponent(IAttributeComponentT _iattributecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IAttributeComponent,
			Value = _iattributecomponent
		};
	}

	public IEditCustomAoiComponentT AsIEditCustomAoiComponent()
	{
		return As<IEditCustomAoiComponentT>();
	}

	public static IComponentBase_UnionUnion FromIEditCustomAoiComponent(IEditCustomAoiComponentT _ieditcustomaoicomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IEditCustomAoiComponent,
			Value = _ieditcustomaoicomponent
		};
	}

	public IBaseInfoComponentT AsIBaseInfoComponent()
	{
		return As<IBaseInfoComponentT>();
	}

	public static IComponentBase_UnionUnion FromIBaseInfoComponent(IBaseInfoComponentT _ibaseinfocomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IBaseInfoComponent,
			Value = _ibaseinfocomponent
		};
	}

	public IRewardComponentT AsIRewardComponent()
	{
		return As<IRewardComponentT>();
	}

	public static IComponentBase_UnionUnion FromIRewardComponent(IRewardComponentT _irewardcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRewardComponent,
			Value = _irewardcomponent
		};
	}

	public IDynamicEntityRewardComponentT AsIDynamicEntityRewardComponent()
	{
		return As<IDynamicEntityRewardComponentT>();
	}

	public static IComponentBase_UnionUnion FromIDynamicEntityRewardComponent(IDynamicEntityRewardComponentT _idynamicentityrewardcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IDynamicEntityRewardComponent,
			Value = _idynamicentityrewardcomponent
		};
	}

	public IIndependentSystemRewardComponentT AsIIndependentSystemRewardComponent()
	{
		return As<IIndependentSystemRewardComponentT>();
	}

	public static IComponentBase_UnionUnion FromIIndependentSystemRewardComponent(IIndependentSystemRewardComponentT _iindependentsystemrewardcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IIndependentSystemRewardComponent,
			Value = _iindependentsystemrewardcomponent
		};
	}

	public IRefreshComponentT AsIRefreshComponent()
	{
		return As<IRefreshComponentT>();
	}

	public static IComponentBase_UnionUnion FromIRefreshComponent(IRefreshComponentT _irefreshcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRefreshComponent,
			Value = _irefreshcomponent
		};
	}

	public IRefreshGroupComponentT AsIRefreshGroupComponent()
	{
		return As<IRefreshGroupComponentT>();
	}

	public static IComponentBase_UnionUnion FromIRefreshGroupComponent(IRefreshGroupComponentT _irefreshgroupcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRefreshGroupComponent,
			Value = _irefreshgroupcomponent
		};
	}

	public IEntityBatchRefreshComponentT AsIEntityBatchRefreshComponent()
	{
		return As<IEntityBatchRefreshComponentT>();
	}

	public static IComponentBase_UnionUnion FromIEntityBatchRefreshComponent(IEntityBatchRefreshComponentT _ientitybatchrefreshcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IEntityBatchRefreshComponent,
			Value = _ientitybatchrefreshcomponent
		};
	}

	public ITreasureBoxComponentT AsITreasureBoxComponent()
	{
		return As<ITreasureBoxComponentT>();
	}

	public static IComponentBase_UnionUnion FromITreasureBoxComponent(ITreasureBoxComponentT _itreasureboxcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITreasureBoxComponent,
			Value = _itreasureboxcomponent
		};
	}

	public ITriggerComponentT AsITriggerComponent()
	{
		return As<ITriggerComponentT>();
	}

	public static IComponentBase_UnionUnion FromITriggerComponent(ITriggerComponentT _itriggercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITriggerComponent,
			Value = _itriggercomponent
		};
	}

	public IEntityStateComponentT AsIEntityStateComponent()
	{
		return As<IEntityStateComponentT>();
	}

	public static IComponentBase_UnionUnion FromIEntityStateComponent(IEntityStateComponentT _ientitystatecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IEntityStateComponent,
			Value = _ientitystatecomponent
		};
	}

	public ISceneItemAttributeComponentT AsISceneItemAttributeComponent()
	{
		return As<ISceneItemAttributeComponentT>();
	}

	public static IComponentBase_UnionUnion FromISceneItemAttributeComponent(ISceneItemAttributeComponentT _isceneitemattributecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISceneItemAttributeComponent,
			Value = _isceneitemattributecomponent
		};
	}

	public IEntityAudioComponentT AsIEntityAudioComponent()
	{
		return As<IEntityAudioComponentT>();
	}

	public static IComponentBase_UnionUnion FromIEntityAudioComponent(IEntityAudioComponentT _ientityaudiocomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IEntityAudioComponent,
			Value = _ientityaudiocomponent
		};
	}

	public IEntityStateAudioComponentT AsIEntityStateAudioComponent()
	{
		return As<IEntityStateAudioComponentT>();
	}

	public static IComponentBase_UnionUnion FromIEntityStateAudioComponent(IEntityStateAudioComponentT _ientitystateaudiocomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IEntityStateAudioComponent,
			Value = _ientitystateaudiocomponent
		};
	}

	public IEntityCustomAudioComponentT AsIEntityCustomAudioComponent()
	{
		return As<IEntityCustomAudioComponentT>();
	}

	public static IComponentBase_UnionUnion FromIEntityCustomAudioComponent(IEntityCustomAudioComponentT _ientitycustomaudiocomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IEntityCustomAudioComponent,
			Value = _ientitycustomaudiocomponent
		};
	}

	public ITrampleComponentT AsITrampleComponent()
	{
		return As<ITrampleComponentT>();
	}

	public static IComponentBase_UnionUnion FromITrampleComponent(ITrampleComponentT _itramplecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITrampleComponent,
			Value = _itramplecomponent
		};
	}

	public IEntityGroupComponentT AsIEntityGroupComponent()
	{
		return As<IEntityGroupComponentT>();
	}

	public static IComponentBase_UnionUnion FromIEntityGroupComponent(IEntityGroupComponentT _ientitygroupcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IEntityGroupComponent,
			Value = _ientitygroupcomponent
		};
	}

	public IHookLockPointT AsIHookLockPoint()
	{
		return As<IHookLockPointT>();
	}

	public static IComponentBase_UnionUnion FromIHookLockPoint(IHookLockPointT _ihooklockpoint)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IHookLockPoint,
			Value = _ihooklockpoint
		};
	}

	public IRoleMotionInteractComponentT AsIRoleMotionInteractComponent()
	{
		return As<IRoleMotionInteractComponentT>();
	}

	public static IComponentBase_UnionUnion FromIRoleMotionInteractComponent(IRoleMotionInteractComponentT _irolemotioninteractcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRoleMotionInteractComponent,
			Value = _irolemotioninteractcomponent
		};
	}

	public IHookFetchComponentT AsIHookFetchComponent()
	{
		return As<IHookFetchComponentT>();
	}

	public static IComponentBase_UnionUnion FromIHookFetchComponent(IHookFetchComponentT _ihookfetchcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IHookFetchComponent,
			Value = _ihookfetchcomponent
		};
	}

	public IItemFoundationT AsIItemFoundation()
	{
		return As<IItemFoundationT>();
	}

	public static IComponentBase_UnionUnion FromIItemFoundation(IItemFoundationT _iitemfoundation)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IItemFoundation,
			Value = _iitemfoundation
		};
	}

	public IResetEntitiesPosComponentT AsIResetEntitiesPosComponent()
	{
		return As<IResetEntitiesPosComponentT>();
	}

	public static IComponentBase_UnionUnion FromIResetEntitiesPosComponent(IResetEntitiesPosComponentT _iresetentitiesposcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IResetEntitiesPosComponent,
			Value = _iresetentitiesposcomponent
		};
	}

	public IResetSelfPosComponentT AsIResetSelfPosComponent()
	{
		return As<IResetSelfPosComponentT>();
	}

	public static IComponentBase_UnionUnion FromIResetSelfPosComponent(IResetSelfPosComponentT _iresetselfposcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IResetSelfPosComponent,
			Value = _iresetselfposcomponent
		};
	}

	public ICollectComponentT AsICollectComponent()
	{
		return As<ICollectComponentT>();
	}

	public static IComponentBase_UnionUnion FromICollectComponent(ICollectComponentT _icollectcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ICollectComponent,
			Value = _icollectcomponent
		};
	}

	public ITeleControl2T AsITeleControl2()
	{
		return As<ITeleControl2T>();
	}

	public static IComponentBase_UnionUnion FromITeleControl2(ITeleControl2T _itelecontrol2)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITeleControl2,
			Value = _itelecontrol2
		};
	}

	public IItemFoundation2T AsIItemFoundation2()
	{
		return As<IItemFoundation2T>();
	}

	public static IComponentBase_UnionUnion FromIItemFoundation2(IItemFoundation2T _iitemfoundation2)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IItemFoundation2,
			Value = _iitemfoundation2
		};
	}

	public IPullingFoundationT AsIPullingFoundation()
	{
		return As<IPullingFoundationT>();
	}

	public static IComponentBase_UnionUnion FromIPullingFoundation(IPullingFoundationT _ipullingfoundation)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IPullingFoundation,
			Value = _ipullingfoundation
		};
	}

	public ILevelPlayComponentT AsILevelPlayComponent()
	{
		return As<ILevelPlayComponentT>();
	}

	public static IComponentBase_UnionUnion FromILevelPlayComponent(ILevelPlayComponentT _ilevelplaycomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ILevelPlayComponent,
			Value = _ilevelplaycomponent
		};
	}

	public IDynamicLevelPlayComponentT AsIDynamicLevelPlayComponent()
	{
		return As<IDynamicLevelPlayComponentT>();
	}

	public static IComponentBase_UnionUnion FromIDynamicLevelPlayComponent(IDynamicLevelPlayComponentT _idynamiclevelplaycomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IDynamicLevelPlayComponent,
			Value = _idynamiclevelplaycomponent
		};
	}

	public IVisionComponentT AsIVisionComponent()
	{
		return As<IVisionComponentT>();
	}

	public static IComponentBase_UnionUnion FromIVisionComponent(IVisionComponentT _ivisioncomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IVisionComponent,
			Value = _ivisioncomponent
		};
	}

	public IVisionCaptureComponentT AsIVisionCaptureComponent()
	{
		return As<IVisionCaptureComponentT>();
	}

	public static IComponentBase_UnionUnion FromIVisionCaptureComponent(IVisionCaptureComponentT _ivisioncapturecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IVisionCaptureComponent,
			Value = _ivisioncapturecomponent
		};
	}

	public IAdsorbComponentT AsIAdsorbComponent()
	{
		return As<IAdsorbComponentT>();
	}

	public static IComponentBase_UnionUnion FromIAdsorbComponent(IAdsorbComponentT _iadsorbcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IAdsorbComponent,
			Value = _iadsorbcomponent
		};
	}

	public ITeleportComponentT AsITeleportComponent()
	{
		return As<ITeleportComponentT>();
	}

	public static IComponentBase_UnionUnion FromITeleportComponent(ITeleportComponentT _iteleportcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITeleportComponent,
			Value = _iteleportcomponent
		};
	}

	public ISpawnMonsterComponentT AsISpawnMonsterComponent()
	{
		return As<ISpawnMonsterComponentT>();
	}

	public static IComponentBase_UnionUnion FromISpawnMonsterComponent(ISpawnMonsterComponentT _ispawnmonstercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISpawnMonsterComponent,
			Value = _ispawnmonstercomponent
		};
	}

	public IHitComponentBaseT AsIHitComponentBase()
	{
		return As<IHitComponentBaseT>();
	}

	public static IComponentBase_UnionUnion FromIHitComponentBase(IHitComponentBaseT _ihitcomponentbase)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IHitComponentBase,
			Value = _ihitcomponentbase
		};
	}

	public IDestructibleItemT AsIDestructibleItem()
	{
		return As<IDestructibleItemT>();
	}

	public static IComponentBase_UnionUnion FromIDestructibleItem(IDestructibleItemT _idestructibleitem)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IDestructibleItem,
			Value = _idestructibleitem
		};
	}

	public ITargetGearComponentT AsITargetGearComponent()
	{
		return As<ITargetGearComponentT>();
	}

	public static IComponentBase_UnionUnion FromITargetGearComponent(ITargetGearComponentT _itargetgearcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITargetGearComponent,
			Value = _itargetgearcomponent
		};
	}

	public IProgressBarControlComponentT AsIProgressBarControlComponent()
	{
		return As<IProgressBarControlComponentT>();
	}

	public static IComponentBase_UnionUnion FromIProgressBarControlComponent(IProgressBarControlComponentT _iprogressbarcontrolcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IProgressBarControlComponent,
			Value = _iprogressbarcontrolcomponent
		};
	}

	public IHitComponentT AsIHitComponent()
	{
		return As<IHitComponentT>();
	}

	public static IComponentBase_UnionUnion FromIHitComponent(IHitComponentT _ihitcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IHitComponent,
			Value = _ihitcomponent
		};
	}

	public ITargetGearGroupComponentT AsITargetGearGroupComponent()
	{
		return As<ITargetGearGroupComponentT>();
	}

	public static IComponentBase_UnionUnion FromITargetGearGroupComponent(ITargetGearGroupComponentT _itargetgeargroupcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITargetGearGroupComponent,
			Value = _itargetgeargroupcomponent
		};
	}

	public INpcPerformComponentT AsINpcPerformComponent()
	{
		return As<INpcPerformComponentT>();
	}

	public static IComponentBase_UnionUnion FromINpcPerformComponent(INpcPerformComponentT _inpcperformcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.INpcPerformComponent,
			Value = _inpcperformcomponent
		};
	}

	public IInteractGearComponentT AsIInteractGearComponent()
	{
		return As<IInteractGearComponentT>();
	}

	public static IComponentBase_UnionUnion FromIInteractGearComponent(IInteractGearComponentT _iinteractgearcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IInteractGearComponent,
			Value = _iinteractgearcomponent
		};
	}

	public ILiftComponentT AsILiftComponent()
	{
		return As<ILiftComponentT>();
	}

	public static IComponentBase_UnionUnion FromILiftComponent(ILiftComponentT _iliftcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ILiftComponent,
			Value = _iliftcomponent
		};
	}

	public IConveyorBeltComponentT AsIConveyorBeltComponent()
	{
		return As<IConveyorBeltComponentT>();
	}

	public static IComponentBase_UnionUnion FromIConveyorBeltComponent(IConveyorBeltComponentT _iconveyorbeltcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IConveyorBeltComponent,
			Value = _iconveyorbeltcomponent
		};
	}

	public IFollowTrackComponentT AsIFollowTrackComponent()
	{
		return As<IFollowTrackComponentT>();
	}

	public static IComponentBase_UnionUnion FromIFollowTrackComponent(IFollowTrackComponentT _ifollowtrackcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IFollowTrackComponent,
			Value = _ifollowtrackcomponent
		};
	}

	public ISceneItemLifeCycleComponentT AsISceneItemLifeCycleComponent()
	{
		return As<ISceneItemLifeCycleComponentT>();
	}

	public static IComponentBase_UnionUnion FromISceneItemLifeCycleComponent(ISceneItemLifeCycleComponentT _isceneitemlifecyclecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISceneItemLifeCycleComponent,
			Value = _isceneitemlifecyclecomponent
		};
	}

	public IFightInteractComponentT AsIFightInteractComponent()
	{
		return As<IFightInteractComponentT>();
	}

	public static IComponentBase_UnionUnion FromIFightInteractComponent(IFightInteractComponentT _ifightinteractcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IFightInteractComponent,
			Value = _ifightinteractcomponent
		};
	}

	public IBubbleComponentT AsIBubbleComponent()
	{
		return As<IBubbleComponentT>();
	}

	public static IComponentBase_UnionUnion FromIBubbleComponent(IBubbleComponentT _ibubblecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IBubbleComponent,
			Value = _ibubblecomponent
		};
	}

	public INearbyTrackingComponentT AsINearbyTrackingComponent()
	{
		return As<INearbyTrackingComponentT>();
	}

	public static IComponentBase_UnionUnion FromINearbyTrackingComponent(INearbyTrackingComponentT _inearbytrackingcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.INearbyTrackingComponent,
			Value = _inearbytrackingcomponent
		};
	}

	public IEntityPackageComponentT AsIEntityPackageComponent()
	{
		return As<IEntityPackageComponentT>();
	}

	public static IComponentBase_UnionUnion FromIEntityPackageComponent(IEntityPackageComponentT _ientitypackagecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IEntityPackageComponent,
			Value = _ientitypackagecomponent
		};
	}

	public ISkyboxComponentT AsISkyboxComponent()
	{
		return As<ISkyboxComponentT>();
	}

	public static IComponentBase_UnionUnion FromISkyboxComponent(ISkyboxComponentT _iskyboxcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISkyboxComponent,
			Value = _iskyboxcomponent
		};
	}

	public IStateHintComponentT AsIStateHintComponent()
	{
		return As<IStateHintComponentT>();
	}

	public static IComponentBase_UnionUnion FromIStateHintComponent(IStateHintComponentT _istatehintcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IStateHintComponent,
			Value = _istatehintcomponent
		};
	}

	public IEntityVisibleComponentT AsIEntityVisibleComponent()
	{
		return As<IEntityVisibleComponentT>();
	}

	public static IComponentBase_UnionUnion FromIEntityVisibleComponent(IEntityVisibleComponentT _ientityvisiblecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IEntityVisibleComponent,
			Value = _ientityvisiblecomponent
		};
	}

	public ICombinedVisibleGroupComponentT AsICombinedVisibleGroupComponent()
	{
		return As<ICombinedVisibleGroupComponentT>();
	}

	public static IComponentBase_UnionUnion FromICombinedVisibleGroupComponent(ICombinedVisibleGroupComponentT _icombinedvisiblegroupcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ICombinedVisibleGroupComponent,
			Value = _icombinedvisiblegroupcomponent
		};
	}

	public IWeaponComponentT AsIWeaponComponent()
	{
		return As<IWeaponComponentT>();
	}

	public static IComponentBase_UnionUnion FromIWeaponComponent(IWeaponComponentT _iweaponcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IWeaponComponent,
			Value = _iweaponcomponent
		};
	}

	public IDungeonEntryComponentT AsIDungeonEntryComponent()
	{
		return As<IDungeonEntryComponentT>();
	}

	public static IComponentBase_UnionUnion FromIDungeonEntryComponent(IDungeonEntryComponentT _idungeonentrycomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IDungeonEntryComponent,
			Value = _idungeonentrycomponent
		};
	}

	public IResurrectionComponentT AsIResurrectionComponent()
	{
		return As<IResurrectionComponentT>();
	}

	public static IComponentBase_UnionUnion FromIResurrectionComponent(IResurrectionComponentT _iresurrectioncomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IResurrectionComponent,
			Value = _iresurrectioncomponent
		};
	}

	public IBuffProducerComponentT AsIBuffProducerComponent()
	{
		return As<IBuffProducerComponentT>();
	}

	public static IComponentBase_UnionUnion FromIBuffProducerComponent(IBuffProducerComponentT _ibuffproducercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IBuffProducerComponent,
			Value = _ibuffproducercomponent
		};
	}

	public IBuffConsumerComponentT AsIBuffConsumerComponent()
	{
		return As<IBuffConsumerComponentT>();
	}

	public static IComponentBase_UnionUnion FromIBuffConsumerComponent(IBuffConsumerComponentT _ibuffconsumercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IBuffConsumerComponent,
			Value = _ibuffconsumercomponent
		};
	}

	public IGuideLineCreatorComponentT AsIGuideLineCreatorComponent()
	{
		return As<IGuideLineCreatorComponentT>();
	}

	public static IComponentBase_UnionUnion FromIGuideLineCreatorComponent(IGuideLineCreatorComponentT _iguidelinecreatorcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IGuideLineCreatorComponent,
			Value = _iguidelinecreatorcomponent
		};
	}

	public IInteractAudioComponentT AsIInteractAudioComponent()
	{
		return As<IInteractAudioComponentT>();
	}

	public static IComponentBase_UnionUnion FromIInteractAudioComponent(IInteractAudioComponentT _iinteractaudiocomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IInteractAudioComponent,
			Value = _iinteractaudiocomponent
		};
	}

	public IDropComponentT AsIDropComponent()
	{
		return As<IDropComponentT>();
	}

	public static IComponentBase_UnionUnion FromIDropComponent(IDropComponentT _idropcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IDropComponent,
			Value = _idropcomponent
		};
	}

	public IVisionItemComponentT AsIVisionItemComponent()
	{
		return As<IVisionItemComponentT>();
	}

	public static IComponentBase_UnionUnion FromIVisionItemComponent(IVisionItemComponentT _ivisionitemcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IVisionItemComponent,
			Value = _ivisionitemcomponent
		};
	}

	public IAdviseItemComponentT AsIAdviseItemComponent()
	{
		return As<IAdviseItemComponentT>();
	}

	public static IComponentBase_UnionUnion FromIAdviseItemComponent(IAdviseItemComponentT _iadviseitemcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IAdviseItemComponent,
			Value = _iadviseitemcomponent
		};
	}

	public IMonsterComponentT AsIMonsterComponent()
	{
		return As<IMonsterComponentT>();
	}

	public static IComponentBase_UnionUnion FromIMonsterComponent(IMonsterComponentT _imonstercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IMonsterComponent,
			Value = _imonstercomponent
		};
	}

	public ICombatComponentT AsICombatComponent()
	{
		return As<ICombatComponentT>();
	}

	public static IComponentBase_UnionUnion FromICombatComponent(ICombatComponentT _icombatcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ICombatComponent,
			Value = _icombatcomponent
		};
	}

	public IEntityListComponentT AsIEntityListComponent()
	{
		return As<IEntityListComponentT>();
	}

	public static IComponentBase_UnionUnion FromIEntityListComponent(IEntityListComponentT _ientitylistcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IEntityListComponent,
			Value = _ientitylistcomponent
		};
	}

	public IAnimalComponentT AsIAnimalComponent()
	{
		return As<IAnimalComponentT>();
	}

	public static IComponentBase_UnionUnion FromIAnimalComponent(IAnimalComponentT _ianimalcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IAnimalComponent,
			Value = _ianimalcomponent
		};
	}

	public ISceneItemMovementComponentT AsISceneItemMovementComponent()
	{
		return As<ISceneItemMovementComponentT>();
	}

	public static IComponentBase_UnionUnion FromISceneItemMovementComponent(ISceneItemMovementComponentT _isceneitemmovementcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISceneItemMovementComponent,
			Value = _isceneitemmovementcomponent
		};
	}

	public IRangeComponentT AsIRangeComponent()
	{
		return As<IRangeComponentT>();
	}

	public static IComponentBase_UnionUnion FromIRangeComponent(IRangeComponentT _irangecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRangeComponent,
			Value = _irangecomponent
		};
	}

	public IExtraRangeComponentT AsIExtraRangeComponent()
	{
		return As<IExtraRangeComponentT>();
	}

	public static IComponentBase_UnionUnion FromIExtraRangeComponent(IExtraRangeComponentT _iextrarangecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IExtraRangeComponent,
			Value = _iextrarangecomponent
		};
	}

	public ITimelineTrackControlComponentT AsITimelineTrackControlComponent()
	{
		return As<ITimelineTrackControlComponentT>();
	}

	public static IComponentBase_UnionUnion FromITimelineTrackControlComponent(ITimelineTrackControlComponentT _itimelinetrackcontrolcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITimelineTrackControlComponent,
			Value = _itimelinetrackcontrolcomponent
		};
	}

	public ISplineComponentT AsISplineComponent()
	{
		return As<ISplineComponentT>();
	}

	public static IComponentBase_UnionUnion FromISplineComponent(ISplineComponentT _isplinecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISplineComponent,
			Value = _isplinecomponent
		};
	}

	public IAirWallSpawnerComponentT AsIAirWallSpawnerComponent()
	{
		return As<IAirWallSpawnerComponentT>();
	}

	public static IComponentBase_UnionUnion FromIAirWallSpawnerComponent(IAirWallSpawnerComponentT _iairwallspawnercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IAirWallSpawnerComponent,
			Value = _iairwallspawnercomponent
		};
	}

	public ISceneActorRefComponentT AsISceneActorRefComponent()
	{
		return As<ISceneActorRefComponentT>();
	}

	public static IComponentBase_UnionUnion FromISceneActorRefComponent(ISceneActorRefComponentT _isceneactorrefcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISceneActorRefComponent,
			Value = _isceneactorrefcomponent
		};
	}

	public ISceneBulletComponentT AsISceneBulletComponent()
	{
		return As<ISceneBulletComponentT>();
	}

	public static IComponentBase_UnionUnion FromISceneBulletComponent(ISceneBulletComponentT _iscenebulletcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISceneBulletComponent,
			Value = _iscenebulletcomponent
		};
	}

	public ITurntableControlComponentT AsITurntableControlComponent()
	{
		return As<ITurntableControlComponentT>();
	}

	public static IComponentBase_UnionUnion FromITurntableControlComponent(ITurntableControlComponentT _iturntablecontrolcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITurntableControlComponent,
			Value = _iturntablecontrolcomponent
		};
	}

	public IConditionListenerComponentT AsIConditionListenerComponent()
	{
		return As<IConditionListenerComponentT>();
	}

	public static IComponentBase_UnionUnion FromIConditionListenerComponent(IConditionListenerComponentT _iconditionlistenercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IConditionListenerComponent,
			Value = _iconditionlistenercomponent
		};
	}

	public IAttachTargetComponentT AsIAttachTargetComponent()
	{
		return As<IAttachTargetComponentT>();
	}

	public static IComponentBase_UnionUnion FromIAttachTargetComponent(IAttachTargetComponentT _iattachtargetcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IAttachTargetComponent,
			Value = _iattachtargetcomponent
		};
	}

	public IReboundComponentT AsIReboundComponent()
	{
		return As<IReboundComponentT>();
	}

	public static IComponentBase_UnionUnion FromIReboundComponent(IReboundComponentT _ireboundcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IReboundComponent,
			Value = _ireboundcomponent
		};
	}

	public IJigsawItemT AsIJigsawItem()
	{
		return As<IJigsawItemT>();
	}

	public static IComponentBase_UnionUnion FromIJigsawItem(IJigsawItemT _ijigsawitem)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IJigsawItem,
			Value = _ijigsawitem
		};
	}

	public IJigsawFoundationT AsIJigsawFoundation()
	{
		return As<IJigsawFoundationT>();
	}

	public static IComponentBase_UnionUnion FromIJigsawFoundation(IJigsawFoundationT _ijigsawfoundation)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IJigsawFoundation,
			Value = _ijigsawfoundation
		};
	}

	public ILevelAIComponentT AsILevelAIComponent()
	{
		return As<ILevelAIComponentT>();
	}

	public static IComponentBase_UnionUnion FromILevelAIComponent(ILevelAIComponentT _ilevelaicomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ILevelAIComponent,
			Value = _ilevelaicomponent
		};
	}

	public ILevitateMagnetComponentT AsILevitateMagnetComponent()
	{
		return As<ILevitateMagnetComponentT>();
	}

	public static IComponentBase_UnionUnion FromILevitateMagnetComponent(ILevitateMagnetComponentT _ilevitatemagnetcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ILevitateMagnetComponent,
			Value = _ilevitatemagnetcomponent
		};
	}

	public IPhotoTargetComponentT AsIPhotoTargetComponent()
	{
		return As<IPhotoTargetComponentT>();
	}

	public static IComponentBase_UnionUnion FromIPhotoTargetComponent(IPhotoTargetComponentT _iphototargetcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IPhotoTargetComponent,
			Value = _iphototargetcomponent
		};
	}

	public IAiAlertNotifyComponentT AsIAiAlertNotifyComponent()
	{
		return As<IAiAlertNotifyComponentT>();
	}

	public static IComponentBase_UnionUnion FromIAiAlertNotifyComponent(IAiAlertNotifyComponentT _iaialertnotifycomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IAiAlertNotifyComponent,
			Value = _iaialertnotifycomponent
		};
	}

	public IMonsterGachaItemComponentT AsIMonsterGachaItemComponent()
	{
		return As<IMonsterGachaItemComponentT>();
	}

	public static IComponentBase_UnionUnion FromIMonsterGachaItemComponent(IMonsterGachaItemComponentT _imonstergachaitemcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IMonsterGachaItemComponent,
			Value = _imonstergachaitemcomponent
		};
	}

	public IMonsterGachaBaseComponentT AsIMonsterGachaBaseComponent()
	{
		return As<IMonsterGachaBaseComponentT>();
	}

	public static IComponentBase_UnionUnion FromIMonsterGachaBaseComponent(IMonsterGachaBaseComponentT _imonstergachabasecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IMonsterGachaBaseComponent,
			Value = _imonstergachabasecomponent
		};
	}

	public IDynamicTeleportComponentT AsIDynamicTeleportComponent()
	{
		return As<IDynamicTeleportComponentT>();
	}

	public static IComponentBase_UnionUnion FromIDynamicTeleportComponent(IDynamicTeleportComponentT _idynamicteleportcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IDynamicTeleportComponent,
			Value = _idynamicteleportcomponent
		};
	}

	public IExploreSkillInteractComponentT AsIExploreSkillInteractComponent()
	{
		return As<IExploreSkillInteractComponentT>();
	}

	public static IComponentBase_UnionUnion FromIExploreSkillInteractComponent(IExploreSkillInteractComponentT _iexploreskillinteractcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IExploreSkillInteractComponent,
			Value = _iexploreskillinteractcomponent
		};
	}

	public IExploreSkillInteractGroupComponentT AsIExploreSkillInteractGroupComponent()
	{
		return As<IExploreSkillInteractGroupComponentT>();
	}

	public static IComponentBase_UnionUnion FromIExploreSkillInteractGroupComponent(IExploreSkillInteractGroupComponentT _iexploreskillinteractgroupcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IExploreSkillInteractGroupComponent,
			Value = _iexploreskillinteractgroupcomponent
		};
	}

	public IFanComponentT AsIFanComponent()
	{
		return As<IFanComponentT>();
	}

	public static IComponentBase_UnionUnion FromIFanComponent(IFanComponentT _ifancomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IFanComponent,
			Value = _ifancomponent
		};
	}

	public IPasserbyNpcSpawnComponentT AsIPasserbyNpcSpawnComponent()
	{
		return As<IPasserbyNpcSpawnComponentT>();
	}

	public static IComponentBase_UnionUnion FromIPasserbyNpcSpawnComponent(IPasserbyNpcSpawnComponentT _ipasserbynpcspawncomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IPasserbyNpcSpawnComponent,
			Value = _ipasserbynpcspawncomponent
		};
	}

	public IModelComponentT AsIModelComponent()
	{
		return As<IModelComponentT>();
	}

	public static IComponentBase_UnionUnion FromIModelComponent(IModelComponentT _imodelcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IModelComponent,
			Value = _imodelcomponent
		};
	}

	public IEntityBundleComponentT AsIEntityBundleComponent()
	{
		return As<IEntityBundleComponentT>();
	}

	public static IComponentBase_UnionUnion FromIEntityBundleComponent(IEntityBundleComponentT _ientitybundlecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IEntityBundleComponent,
			Value = _ientitybundlecomponent
		};
	}

	public IBeamCastComponentT AsIBeamCastComponent()
	{
		return As<IBeamCastComponentT>();
	}

	public static IComponentBase_UnionUnion FromIBeamCastComponent(IBeamCastComponentT _ibeamcastcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IBeamCastComponent,
			Value = _ibeamcastcomponent
		};
	}

	public IBeamReceiveComponentT AsIBeamReceiveComponent()
	{
		return As<IBeamReceiveComponentT>();
	}

	public static IComponentBase_UnionUnion FromIBeamReceiveComponent(IBeamReceiveComponentT _ibeamreceivecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IBeamReceiveComponent,
			Value = _ibeamreceivecomponent
		};
	}

	public ITimeStopComponentT AsITimeStopComponent()
	{
		return As<ITimeStopComponentT>();
	}

	public static IComponentBase_UnionUnion FromITimeStopComponent(ITimeStopComponentT _itimestopcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITimeStopComponent,
			Value = _itimestopcomponent
		};
	}

	public IPortalComponentT AsIPortalComponent()
	{
		return As<IPortalComponentT>();
	}

	public static IComponentBase_UnionUnion FromIPortalComponent(IPortalComponentT _iportalcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IPortalComponent,
			Value = _iportalcomponent
		};
	}

	public IDynamicPortalCreatorComponentT AsIDynamicPortalCreatorComponent()
	{
		return As<IDynamicPortalCreatorComponentT>();
	}

	public static IComponentBase_UnionUnion FromIDynamicPortalCreatorComponent(IDynamicPortalCreatorComponentT _idynamicportalcreatorcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IDynamicPortalCreatorComponent,
			Value = _idynamicportalcreatorcomponent
		};
	}

	public INoRenderPortalComponentT AsINoRenderPortalComponent()
	{
		return As<INoRenderPortalComponentT>();
	}

	public static IComponentBase_UnionUnion FromINoRenderPortalComponent(INoRenderPortalComponentT _inorenderportalcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.INoRenderPortalComponent,
			Value = _inorenderportalcomponent
		};
	}

	public IEffectAreaComponentT AsIEffectAreaComponent()
	{
		return As<IEffectAreaComponentT>();
	}

	public static IComponentBase_UnionUnion FromIEffectAreaComponent(IEffectAreaComponentT _ieffectareacomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IEffectAreaComponent,
			Value = _ieffectareacomponent
		};
	}

	public IPhysicsConstraintComponentT AsIPhysicsConstraintComponent()
	{
		return As<IPhysicsConstraintComponentT>();
	}

	public static IComponentBase_UnionUnion FromIPhysicsConstraintComponent(IPhysicsConstraintComponentT _iphysicsconstraintcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IPhysicsConstraintComponent,
			Value = _iphysicsconstraintcomponent
		};
	}

	public IFollowDecorationComponentT AsIFollowDecorationComponent()
	{
		return As<IFollowDecorationComponentT>();
	}

	public static IComponentBase_UnionUnion FromIFollowDecorationComponent(IFollowDecorationComponentT _ifollowdecorationcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IFollowDecorationComponent,
			Value = _ifollowdecorationcomponent
		};
	}

	public IFollowShooterComponentT AsIFollowShooterComponent()
	{
		return As<IFollowShooterComponentT>();
	}

	public static IComponentBase_UnionUnion FromIFollowShooterComponent(IFollowShooterComponentT _ifollowshootercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IFollowShooterComponent,
			Value = _ifollowshootercomponent
		};
	}

	public IConnectorComponentT AsIConnectorComponent()
	{
		return As<IConnectorComponentT>();
	}

	public static IComponentBase_UnionUnion FromIConnectorComponent(IConnectorComponentT _iconnectorcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IConnectorComponent,
			Value = _iconnectorcomponent
		};
	}

	public ISceneTextComponentT AsISceneTextComponent()
	{
		return As<ISceneTextComponentT>();
	}

	public static IComponentBase_UnionUnion FromISceneTextComponent(ISceneTextComponentT _iscenetextcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISceneTextComponent,
			Value = _iscenetextcomponent
		};
	}

	public INavMeshComponentT AsINavMeshComponent()
	{
		return As<INavMeshComponentT>();
	}

	public static IComponentBase_UnionUnion FromINavMeshComponent(INavMeshComponentT _inavmeshcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.INavMeshComponent,
			Value = _inavmeshcomponent
		};
	}

	public IDynamicLevelPlayRandomPointComponentT AsIDynamicLevelPlayRandomPointComponent()
	{
		return As<IDynamicLevelPlayRandomPointComponentT>();
	}

	public static IComponentBase_UnionUnion FromIDynamicLevelPlayRandomPointComponent(IDynamicLevelPlayRandomPointComponentT _idynamiclevelplayrandompointcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IDynamicLevelPlayRandomPointComponent,
			Value = _idynamiclevelplayrandompointcomponent
		};
	}

	public ICharacterConnectorComponentT AsICharacterConnectorComponent()
	{
		return As<ICharacterConnectorComponentT>();
	}

	public static IComponentBase_UnionUnion FromICharacterConnectorComponent(ICharacterConnectorComponentT _icharacterconnectorcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ICharacterConnectorComponent,
			Value = _icharacterconnectorcomponent
		};
	}

	public IAiGearStrategyComponentT AsIAiGearStrategyComponent()
	{
		return As<IAiGearStrategyComponentT>();
	}

	public static IComponentBase_UnionUnion FromIAiGearStrategyComponent(IAiGearStrategyComponentT _iaigearstrategycomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IAiGearStrategyComponent,
			Value = _iaigearstrategycomponent
		};
	}

	public IPickInteractComponentT AsIPickInteractComponent()
	{
		return As<IPickInteractComponentT>();
	}

	public static IComponentBase_UnionUnion FromIPickInteractComponent(IPickInteractComponentT _ipickinteractcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IPickInteractComponent,
			Value = _ipickinteractcomponent
		};
	}

	public IChessmanComponentT AsIChessmanComponent()
	{
		return As<IChessmanComponentT>();
	}

	public static IComponentBase_UnionUnion FromIChessmanComponent(IChessmanComponentT _ichessmancomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IChessmanComponent,
			Value = _ichessmancomponent
		};
	}

	public IClientTriggerComponentT AsIClientTriggerComponent()
	{
		return As<IClientTriggerComponentT>();
	}

	public static IComponentBase_UnionUnion FromIClientTriggerComponent(IClientTriggerComponentT _iclienttriggercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IClientTriggerComponent,
			Value = _iclienttriggercomponent
		};
	}

	public ILocationSafetyComponentT AsILocationSafetyComponent()
	{
		return As<ILocationSafetyComponentT>();
	}

	public static IComponentBase_UnionUnion FromILocationSafetyComponent(ILocationSafetyComponentT _ilocationsafetycomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ILocationSafetyComponent,
			Value = _ilocationsafetycomponent
		};
	}

	public IBatchBulletCasterComponentT AsIBatchBulletCasterComponent()
	{
		return As<IBatchBulletCasterComponentT>();
	}

	public static IComponentBase_UnionUnion FromIBatchBulletCasterComponent(IBatchBulletCasterComponentT _ibatchbulletcastercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IBatchBulletCasterComponent,
			Value = _ibatchbulletcastercomponent
		};
	}

	public IVehicleComponentT AsIVehicleComponent()
	{
		return As<IVehicleComponentT>();
	}

	public static IComponentBase_UnionUnion FromIVehicleComponent(IVehicleComponentT _ivehiclecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IVehicleComponent,
			Value = _ivehiclecomponent
		};
	}

	public IEnrichmentAreaComponentT AsIEnrichmentAreaComponent()
	{
		return As<IEnrichmentAreaComponentT>();
	}

	public static IComponentBase_UnionUnion FromIEnrichmentAreaComponent(IEnrichmentAreaComponentT _ienrichmentareacomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IEnrichmentAreaComponent,
			Value = _ienrichmentareacomponent
		};
	}

	public IMonitorComponentT AsIMonitorComponent()
	{
		return As<IMonitorComponentT>();
	}

	public static IComponentBase_UnionUnion FromIMonitorComponent(IMonitorComponentT _imonitorcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IMonitorComponent,
			Value = _imonitorcomponent
		};
	}

	public IGroupAiComponentT AsIGroupAiComponent()
	{
		return As<IGroupAiComponentT>();
	}

	public static IComponentBase_UnionUnion FromIGroupAiComponent(IGroupAiComponentT _igroupaicomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IGroupAiComponent,
			Value = _igroupaicomponent
		};
	}

	public IInhalationAbilityComponentT AsIInhalationAbilityComponent()
	{
		return As<IInhalationAbilityComponentT>();
	}

	public static IComponentBase_UnionUnion FromIInhalationAbilityComponent(IInhalationAbilityComponentT _iinhalationabilitycomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IInhalationAbilityComponent,
			Value = _iinhalationabilitycomponent
		};
	}

	public IInhaledItemComponentT AsIInhaledItemComponent()
	{
		return As<IInhaledItemComponentT>();
	}

	public static IComponentBase_UnionUnion FromIInhaledItemComponent(IInhaledItemComponentT _iinhaleditemcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IInhaledItemComponent,
			Value = _iinhaleditemcomponent
		};
	}

	public IAirPassageComponentT AsIAirPassageComponent()
	{
		return As<IAirPassageComponentT>();
	}

	public static IComponentBase_UnionUnion FromIAirPassageComponent(IAirPassageComponentT _iairpassagecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IAirPassageComponent,
			Value = _iairpassagecomponent
		};
	}

	public IRenderSpecifiedRangeComponentT AsIRenderSpecifiedRangeComponent()
	{
		return As<IRenderSpecifiedRangeComponentT>();
	}

	public static IComponentBase_UnionUnion FromIRenderSpecifiedRangeComponent(IRenderSpecifiedRangeComponentT _irenderspecifiedrangecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRenderSpecifiedRangeComponent,
			Value = _irenderspecifiedrangecomponent
		};
	}

	public ILevelPrefabPerformComponentT AsILevelPrefabPerformComponent()
	{
		return As<ILevelPrefabPerformComponentT>();
	}

	public static IComponentBase_UnionUnion FromILevelPrefabPerformComponent(ILevelPrefabPerformComponentT _ilevelprefabperformcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ILevelPrefabPerformComponent,
			Value = _ilevelprefabperformcomponent
		};
	}

	public ISceneItemAiComponentT AsISceneItemAiComponent()
	{
		return As<ISceneItemAiComponentT>();
	}

	public static IComponentBase_UnionUnion FromISceneItemAiComponent(ISceneItemAiComponentT _isceneitemaicomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISceneItemAiComponent,
			Value = _isceneitemaicomponent
		};
	}

	public IGravityFlipComponentT AsIGravityFlipComponent()
	{
		return As<IGravityFlipComponentT>();
	}

	public static IComponentBase_UnionUnion FromIGravityFlipComponent(IGravityFlipComponentT _igravityflipcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IGravityFlipComponent,
			Value = _igravityflipcomponent
		};
	}

	public ILevelSequenceFrameEventComponentT AsILevelSequenceFrameEventComponent()
	{
		return As<ILevelSequenceFrameEventComponentT>();
	}

	public static IComponentBase_UnionUnion FromILevelSequenceFrameEventComponent(ILevelSequenceFrameEventComponentT _ilevelsequenceframeeventcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ILevelSequenceFrameEventComponent,
			Value = _ilevelsequenceframeeventcomponent
		};
	}

	public ILevelQteComponentT AsILevelQteComponent()
	{
		return As<ILevelQteComponentT>();
	}

	public static IComponentBase_UnionUnion FromILevelQteComponent(ILevelQteComponentT _ilevelqtecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ILevelQteComponent,
			Value = _ilevelqtecomponent
		};
	}

	public IWalkingPatternComponentT AsIWalkingPatternComponent()
	{
		return As<IWalkingPatternComponentT>();
	}

	public static IComponentBase_UnionUnion FromIWalkingPatternComponent(IWalkingPatternComponentT _iwalkingpatterncomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IWalkingPatternComponent,
			Value = _iwalkingpatterncomponent
		};
	}

	public ILifePointCenterComponentT AsILifePointCenterComponent()
	{
		return As<ILifePointCenterComponentT>();
	}

	public static IComponentBase_UnionUnion FromILifePointCenterComponent(ILifePointCenterComponentT _ilifepointcentercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ILifePointCenterComponent,
			Value = _ilifepointcentercomponent
		};
	}

	public IHackManagementComponentT AsIHackManagementComponent()
	{
		return As<IHackManagementComponentT>();
	}

	public static IComponentBase_UnionUnion FromIHackManagementComponent(IHackManagementComponentT _ihackmanagementcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IHackManagementComponent,
			Value = _ihackmanagementcomponent
		};
	}

	public IClientConditionListenerComponentT AsIClientConditionListenerComponent()
	{
		return As<IClientConditionListenerComponentT>();
	}

	public static IComponentBase_UnionUnion FromIClientConditionListenerComponent(IClientConditionListenerComponentT _iclientconditionlistenercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IClientConditionListenerComponent,
			Value = _iclientconditionlistenercomponent
		};
	}

	public ITemplateEntitySpawnerComponentT AsITemplateEntitySpawnerComponent()
	{
		return As<ITemplateEntitySpawnerComponentT>();
	}

	public static IComponentBase_UnionUnion FromITemplateEntitySpawnerComponent(ITemplateEntitySpawnerComponentT _itemplateentityspawnercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITemplateEntitySpawnerComponent,
			Value = _itemplateentityspawnercomponent
		};
	}

	public IWindSourceComponentT AsIWindSourceComponent()
	{
		return As<IWindSourceComponentT>();
	}

	public static IComponentBase_UnionUnion FromIWindSourceComponent(IWindSourceComponentT _iwindsourcecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IWindSourceComponent,
			Value = _iwindsourcecomponent
		};
	}

	public ISlideRailComponentT AsISlideRailComponent()
	{
		return As<ISlideRailComponentT>();
	}

	public static IComponentBase_UnionUnion FromISlideRailComponent(ISlideRailComponentT _isliderailcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISlideRailComponent,
			Value = _isliderailcomponent
		};
	}

	public ISlidePerformComponentT AsISlidePerformComponent()
	{
		return As<ISlidePerformComponentT>();
	}

	public static IComponentBase_UnionUnion FromISlidePerformComponent(ISlidePerformComponentT _islideperformcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISlidePerformComponent,
			Value = _islideperformcomponent
		};
	}

	public IRollBlockComponentT AsIRollBlockComponent()
	{
		return As<IRollBlockComponentT>();
	}

	public static IComponentBase_UnionUnion FromIRollBlockComponent(IRollBlockComponentT _irollblockcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRollBlockComponent,
			Value = _irollblockcomponent
		};
	}

	public IRollBlockFloorComponentT AsIRollBlockFloorComponent()
	{
		return As<IRollBlockFloorComponentT>();
	}

	public static IComponentBase_UnionUnion FromIRollBlockFloorComponent(IRollBlockFloorComponentT _irollblockfloorcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRollBlockFloorComponent,
			Value = _irollblockfloorcomponent
		};
	}

	public IRollBlockItemComponentT AsIRollBlockItemComponent()
	{
		return As<IRollBlockItemComponentT>();
	}

	public static IComponentBase_UnionUnion FromIRollBlockItemComponent(IRollBlockItemComponentT _irollblockitemcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRollBlockItemComponent,
			Value = _irollblockitemcomponent
		};
	}

	public ICurveControlComponentT AsICurveControlComponent()
	{
		return As<ICurveControlComponentT>();
	}

	public static IComponentBase_UnionUnion FromICurveControlComponent(ICurveControlComponentT _icurvecontrolcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ICurveControlComponent,
			Value = _icurvecontrolcomponent
		};
	}

	public ISimpleCombatComponentT AsISimpleCombatComponent()
	{
		return As<ISimpleCombatComponentT>();
	}

	public static IComponentBase_UnionUnion FromISimpleCombatComponent(ISimpleCombatComponentT _isimplecombatcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISimpleCombatComponent,
			Value = _isimplecombatcomponent
		};
	}

	public IGridObjectComponentT AsIGridObjectComponent()
	{
		return As<IGridObjectComponentT>();
	}

	public static IComponentBase_UnionUnion FromIGridObjectComponent(IGridObjectComponentT _igridobjectcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IGridObjectComponent,
			Value = _igridobjectcomponent
		};
	}

	public IGodKingFrequencyControllerComponentT AsIGodKingFrequencyControllerComponent()
	{
		return As<IGodKingFrequencyControllerComponentT>();
	}

	public static IComponentBase_UnionUnion FromIGodKingFrequencyControllerComponent(IGodKingFrequencyControllerComponentT _igodkingfrequencycontrollercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IGodKingFrequencyControllerComponent,
			Value = _igodkingfrequencycontrollercomponent
		};
	}

	public IPerformanceOptimizationComponentT AsIPerformanceOptimizationComponent()
	{
		return As<IPerformanceOptimizationComponentT>();
	}

	public static IComponentBase_UnionUnion FromIPerformanceOptimizationComponent(IPerformanceOptimizationComponentT _iperformanceoptimizationcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IPerformanceOptimizationComponent,
			Value = _iperformanceoptimizationcomponent
		};
	}

	public ISceneItemEventListenerComponentT AsISceneItemEventListenerComponent()
	{
		return As<ISceneItemEventListenerComponentT>();
	}

	public static IComponentBase_UnionUnion FromISceneItemEventListenerComponent(ISceneItemEventListenerComponentT _isceneitemeventlistenercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISceneItemEventListenerComponent,
			Value = _isceneitemeventlistenercomponent
		};
	}

	public IDynamicSpawnMonsterPointComponentT AsIDynamicSpawnMonsterPointComponent()
	{
		return As<IDynamicSpawnMonsterPointComponentT>();
	}

	public static IComponentBase_UnionUnion FromIDynamicSpawnMonsterPointComponent(IDynamicSpawnMonsterPointComponentT _idynamicspawnmonsterpointcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IDynamicSpawnMonsterPointComponent,
			Value = _idynamicspawnmonsterpointcomponent
		};
	}

	public IDynamicSpawnMonsterComponentT AsIDynamicSpawnMonsterComponent()
	{
		return As<IDynamicSpawnMonsterComponentT>();
	}

	public static IComponentBase_UnionUnion FromIDynamicSpawnMonsterComponent(IDynamicSpawnMonsterComponentT _idynamicspawnmonstercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IDynamicSpawnMonsterComponent,
			Value = _idynamicspawnmonstercomponent
		};
	}

	public ISunSpiritCollectComponentT AsISunSpiritCollectComponent()
	{
		return As<ISunSpiritCollectComponentT>();
	}

	public static IComponentBase_UnionUnion FromISunSpiritCollectComponent(ISunSpiritCollectComponentT _isunspiritcollectcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISunSpiritCollectComponent,
			Value = _isunspiritcollectcomponent
		};
	}

	public ISunSpiritLauncherComponentT AsISunSpiritLauncherComponent()
	{
		return As<ISunSpiritLauncherComponentT>();
	}

	public static IComponentBase_UnionUnion FromISunSpiritLauncherComponent(ISunSpiritLauncherComponentT _isunspiritlaunchercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISunSpiritLauncherComponent,
			Value = _isunspiritlaunchercomponent
		};
	}

	public ISunSpiritGearComponentT AsISunSpiritGearComponent()
	{
		return As<ISunSpiritGearComponentT>();
	}

	public static IComponentBase_UnionUnion FromISunSpiritGearComponent(ISunSpiritGearComponentT _isunspiritgearcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISunSpiritGearComponent,
			Value = _isunspiritgearcomponent
		};
	}

	public IMotorSlideComponentT AsIMotorSlideComponent()
	{
		return As<IMotorSlideComponentT>();
	}

	public static IComponentBase_UnionUnion FromIMotorSlideComponent(IMotorSlideComponentT _imotorslidecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IMotorSlideComponent,
			Value = _imotorslidecomponent
		};
	}

	public IProceduralVisualComponentT AsIProceduralVisualComponent()
	{
		return As<IProceduralVisualComponentT>();
	}

	public static IComponentBase_UnionUnion FromIProceduralVisualComponent(IProceduralVisualComponentT _iproceduralvisualcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IProceduralVisualComponent,
			Value = _iproceduralvisualcomponent
		};
	}

	public IRoadNetworkNavigationComponentT AsIRoadNetworkNavigationComponent()
	{
		return As<IRoadNetworkNavigationComponentT>();
	}

	public static IComponentBase_UnionUnion FromIRoadNetworkNavigationComponent(IRoadNetworkNavigationComponentT _iroadnetworknavigationcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IRoadNetworkNavigationComponent,
			Value = _iroadnetworknavigationcomponent
		};
	}

	public IFurnitureSlotComponentT AsIFurnitureSlotComponent()
	{
		return As<IFurnitureSlotComponentT>();
	}

	public static IComponentBase_UnionUnion FromIFurnitureSlotComponent(IFurnitureSlotComponentT _ifurnitureslotcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IFurnitureSlotComponent,
			Value = _ifurnitureslotcomponent
		};
	}

	public IVisionDisplayComponentT AsIVisionDisplayComponent()
	{
		return As<IVisionDisplayComponentT>();
	}

	public static IComponentBase_UnionUnion FromIVisionDisplayComponent(IVisionDisplayComponentT _ivisiondisplaycomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IVisionDisplayComponent,
			Value = _ivisiondisplaycomponent
		};
	}

	public ISystemModuleDataSyncComponentT AsISystemModuleDataSyncComponent()
	{
		return As<ISystemModuleDataSyncComponentT>();
	}

	public static IComponentBase_UnionUnion FromISystemModuleDataSyncComponent(ISystemModuleDataSyncComponentT _isystemmoduledatasynccomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ISystemModuleDataSyncComponent,
			Value = _isystemmoduledatasynccomponent
		};
	}

	public IExhibitComponentT AsIExhibitComponent()
	{
		return As<IExhibitComponentT>();
	}

	public static IComponentBase_UnionUnion FromIExhibitComponent(IExhibitComponentT _iexhibitcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IExhibitComponent,
			Value = _iexhibitcomponent
		};
	}

	public ITimeScheduleComponentT AsITimeScheduleComponent()
	{
		return As<ITimeScheduleComponentT>();
	}

	public static IComponentBase_UnionUnion FromITimeScheduleComponent(ITimeScheduleComponentT _itimeschedulecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITimeScheduleComponent,
			Value = _itimeschedulecomponent
		};
	}

	public IProjectorComponentT AsIProjectorComponent()
	{
		return As<IProjectorComponentT>();
	}

	public static IComponentBase_UnionUnion FromIProjectorComponent(IProjectorComponentT _iprojectorcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IProjectorComponent,
			Value = _iprojectorcomponent
		};
	}

	public IProceduralMaterialComponentT AsIProceduralMaterialComponent()
	{
		return As<IProceduralMaterialComponentT>();
	}

	public static IComponentBase_UnionUnion FromIProceduralMaterialComponent(IProceduralMaterialComponentT _iproceduralmaterialcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IProceduralMaterialComponent,
			Value = _iproceduralmaterialcomponent
		};
	}

	public IGameplayDataPersistenceComponentT AsIGameplayDataPersistenceComponent()
	{
		return As<IGameplayDataPersistenceComponentT>();
	}

	public static IComponentBase_UnionUnion FromIGameplayDataPersistenceComponent(IGameplayDataPersistenceComponentT _igameplaydatapersistencecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IGameplayDataPersistenceComponent,
			Value = _igameplaydatapersistencecomponent
		};
	}

	public IFlowerPollutionComponentT AsIFlowerPollutionComponent()
	{
		return As<IFlowerPollutionComponentT>();
	}

	public static IComponentBase_UnionUnion FromIFlowerPollutionComponent(IFlowerPollutionComponentT _iflowerpollutioncomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IFlowerPollutionComponent,
			Value = _iflowerpollutioncomponent
		};
	}

	public IQuickHackComponentT AsIQuickHackComponent()
	{
		return As<IQuickHackComponentT>();
	}

	public static IComponentBase_UnionUnion FromIQuickHackComponent(IQuickHackComponentT _iquickhackcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IQuickHackComponent,
			Value = _iquickhackcomponent
		};
	}

	public IDollGrabMachineComponentT AsIDollGrabMachineComponent()
	{
		return As<IDollGrabMachineComponentT>();
	}

	public static IComponentBase_UnionUnion FromIDollGrabMachineComponent(IDollGrabMachineComponentT _idollgrabmachinecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IDollGrabMachineComponent,
			Value = _idollgrabmachinecomponent
		};
	}

	public IDollGrabShowcaseComponentT AsIDollGrabShowcaseComponent()
	{
		return As<IDollGrabShowcaseComponentT>();
	}

	public static IComponentBase_UnionUnion FromIDollGrabShowcaseComponent(IDollGrabShowcaseComponentT _idollgrabshowcasecomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IDollGrabShowcaseComponent,
			Value = _idollgrabshowcasecomponent
		};
	}

	public IWuWaGoComponentT AsIWuWaGoComponent()
	{
		return As<IWuWaGoComponentT>();
	}

	public static IComponentBase_UnionUnion FromIWuWaGoComponent(IWuWaGoComponentT _iwuwagocomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IWuWaGoComponent,
			Value = _iwuwagocomponent
		};
	}

	public IDragActorPlayComponentT AsIDragActorPlayComponent()
	{
		return As<IDragActorPlayComponentT>();
	}

	public static IComponentBase_UnionUnion FromIDragActorPlayComponent(IDragActorPlayComponentT _idragactorplaycomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IDragActorPlayComponent,
			Value = _idragactorplaycomponent
		};
	}

	public IPathDrivenActorSpawnerComponentT AsIPathDrivenActorSpawnerComponent()
	{
		return As<IPathDrivenActorSpawnerComponentT>();
	}

	public static IComponentBase_UnionUnion FromIPathDrivenActorSpawnerComponent(IPathDrivenActorSpawnerComponentT _ipathdrivenactorspawnercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IPathDrivenActorSpawnerComponent,
			Value = _ipathdrivenactorspawnercomponent
		};
	}

	public IElementalHolderComponentT AsIElementalHolderComponent()
	{
		return As<IElementalHolderComponentT>();
	}

	public static IComponentBase_UnionUnion FromIElementalHolderComponent(IElementalHolderComponentT _ielementalholdercomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IElementalHolderComponent,
			Value = _ielementalholdercomponent
		};
	}

	public IElementalEffectComponentT AsIElementalEffectComponent()
	{
		return As<IElementalEffectComponentT>();
	}

	public static IComponentBase_UnionUnion FromIElementalEffectComponent(IElementalEffectComponentT _ielementaleffectcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IElementalEffectComponent,
			Value = _ielementaleffectcomponent
		};
	}

	public IElementalBoxFoundationComponentT AsIElementalBoxFoundationComponent()
	{
		return As<IElementalBoxFoundationComponentT>();
	}

	public static IComponentBase_UnionUnion FromIElementalBoxFoundationComponent(IElementalBoxFoundationComponentT _ielementalboxfoundationcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IElementalBoxFoundationComponent,
			Value = _ielementalboxfoundationcomponent
		};
	}

	public IElementalWellComponentT AsIElementalWellComponent()
	{
		return As<IElementalWellComponentT>();
	}

	public static IComponentBase_UnionUnion FromIElementalWellComponent(IElementalWellComponentT _ielementalwellcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IElementalWellComponent,
			Value = _ielementalwellcomponent
		};
	}

	public IStreamingSourceTriggerPointComponentT AsIStreamingSourceTriggerPointComponent()
	{
		return As<IStreamingSourceTriggerPointComponentT>();
	}

	public static IComponentBase_UnionUnion FromIStreamingSourceTriggerPointComponent(IStreamingSourceTriggerPointComponentT _istreamingsourcetriggerpointcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IStreamingSourceTriggerPointComponent,
			Value = _istreamingsourcetriggerpointcomponent
		};
	}

	public IGraph3dComponentT AsIGraph3dComponent()
	{
		return As<IGraph3dComponentT>();
	}

	public static IComponentBase_UnionUnion FromIGraph3dComponent(IGraph3dComponentT _igraph3dcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IGraph3dComponent,
			Value = _igraph3dcomponent
		};
	}

	public IGraph3dEffectComponentT AsIGraph3dEffectComponent()
	{
		return As<IGraph3dEffectComponentT>();
	}

	public static IComponentBase_UnionUnion FromIGraph3dEffectComponent(IGraph3dEffectComponentT _igraph3deffectcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IGraph3dEffectComponent,
			Value = _igraph3deffectcomponent
		};
	}

	public INoiseRemovalComponentT AsINoiseRemovalComponent()
	{
		return As<INoiseRemovalComponentT>();
	}

	public static IComponentBase_UnionUnion FromINoiseRemovalComponent(INoiseRemovalComponentT _inoiseremovalcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.INoiseRemovalComponent,
			Value = _inoiseremovalcomponent
		};
	}

	public IFrequencyPaintComponentT AsIFrequencyPaintComponent()
	{
		return As<IFrequencyPaintComponentT>();
	}

	public static IComponentBase_UnionUnion FromIFrequencyPaintComponent(IFrequencyPaintComponentT _ifrequencypaintcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.IFrequencyPaintComponent,
			Value = _ifrequencypaintcomponent
		};
	}

	public ITurntableConnectorComponentT AsITurntableConnectorComponent()
	{
		return As<ITurntableConnectorComponentT>();
	}

	public static IComponentBase_UnionUnion FromITurntableConnectorComponent(ITurntableConnectorComponentT _iturntableconnectorcomponent)
	{
		return new IComponentBase_UnionUnion
		{
			Type = IComponentBase_Union.ITurntableConnectorComponent,
			Value = _iturntableconnectorcomponent
		};
	}

	public static int Pack(FlatBufferBuilder builder, IComponentBase_UnionUnion _o)
	{
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Unknown result type (might be due to invalid IL or missing references)
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0680: Unknown result type (might be due to invalid IL or missing references)
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_0734: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_076a: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_078e: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_081e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_0842: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_092c: Unknown result type (might be due to invalid IL or missing references)
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_0962: Unknown result type (might be due to invalid IL or missing references)
		//IL_0974: Unknown result type (might be due to invalid IL or missing references)
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_0998: Unknown result type (might be due to invalid IL or missing references)
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ede: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1010: Unknown result type (might be due to invalid IL or missing references)
		//IL_1022: Unknown result type (might be due to invalid IL or missing references)
		//IL_1034: Unknown result type (might be due to invalid IL or missing references)
		//IL_1046: Unknown result type (might be due to invalid IL or missing references)
		//IL_1058: Unknown result type (might be due to invalid IL or missing references)
		//IL_106a: Unknown result type (might be due to invalid IL or missing references)
		//IL_107c: Unknown result type (might be due to invalid IL or missing references)
		//IL_108e: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_110c: Unknown result type (might be due to invalid IL or missing references)
		//IL_111e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1130: Unknown result type (might be due to invalid IL or missing references)
		//IL_1142: Unknown result type (might be due to invalid IL or missing references)
		//IL_1154: Unknown result type (might be due to invalid IL or missing references)
		//IL_1166: Unknown result type (might be due to invalid IL or missing references)
		//IL_1178: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IComponentBase_Union.IComponentBase => IComponentBase.Pack(builder, _o.AsIComponentBase()).Value, 
			IComponentBase_Union.IUnUseComponent => IUnUseComponent.Pack(builder, _o.AsIUnUseComponent()).Value, 
			IComponentBase_Union.IInteractiveComponent => IInteractiveComponent.Pack(builder, _o.AsIInteractiveComponent()).Value, 
			IComponentBase_Union.ISwitcherComponent => ISwitcherComponent.Pack(builder, _o.AsISwitcherComponent()).Value, 
			IComponentBase_Union.IRotatorComponent => IRotatorComponent.Pack(builder, _o.AsIRotatorComponent()).Value, 
			IComponentBase_Union.IBehaviorFlowComponent => IBehaviorFlowComponent.Pack(builder, _o.AsIBehaviorFlowComponent()).Value, 
			IComponentBase_Union.IFlowComponent => IFlowComponent.Pack(builder, _o.AsIFlowComponent()).Value, 
			IComponentBase_Union.ITriggerUe5Component => ITriggerUe5Component.Pack(builder, _o.AsITriggerUe5Component()).Value, 
			IComponentBase_Union.IMoveComponent => IMoveComponent.Pack(builder, _o.AsIMoveComponent()).Value, 
			IComponentBase_Union.IActorStateComponent => IActorStateComponent.Pack(builder, _o.AsIActorStateComponent()).Value, 
			IComponentBase_Union.ICalculateComponent => ICalculateComponent.Pack(builder, _o.AsICalculateComponent()).Value, 
			IComponentBase_Union.IRefreshGroup => IRefreshGroup.Pack(builder, _o.AsIRefreshGroup()).Value, 
			IComponentBase_Union.IRefreshSingleComponent => IRefreshSingleComponent.Pack(builder, _o.AsIRefreshSingleComponent()).Value, 
			IComponentBase_Union.IRotatorComponent2 => IRotatorComponent2.Pack(builder, _o.AsIRotatorComponent2()).Value, 
			IComponentBase_Union.ISphereFactoryComponent => ISphereFactoryComponent.Pack(builder, _o.AsISphereFactoryComponent()).Value, 
			IComponentBase_Union.ISpringComponent => ISpringComponent.Pack(builder, _o.AsISpringComponent()).Value, 
			IComponentBase_Union.ITrampleUe5Component => ITrampleUe5Component.Pack(builder, _o.AsITrampleUe5Component()).Value, 
			IComponentBase_Union.IUndergroundComponent => IUndergroundComponent.Pack(builder, _o.AsIUndergroundComponent()).Value, 
			IComponentBase_Union.IGrabComponent => IGrabComponent.Pack(builder, _o.AsIGrabComponent()).Value, 
			IComponentBase_Union.IInteractComponent => IInteractComponent.Pack(builder, _o.AsIInteractComponent()).Value, 
			IComponentBase_Union.IVarComponent => IVarComponent.Pack(builder, _o.AsIVarComponent()).Value, 
			IComponentBase_Union.IPatrol => IPatrol.Pack(builder, _o.AsIPatrol()).Value, 
			IComponentBase_Union.IAiComponent => IAiComponent.Pack(builder, _o.AsIAiComponent()).Value, 
			IComponentBase_Union.IAttributeComponent => IAttributeComponent.Pack(builder, _o.AsIAttributeComponent()).Value, 
			IComponentBase_Union.IEditCustomAoiComponent => IEditCustomAoiComponent.Pack(builder, _o.AsIEditCustomAoiComponent()).Value, 
			IComponentBase_Union.IBaseInfoComponent => IBaseInfoComponent.Pack(builder, _o.AsIBaseInfoComponent()).Value, 
			IComponentBase_Union.IRewardComponent => IRewardComponent.Pack(builder, _o.AsIRewardComponent()).Value, 
			IComponentBase_Union.IDynamicEntityRewardComponent => IDynamicEntityRewardComponent.Pack(builder, _o.AsIDynamicEntityRewardComponent()).Value, 
			IComponentBase_Union.IIndependentSystemRewardComponent => IIndependentSystemRewardComponent.Pack(builder, _o.AsIIndependentSystemRewardComponent()).Value, 
			IComponentBase_Union.IRefreshComponent => IRefreshComponent.Pack(builder, _o.AsIRefreshComponent()).Value, 
			IComponentBase_Union.IRefreshGroupComponent => IRefreshGroupComponent.Pack(builder, _o.AsIRefreshGroupComponent()).Value, 
			IComponentBase_Union.IEntityBatchRefreshComponent => IEntityBatchRefreshComponent.Pack(builder, _o.AsIEntityBatchRefreshComponent()).Value, 
			IComponentBase_Union.ITreasureBoxComponent => ITreasureBoxComponent.Pack(builder, _o.AsITreasureBoxComponent()).Value, 
			IComponentBase_Union.ITriggerComponent => ITriggerComponent.Pack(builder, _o.AsITriggerComponent()).Value, 
			IComponentBase_Union.IEntityStateComponent => IEntityStateComponent.Pack(builder, _o.AsIEntityStateComponent()).Value, 
			IComponentBase_Union.ISceneItemAttributeComponent => ISceneItemAttributeComponent.Pack(builder, _o.AsISceneItemAttributeComponent()).Value, 
			IComponentBase_Union.IEntityAudioComponent => IEntityAudioComponent.Pack(builder, _o.AsIEntityAudioComponent()).Value, 
			IComponentBase_Union.IEntityStateAudioComponent => IEntityStateAudioComponent.Pack(builder, _o.AsIEntityStateAudioComponent()).Value, 
			IComponentBase_Union.IEntityCustomAudioComponent => IEntityCustomAudioComponent.Pack(builder, _o.AsIEntityCustomAudioComponent()).Value, 
			IComponentBase_Union.ITrampleComponent => ITrampleComponent.Pack(builder, _o.AsITrampleComponent()).Value, 
			IComponentBase_Union.IEntityGroupComponent => IEntityGroupComponent.Pack(builder, _o.AsIEntityGroupComponent()).Value, 
			IComponentBase_Union.IHookLockPoint => IHookLockPoint.Pack(builder, _o.AsIHookLockPoint()).Value, 
			IComponentBase_Union.IRoleMotionInteractComponent => IRoleMotionInteractComponent.Pack(builder, _o.AsIRoleMotionInteractComponent()).Value, 
			IComponentBase_Union.IHookFetchComponent => IHookFetchComponent.Pack(builder, _o.AsIHookFetchComponent()).Value, 
			IComponentBase_Union.IItemFoundation => IItemFoundation.Pack(builder, _o.AsIItemFoundation()).Value, 
			IComponentBase_Union.IResetEntitiesPosComponent => IResetEntitiesPosComponent.Pack(builder, _o.AsIResetEntitiesPosComponent()).Value, 
			IComponentBase_Union.IResetSelfPosComponent => IResetSelfPosComponent.Pack(builder, _o.AsIResetSelfPosComponent()).Value, 
			IComponentBase_Union.ICollectComponent => ICollectComponent.Pack(builder, _o.AsICollectComponent()).Value, 
			IComponentBase_Union.ITeleControl2 => ITeleControl2.Pack(builder, _o.AsITeleControl2()).Value, 
			IComponentBase_Union.IItemFoundation2 => IItemFoundation2.Pack(builder, _o.AsIItemFoundation2()).Value, 
			IComponentBase_Union.IPullingFoundation => IPullingFoundation.Pack(builder, _o.AsIPullingFoundation()).Value, 
			IComponentBase_Union.ILevelPlayComponent => ILevelPlayComponent.Pack(builder, _o.AsILevelPlayComponent()).Value, 
			IComponentBase_Union.IDynamicLevelPlayComponent => IDynamicLevelPlayComponent.Pack(builder, _o.AsIDynamicLevelPlayComponent()).Value, 
			IComponentBase_Union.IVisionComponent => IVisionComponent.Pack(builder, _o.AsIVisionComponent()).Value, 
			IComponentBase_Union.IVisionCaptureComponent => IVisionCaptureComponent.Pack(builder, _o.AsIVisionCaptureComponent()).Value, 
			IComponentBase_Union.IAdsorbComponent => IAdsorbComponent.Pack(builder, _o.AsIAdsorbComponent()).Value, 
			IComponentBase_Union.ITeleportComponent => ITeleportComponent.Pack(builder, _o.AsITeleportComponent()).Value, 
			IComponentBase_Union.ISpawnMonsterComponent => ISpawnMonsterComponent.Pack(builder, _o.AsISpawnMonsterComponent()).Value, 
			IComponentBase_Union.IHitComponentBase => IHitComponentBase.Pack(builder, _o.AsIHitComponentBase()).Value, 
			IComponentBase_Union.IDestructibleItem => IDestructibleItem.Pack(builder, _o.AsIDestructibleItem()).Value, 
			IComponentBase_Union.ITargetGearComponent => ITargetGearComponent.Pack(builder, _o.AsITargetGearComponent()).Value, 
			IComponentBase_Union.IProgressBarControlComponent => IProgressBarControlComponent.Pack(builder, _o.AsIProgressBarControlComponent()).Value, 
			IComponentBase_Union.IHitComponent => IHitComponent.Pack(builder, _o.AsIHitComponent()).Value, 
			IComponentBase_Union.ITargetGearGroupComponent => ITargetGearGroupComponent.Pack(builder, _o.AsITargetGearGroupComponent()).Value, 
			IComponentBase_Union.INpcPerformComponent => INpcPerformComponent.Pack(builder, _o.AsINpcPerformComponent()).Value, 
			IComponentBase_Union.IInteractGearComponent => IInteractGearComponent.Pack(builder, _o.AsIInteractGearComponent()).Value, 
			IComponentBase_Union.ILiftComponent => ILiftComponent.Pack(builder, _o.AsILiftComponent()).Value, 
			IComponentBase_Union.IConveyorBeltComponent => IConveyorBeltComponent.Pack(builder, _o.AsIConveyorBeltComponent()).Value, 
			IComponentBase_Union.IFollowTrackComponent => IFollowTrackComponent.Pack(builder, _o.AsIFollowTrackComponent()).Value, 
			IComponentBase_Union.ISceneItemLifeCycleComponent => ISceneItemLifeCycleComponent.Pack(builder, _o.AsISceneItemLifeCycleComponent()).Value, 
			IComponentBase_Union.IFightInteractComponent => IFightInteractComponent.Pack(builder, _o.AsIFightInteractComponent()).Value, 
			IComponentBase_Union.IBubbleComponent => IBubbleComponent.Pack(builder, _o.AsIBubbleComponent()).Value, 
			IComponentBase_Union.INearbyTrackingComponent => INearbyTrackingComponent.Pack(builder, _o.AsINearbyTrackingComponent()).Value, 
			IComponentBase_Union.IEntityPackageComponent => IEntityPackageComponent.Pack(builder, _o.AsIEntityPackageComponent()).Value, 
			IComponentBase_Union.ISkyboxComponent => ISkyboxComponent.Pack(builder, _o.AsISkyboxComponent()).Value, 
			IComponentBase_Union.IStateHintComponent => IStateHintComponent.Pack(builder, _o.AsIStateHintComponent()).Value, 
			IComponentBase_Union.IEntityVisibleComponent => IEntityVisibleComponent.Pack(builder, _o.AsIEntityVisibleComponent()).Value, 
			IComponentBase_Union.ICombinedVisibleGroupComponent => ICombinedVisibleGroupComponent.Pack(builder, _o.AsICombinedVisibleGroupComponent()).Value, 
			IComponentBase_Union.IWeaponComponent => IWeaponComponent.Pack(builder, _o.AsIWeaponComponent()).Value, 
			IComponentBase_Union.IDungeonEntryComponent => IDungeonEntryComponent.Pack(builder, _o.AsIDungeonEntryComponent()).Value, 
			IComponentBase_Union.IResurrectionComponent => IResurrectionComponent.Pack(builder, _o.AsIResurrectionComponent()).Value, 
			IComponentBase_Union.IBuffProducerComponent => IBuffProducerComponent.Pack(builder, _o.AsIBuffProducerComponent()).Value, 
			IComponentBase_Union.IBuffConsumerComponent => IBuffConsumerComponent.Pack(builder, _o.AsIBuffConsumerComponent()).Value, 
			IComponentBase_Union.IGuideLineCreatorComponent => IGuideLineCreatorComponent.Pack(builder, _o.AsIGuideLineCreatorComponent()).Value, 
			IComponentBase_Union.IInteractAudioComponent => IInteractAudioComponent.Pack(builder, _o.AsIInteractAudioComponent()).Value, 
			IComponentBase_Union.IDropComponent => IDropComponent.Pack(builder, _o.AsIDropComponent()).Value, 
			IComponentBase_Union.IVisionItemComponent => IVisionItemComponent.Pack(builder, _o.AsIVisionItemComponent()).Value, 
			IComponentBase_Union.IAdviseItemComponent => IAdviseItemComponent.Pack(builder, _o.AsIAdviseItemComponent()).Value, 
			IComponentBase_Union.IMonsterComponent => IMonsterComponent.Pack(builder, _o.AsIMonsterComponent()).Value, 
			IComponentBase_Union.ICombatComponent => ICombatComponent.Pack(builder, _o.AsICombatComponent()).Value, 
			IComponentBase_Union.IEntityListComponent => IEntityListComponent.Pack(builder, _o.AsIEntityListComponent()).Value, 
			IComponentBase_Union.IAnimalComponent => IAnimalComponent.Pack(builder, _o.AsIAnimalComponent()).Value, 
			IComponentBase_Union.ISceneItemMovementComponent => ISceneItemMovementComponent.Pack(builder, _o.AsISceneItemMovementComponent()).Value, 
			IComponentBase_Union.IRangeComponent => IRangeComponent.Pack(builder, _o.AsIRangeComponent()).Value, 
			IComponentBase_Union.IExtraRangeComponent => IExtraRangeComponent.Pack(builder, _o.AsIExtraRangeComponent()).Value, 
			IComponentBase_Union.ITimelineTrackControlComponent => ITimelineTrackControlComponent.Pack(builder, _o.AsITimelineTrackControlComponent()).Value, 
			IComponentBase_Union.ISplineComponent => ISplineComponent.Pack(builder, _o.AsISplineComponent()).Value, 
			IComponentBase_Union.IAirWallSpawnerComponent => IAirWallSpawnerComponent.Pack(builder, _o.AsIAirWallSpawnerComponent()).Value, 
			IComponentBase_Union.ISceneActorRefComponent => ISceneActorRefComponent.Pack(builder, _o.AsISceneActorRefComponent()).Value, 
			IComponentBase_Union.ISceneBulletComponent => ISceneBulletComponent.Pack(builder, _o.AsISceneBulletComponent()).Value, 
			IComponentBase_Union.ITurntableControlComponent => ITurntableControlComponent.Pack(builder, _o.AsITurntableControlComponent()).Value, 
			IComponentBase_Union.IConditionListenerComponent => IConditionListenerComponent.Pack(builder, _o.AsIConditionListenerComponent()).Value, 
			IComponentBase_Union.IAttachTargetComponent => IAttachTargetComponent.Pack(builder, _o.AsIAttachTargetComponent()).Value, 
			IComponentBase_Union.IReboundComponent => IReboundComponent.Pack(builder, _o.AsIReboundComponent()).Value, 
			IComponentBase_Union.IJigsawItem => IJigsawItem.Pack(builder, _o.AsIJigsawItem()).Value, 
			IComponentBase_Union.IJigsawFoundation => IJigsawFoundation.Pack(builder, _o.AsIJigsawFoundation()).Value, 
			IComponentBase_Union.ILevelAIComponent => ILevelAIComponent.Pack(builder, _o.AsILevelAIComponent()).Value, 
			IComponentBase_Union.ILevitateMagnetComponent => ILevitateMagnetComponent.Pack(builder, _o.AsILevitateMagnetComponent()).Value, 
			IComponentBase_Union.IPhotoTargetComponent => IPhotoTargetComponent.Pack(builder, _o.AsIPhotoTargetComponent()).Value, 
			IComponentBase_Union.IAiAlertNotifyComponent => IAiAlertNotifyComponent.Pack(builder, _o.AsIAiAlertNotifyComponent()).Value, 
			IComponentBase_Union.IMonsterGachaItemComponent => IMonsterGachaItemComponent.Pack(builder, _o.AsIMonsterGachaItemComponent()).Value, 
			IComponentBase_Union.IMonsterGachaBaseComponent => IMonsterGachaBaseComponent.Pack(builder, _o.AsIMonsterGachaBaseComponent()).Value, 
			IComponentBase_Union.IDynamicTeleportComponent => IDynamicTeleportComponent.Pack(builder, _o.AsIDynamicTeleportComponent()).Value, 
			IComponentBase_Union.IExploreSkillInteractComponent => IExploreSkillInteractComponent.Pack(builder, _o.AsIExploreSkillInteractComponent()).Value, 
			IComponentBase_Union.IExploreSkillInteractGroupComponent => IExploreSkillInteractGroupComponent.Pack(builder, _o.AsIExploreSkillInteractGroupComponent()).Value, 
			IComponentBase_Union.IFanComponent => IFanComponent.Pack(builder, _o.AsIFanComponent()).Value, 
			IComponentBase_Union.IPasserbyNpcSpawnComponent => IPasserbyNpcSpawnComponent.Pack(builder, _o.AsIPasserbyNpcSpawnComponent()).Value, 
			IComponentBase_Union.IModelComponent => IModelComponent.Pack(builder, _o.AsIModelComponent()).Value, 
			IComponentBase_Union.IEntityBundleComponent => IEntityBundleComponent.Pack(builder, _o.AsIEntityBundleComponent()).Value, 
			IComponentBase_Union.IBeamCastComponent => IBeamCastComponent.Pack(builder, _o.AsIBeamCastComponent()).Value, 
			IComponentBase_Union.IBeamReceiveComponent => IBeamReceiveComponent.Pack(builder, _o.AsIBeamReceiveComponent()).Value, 
			IComponentBase_Union.ITimeStopComponent => ITimeStopComponent.Pack(builder, _o.AsITimeStopComponent()).Value, 
			IComponentBase_Union.IPortalComponent => IPortalComponent.Pack(builder, _o.AsIPortalComponent()).Value, 
			IComponentBase_Union.IDynamicPortalCreatorComponent => IDynamicPortalCreatorComponent.Pack(builder, _o.AsIDynamicPortalCreatorComponent()).Value, 
			IComponentBase_Union.INoRenderPortalComponent => INoRenderPortalComponent.Pack(builder, _o.AsINoRenderPortalComponent()).Value, 
			IComponentBase_Union.IEffectAreaComponent => IEffectAreaComponent.Pack(builder, _o.AsIEffectAreaComponent()).Value, 
			IComponentBase_Union.IPhysicsConstraintComponent => IPhysicsConstraintComponent.Pack(builder, _o.AsIPhysicsConstraintComponent()).Value, 
			IComponentBase_Union.IFollowDecorationComponent => IFollowDecorationComponent.Pack(builder, _o.AsIFollowDecorationComponent()).Value, 
			IComponentBase_Union.IFollowShooterComponent => IFollowShooterComponent.Pack(builder, _o.AsIFollowShooterComponent()).Value, 
			IComponentBase_Union.IConnectorComponent => IConnectorComponent.Pack(builder, _o.AsIConnectorComponent()).Value, 
			IComponentBase_Union.ISceneTextComponent => ISceneTextComponent.Pack(builder, _o.AsISceneTextComponent()).Value, 
			IComponentBase_Union.INavMeshComponent => INavMeshComponent.Pack(builder, _o.AsINavMeshComponent()).Value, 
			IComponentBase_Union.IDynamicLevelPlayRandomPointComponent => IDynamicLevelPlayRandomPointComponent.Pack(builder, _o.AsIDynamicLevelPlayRandomPointComponent()).Value, 
			IComponentBase_Union.ICharacterConnectorComponent => ICharacterConnectorComponent.Pack(builder, _o.AsICharacterConnectorComponent()).Value, 
			IComponentBase_Union.IAiGearStrategyComponent => IAiGearStrategyComponent.Pack(builder, _o.AsIAiGearStrategyComponent()).Value, 
			IComponentBase_Union.IPickInteractComponent => IPickInteractComponent.Pack(builder, _o.AsIPickInteractComponent()).Value, 
			IComponentBase_Union.IChessmanComponent => IChessmanComponent.Pack(builder, _o.AsIChessmanComponent()).Value, 
			IComponentBase_Union.IClientTriggerComponent => IClientTriggerComponent.Pack(builder, _o.AsIClientTriggerComponent()).Value, 
			IComponentBase_Union.ILocationSafetyComponent => ILocationSafetyComponent.Pack(builder, _o.AsILocationSafetyComponent()).Value, 
			IComponentBase_Union.IBatchBulletCasterComponent => IBatchBulletCasterComponent.Pack(builder, _o.AsIBatchBulletCasterComponent()).Value, 
			IComponentBase_Union.IVehicleComponent => IVehicleComponent.Pack(builder, _o.AsIVehicleComponent()).Value, 
			IComponentBase_Union.IEnrichmentAreaComponent => IEnrichmentAreaComponent.Pack(builder, _o.AsIEnrichmentAreaComponent()).Value, 
			IComponentBase_Union.IMonitorComponent => IMonitorComponent.Pack(builder, _o.AsIMonitorComponent()).Value, 
			IComponentBase_Union.IGroupAiComponent => IGroupAiComponent.Pack(builder, _o.AsIGroupAiComponent()).Value, 
			IComponentBase_Union.IInhalationAbilityComponent => IInhalationAbilityComponent.Pack(builder, _o.AsIInhalationAbilityComponent()).Value, 
			IComponentBase_Union.IInhaledItemComponent => IInhaledItemComponent.Pack(builder, _o.AsIInhaledItemComponent()).Value, 
			IComponentBase_Union.IAirPassageComponent => IAirPassageComponent.Pack(builder, _o.AsIAirPassageComponent()).Value, 
			IComponentBase_Union.IRenderSpecifiedRangeComponent => IRenderSpecifiedRangeComponent.Pack(builder, _o.AsIRenderSpecifiedRangeComponent()).Value, 
			IComponentBase_Union.ILevelPrefabPerformComponent => ILevelPrefabPerformComponent.Pack(builder, _o.AsILevelPrefabPerformComponent()).Value, 
			IComponentBase_Union.ISceneItemAiComponent => ISceneItemAiComponent.Pack(builder, _o.AsISceneItemAiComponent()).Value, 
			IComponentBase_Union.IGravityFlipComponent => IGravityFlipComponent.Pack(builder, _o.AsIGravityFlipComponent()).Value, 
			IComponentBase_Union.ILevelSequenceFrameEventComponent => ILevelSequenceFrameEventComponent.Pack(builder, _o.AsILevelSequenceFrameEventComponent()).Value, 
			IComponentBase_Union.ILevelQteComponent => ILevelQteComponent.Pack(builder, _o.AsILevelQteComponent()).Value, 
			IComponentBase_Union.IWalkingPatternComponent => IWalkingPatternComponent.Pack(builder, _o.AsIWalkingPatternComponent()).Value, 
			IComponentBase_Union.ILifePointCenterComponent => ILifePointCenterComponent.Pack(builder, _o.AsILifePointCenterComponent()).Value, 
			IComponentBase_Union.IHackManagementComponent => IHackManagementComponent.Pack(builder, _o.AsIHackManagementComponent()).Value, 
			IComponentBase_Union.IClientConditionListenerComponent => IClientConditionListenerComponent.Pack(builder, _o.AsIClientConditionListenerComponent()).Value, 
			IComponentBase_Union.ITemplateEntitySpawnerComponent => ITemplateEntitySpawnerComponent.Pack(builder, _o.AsITemplateEntitySpawnerComponent()).Value, 
			IComponentBase_Union.IWindSourceComponent => IWindSourceComponent.Pack(builder, _o.AsIWindSourceComponent()).Value, 
			IComponentBase_Union.ISlideRailComponent => ISlideRailComponent.Pack(builder, _o.AsISlideRailComponent()).Value, 
			IComponentBase_Union.ISlidePerformComponent => ISlidePerformComponent.Pack(builder, _o.AsISlidePerformComponent()).Value, 
			IComponentBase_Union.IRollBlockComponent => IRollBlockComponent.Pack(builder, _o.AsIRollBlockComponent()).Value, 
			IComponentBase_Union.IRollBlockFloorComponent => IRollBlockFloorComponent.Pack(builder, _o.AsIRollBlockFloorComponent()).Value, 
			IComponentBase_Union.IRollBlockItemComponent => IRollBlockItemComponent.Pack(builder, _o.AsIRollBlockItemComponent()).Value, 
			IComponentBase_Union.ICurveControlComponent => ICurveControlComponent.Pack(builder, _o.AsICurveControlComponent()).Value, 
			IComponentBase_Union.ISimpleCombatComponent => ISimpleCombatComponent.Pack(builder, _o.AsISimpleCombatComponent()).Value, 
			IComponentBase_Union.IGridObjectComponent => IGridObjectComponent.Pack(builder, _o.AsIGridObjectComponent()).Value, 
			IComponentBase_Union.IGodKingFrequencyControllerComponent => IGodKingFrequencyControllerComponent.Pack(builder, _o.AsIGodKingFrequencyControllerComponent()).Value, 
			IComponentBase_Union.IPerformanceOptimizationComponent => IPerformanceOptimizationComponent.Pack(builder, _o.AsIPerformanceOptimizationComponent()).Value, 
			IComponentBase_Union.ISceneItemEventListenerComponent => ISceneItemEventListenerComponent.Pack(builder, _o.AsISceneItemEventListenerComponent()).Value, 
			IComponentBase_Union.IDynamicSpawnMonsterPointComponent => IDynamicSpawnMonsterPointComponent.Pack(builder, _o.AsIDynamicSpawnMonsterPointComponent()).Value, 
			IComponentBase_Union.IDynamicSpawnMonsterComponent => IDynamicSpawnMonsterComponent.Pack(builder, _o.AsIDynamicSpawnMonsterComponent()).Value, 
			IComponentBase_Union.ISunSpiritCollectComponent => ISunSpiritCollectComponent.Pack(builder, _o.AsISunSpiritCollectComponent()).Value, 
			IComponentBase_Union.ISunSpiritLauncherComponent => ISunSpiritLauncherComponent.Pack(builder, _o.AsISunSpiritLauncherComponent()).Value, 
			IComponentBase_Union.ISunSpiritGearComponent => ISunSpiritGearComponent.Pack(builder, _o.AsISunSpiritGearComponent()).Value, 
			IComponentBase_Union.IMotorSlideComponent => IMotorSlideComponent.Pack(builder, _o.AsIMotorSlideComponent()).Value, 
			IComponentBase_Union.IProceduralVisualComponent => IProceduralVisualComponent.Pack(builder, _o.AsIProceduralVisualComponent()).Value, 
			IComponentBase_Union.IRoadNetworkNavigationComponent => IRoadNetworkNavigationComponent.Pack(builder, _o.AsIRoadNetworkNavigationComponent()).Value, 
			IComponentBase_Union.IFurnitureSlotComponent => IFurnitureSlotComponent.Pack(builder, _o.AsIFurnitureSlotComponent()).Value, 
			IComponentBase_Union.IVisionDisplayComponent => IVisionDisplayComponent.Pack(builder, _o.AsIVisionDisplayComponent()).Value, 
			IComponentBase_Union.ISystemModuleDataSyncComponent => ISystemModuleDataSyncComponent.Pack(builder, _o.AsISystemModuleDataSyncComponent()).Value, 
			IComponentBase_Union.IExhibitComponent => IExhibitComponent.Pack(builder, _o.AsIExhibitComponent()).Value, 
			IComponentBase_Union.ITimeScheduleComponent => ITimeScheduleComponent.Pack(builder, _o.AsITimeScheduleComponent()).Value, 
			IComponentBase_Union.IProjectorComponent => IProjectorComponent.Pack(builder, _o.AsIProjectorComponent()).Value, 
			IComponentBase_Union.IProceduralMaterialComponent => IProceduralMaterialComponent.Pack(builder, _o.AsIProceduralMaterialComponent()).Value, 
			IComponentBase_Union.IGameplayDataPersistenceComponent => IGameplayDataPersistenceComponent.Pack(builder, _o.AsIGameplayDataPersistenceComponent()).Value, 
			IComponentBase_Union.IFlowerPollutionComponent => IFlowerPollutionComponent.Pack(builder, _o.AsIFlowerPollutionComponent()).Value, 
			IComponentBase_Union.IQuickHackComponent => IQuickHackComponent.Pack(builder, _o.AsIQuickHackComponent()).Value, 
			IComponentBase_Union.IDollGrabMachineComponent => IDollGrabMachineComponent.Pack(builder, _o.AsIDollGrabMachineComponent()).Value, 
			IComponentBase_Union.IDollGrabShowcaseComponent => IDollGrabShowcaseComponent.Pack(builder, _o.AsIDollGrabShowcaseComponent()).Value, 
			IComponentBase_Union.IWuWaGoComponent => IWuWaGoComponent.Pack(builder, _o.AsIWuWaGoComponent()).Value, 
			IComponentBase_Union.IDragActorPlayComponent => IDragActorPlayComponent.Pack(builder, _o.AsIDragActorPlayComponent()).Value, 
			IComponentBase_Union.IPathDrivenActorSpawnerComponent => IPathDrivenActorSpawnerComponent.Pack(builder, _o.AsIPathDrivenActorSpawnerComponent()).Value, 
			IComponentBase_Union.IElementalHolderComponent => IElementalHolderComponent.Pack(builder, _o.AsIElementalHolderComponent()).Value, 
			IComponentBase_Union.IElementalEffectComponent => IElementalEffectComponent.Pack(builder, _o.AsIElementalEffectComponent()).Value, 
			IComponentBase_Union.IElementalBoxFoundationComponent => IElementalBoxFoundationComponent.Pack(builder, _o.AsIElementalBoxFoundationComponent()).Value, 
			IComponentBase_Union.IElementalWellComponent => IElementalWellComponent.Pack(builder, _o.AsIElementalWellComponent()).Value, 
			IComponentBase_Union.IStreamingSourceTriggerPointComponent => IStreamingSourceTriggerPointComponent.Pack(builder, _o.AsIStreamingSourceTriggerPointComponent()).Value, 
			IComponentBase_Union.IGraph3dComponent => IGraph3dComponent.Pack(builder, _o.AsIGraph3dComponent()).Value, 
			IComponentBase_Union.IGraph3dEffectComponent => IGraph3dEffectComponent.Pack(builder, _o.AsIGraph3dEffectComponent()).Value, 
			IComponentBase_Union.INoiseRemovalComponent => INoiseRemovalComponent.Pack(builder, _o.AsINoiseRemovalComponent()).Value, 
			IComponentBase_Union.IFrequencyPaintComponent => IFrequencyPaintComponent.Pack(builder, _o.AsIFrequencyPaintComponent()).Value, 
			IComponentBase_Union.ITurntableConnectorComponent => ITurntableConnectorComponent.Pack(builder, _o.AsITurntableConnectorComponent()).Value, 
			_ => 0, 
		};
	}
}
