using UnrealEngine;
using UnrealEngine.Utils;

public class __SceneInteractionActor_InheritProxy : SceneInteractionActor
{
	public __SceneInteractionActor_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(SceneInteractionActor.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __SceneInteractionActor_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_SetOverrideSeqBindActor_Implementation(__SetOverrideSeqBindActor_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actorToBind);
		string bindingName = FString.ToString((void*)(&__Params->bindingName));
		SetOverrideSeqBindActor_Implementation(orCreateUObjectByNativePointer, bindingName);
	}

	protected unsafe override void __CPPCALL_UnsetOverrideSeqBindActor_Implementation(__UnsetOverrideSeqBindActor_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actorToUnbind);
		string bindingName = FString.ToString((void*)(&__Params->bindingName));
		UnsetOverrideSeqBindActor_Implementation(orCreateUObjectByNativePointer, bindingName);
	}

	protected override void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		base.ReceiveBeginPlay_Implementation();
	}

	protected unsafe override void __CPPCALL_ReceiveEndPlay_Implementation(__ReceiveEndPlay_FunctionParams* __Params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		EEndPlayReason endPlayReason = TEnumAsByte<EEndPlayReason>.op_Implicit(((__ReceiveEndPlay_FunctionParams)__Params).EndPlayReason);
		base.ReceiveEndPlay_Implementation(endPlayReason);
	}

	protected override void __CPPCALL_AddNewState_Implementation()
	{
		AddNewState_Implementation();
	}

	protected override void __CPPCALL_AddNewEffect_Implementation()
	{
		AddNewEffect_Implementation();
	}

	protected override void __CPPCALL_AddNewEndEffect_Implementation()
	{
		AddNewEndEffect_Implementation();
	}

	protected override void __CPPCALL_UpdateTimeDilation_Implementation()
	{
		UpdateTimeDilation_Implementation();
	}

	protected unsafe override void __CPPCALL_CheckAllEffectPlaying_Implementation(__CheckAllEffectPlaying_FunctionParams* __Params)
	{
		__Params->__Result = CheckAllEffectPlaying_Implementation();
	}

	protected unsafe override void __CPPCALL_PlayKuroSkeletalMeshDestruction_Implementation(__PlayKuroSkeletalMeshDestruction_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		PlayKuroSkeletalMeshDestruction_Implementation(orCreateUObjectByNativePointer, __Params->isJumpToEnd);
	}

	protected unsafe override void __CPPCALL_OverrideKuroDestructibleActorPhysicsVelocity_Implementation(__OverrideKuroDestructibleActorPhysicsVelocity_FunctionParams* __Params)
	{
		AKuroDestructibleActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AKuroDestructibleActor>(__Params->skeletalMeshDestruction);
		OverrideKuroDestructibleActorPhysicsVelocity_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_GetActiveSequenceRemainTime_Implementation(__GetActiveSequenceRemainTime_FunctionParams* __Params)
	{
		ULevelSequence orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(__Params->sequence);
		__Params->__Result = GetActiveSequenceRemainTime_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_ApplyAnimOptimizationParams_Implementation(__ApplyAnimOptimizationParams_FunctionParams* __Params)
	{
		ApplyAnimOptimizationParams_Implementation(__Params->bUseDistanceMap);
	}

	protected override void __CPPCALL_PendingPlayStateEffect_Implementation()
	{
		PendingPlayStateEffect_Implementation();
	}

	protected override void __CPPCALL_RemovePendingStateEffectTick_Implementation()
	{
		RemovePendingStateEffectTick_Implementation();
	}

	protected override void __CPPCALL_PendingPlayCrossStateEffect_Implementation()
	{
		PendingPlayCrossStateEffect_Implementation();
	}

	protected override void __CPPCALL_RemovePendingCrossStateEffectTick_Implementation()
	{
		RemovePendingCrossStateEffectTick_Implementation();
	}

	protected override void __CPPCALL_PendingPlayTagEffect_Implementation()
	{
		PendingPlayTagEffect_Implementation();
	}

	protected override void __CPPCALL_RemovePendingTagEffectTick_Implementation()
	{
		RemovePendingTagEffectTick_Implementation();
	}

	protected unsafe override void __CPPCALL_PostAutoMergeEvent_Implementation(__PostAutoMergeEvent_FunctionParams* __Params)
	{
		string eventName = FString.ToString((void*)(&__Params->eventName));
		PostAutoMergeEvent_Implementation(eventName, __Params->tagId, __Params->follow);
	}

	protected unsafe override void __CPPCALL_PostTagEvent_Implementation(__PostTagEvent_FunctionParams* __Params)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		string eventName = FString.ToString((void*)(&__Params->eventName));
		PostTagEvent_Implementation(eventName, __Params->tag, __Params->follow);
	}

	protected unsafe override void __CPPCALL_StopTagAkEvent_Implementation(__StopTagAkEvent_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		StopTagAkEvent_Implementation(__Params->tag);
	}

	protected unsafe override void __CPPCALL_UpdateProjectionActorTransform_Implementation(__UpdateProjectionActorTransform_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UpdateProjectionActorTransform_Implementation(__Params->transform);
	}

	protected unsafe override void __CPPCALL_AddMatrialDataForChildrenActor_Implementation(__AddMatrialDataForChildrenActor_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->actor);
		ItemMaterialControllerActorData orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<ItemMaterialControllerActorData>(__Params->materialData);
		AddMatrialDataForChildrenActor_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected override void __CPPCALL_RemoveActorProjection_Implementation()
	{
		RemoveActorProjection_Implementation();
	}

	protected override void __CPPCALL_DestroySelf_Implementation()
	{
		DestroySelf_Implementation();
	}

	protected unsafe override void __CPPCALL_ResetTagActorHide_Implementation(__ResetTagActorHide_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ResetTagActorHide_Implementation(__Params->tag);
	}

	protected unsafe override void __CPPCALL_GetDirectorBySequence_Implementation(__GetDirectorBySequence_FunctionParams* __Params)
	{
		ULevelSequence orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelSequence>(__Params->sequence);
		nint* num = &__Params->__Result;
		ALevelSequenceActor? directorBySequence_Implementation = GetDirectorBySequence_Implementation(orCreateUObjectByNativePointer);
		*num = ((directorBySequence_Implementation != null) ? ((UnrealObject)directorBySequence_Implementation).NativePtr : 0);
	}

	protected unsafe override void __CPPCALL_StopExtraEffectOnTagsChange_Implementation(__StopExtraEffectOnTagsChange_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		StopExtraEffectOnTagsChange_Implementation(__Params->tag);
	}

	protected override void __CPPCALL_TryStopCurrentState_Implementation()
	{
		TryStopCurrentState_Implementation();
	}

	protected override void __CPPCALL_使用字段值切换状态_Implementation()
	{
		使用字段值切换状态_Implementation();
	}

	protected override void __CPPCALL_ChangeState1_Implementation()
	{
		ChangeState1_Implementation();
	}

	protected override void __CPPCALL_ChangeState2_Implementation()
	{
		ChangeState2_Implementation();
	}

	protected override void __CPPCALL_ChangeState3_Implementation()
	{
		ChangeState3_Implementation();
	}

	protected override void __CPPCALL_ChangeState4_Implementation()
	{
		ChangeState4_Implementation();
	}

	protected override void __CPPCALL_ChangeState5_Implementation()
	{
		ChangeState5_Implementation();
	}

	protected override void __CPPCALL_ChangeState6_Implementation()
	{
		ChangeState6_Implementation();
	}

	protected override void __CPPCALL_ChangeState7_Implementation()
	{
		ChangeState7_Implementation();
	}

	protected override void __CPPCALL_ChangeState8_Implementation()
	{
		ChangeState8_Implementation();
	}

	protected override void __CPPCALL_模拟Tag添加_Implementation()
	{
		模拟Tag添加_Implementation();
	}

	protected override void __CPPCALL_模拟Tag移除_Implementation()
	{
		模拟Tag移除_Implementation();
	}

	protected override void __CPPCALL_重置_Implementation()
	{
		重置_Implementation();
	}
}
