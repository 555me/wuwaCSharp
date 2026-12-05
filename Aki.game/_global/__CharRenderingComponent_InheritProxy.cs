using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Components;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;
using UnrealEngine.Utils;

public class __CharRenderingComponent_InheritProxy : CharRenderingComponent
{
	public __CharRenderingComponent_InheritProxy(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(CharRenderingComponent.StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected __CharRenderingComponent_InheritProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe override void __CPPCALL_QuickInitAndAddData_Implementation(__QuickInitAndAddData_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		ASkeletalMeshActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<ASkeletalMeshActor>(__Params->meshActor);
		__Params->__Result = QuickInitAndAddData_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe override void __CPPCALL_QuickInitAndAddDataWithMeshComponent_Implementation(__QuickInitAndAddDataWithMeshComponent_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		UMeshComponent orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->meshComponent);
		__Params->__Result = QuickInitAndAddDataWithMeshComponent_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe override void __CPPCALL_QuickInitAndAddDataGroup_Implementation(__QuickInitAndAddDataGroup_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		ASkeletalMeshActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<ASkeletalMeshActor>(__Params->meshActor);
		__Params->__Result = QuickInitAndAddDataGroup_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe override void __CPPCALL_QuickInitAndAddDataGroupWithMeshComponent_Implementation(__QuickInitAndAddDataGroupWithMeshComponent_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		UMeshComponent orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->meshComponent);
		__Params->__Result = QuickInitAndAddDataGroupWithMeshComponent_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe override void __CPPCALL_Init_Implementation(__Init_FunctionParams* __Params)
	{
		ECharacterRenderingType renderType = (ECharacterRenderingType)__Params->renderType;
		Init_Implementation(renderType);
	}

	protected unsafe override void __CPPCALL_SetLogicOwner_Implementation(__SetLogicOwner_FunctionParams* __Params)
	{
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__Params->owner);
		SetLogicOwner_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_AddComponent_Implementation(__AddComponent_FunctionParams* __Params)
	{
		string skelName = FString.ToString((void*)(&__Params->skelName));
		UMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->skeletalComp);
		AddComponent_Implementation(skelName, orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_AddComponentWithEmptyMaterial_Implementation(__AddComponentWithEmptyMaterial_FunctionParams* __Params)
	{
		string skelName = FString.ToString((void*)(&__Params->skelName));
		UMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->skeletalComp);
		AddComponentWithEmptyMaterial_Implementation(skelName, orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_RemoveComponent_Implementation(__RemoveComponent_FunctionParams* __Params)
	{
		string skelName = FString.ToString((void*)(&__Params->skelName));
		RemoveComponent_Implementation(skelName);
	}

	protected unsafe override void __CPPCALL_AddComponentByCase_Implementation(__AddComponentByCase_FunctionParams* __Params)
	{
		ECharacterControllerCaseType caseType = (ECharacterControllerCaseType)__Params->caseType;
		UMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->skeletalComp);
		AddComponentByCase_Implementation(caseType, orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_RemoveComponentByCase_Implementation(__RemoveComponentByCase_FunctionParams* __Params)
	{
		ECharacterControllerCaseType caseType = (ECharacterControllerCaseType)__Params->caseType;
		RemoveComponentByCase_Implementation(caseType);
	}

	protected unsafe override void __CPPCALL_AddComponentInnerV2_Implementation(__AddComponentInnerV2_FunctionParams* __Params)
	{
		string skelName = FString.ToString((void*)(&__Params->skelName));
		UMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMeshComponent>(__Params->skeletalComp);
		AddComponentInnerV2_Implementation(skelName, orCreateUObjectByNativePointer, __Params->useEmptyMaterial);
	}

	protected unsafe override void __CPPCALL_RemoveComponentInnerV2_Implementation(__RemoveComponentInnerV2_FunctionParams* __Params)
	{
		string skelName = FString.ToString((void*)(&__Params->skelName));
		RemoveComponentInnerV2_Implementation(skelName);
	}

	protected unsafe override void __CPPCALL_GetSkeletalMeshComponent_Implementation(__GetSkeletalMeshComponent_FunctionParams* __Params)
	{
		string skelName = FString.ToString((void*)(&__Params->skelName));
		nint* num = &__Params->__Result;
		USkeletalMeshComponent? skeletalMeshComponent_Implementation = GetSkeletalMeshComponent_Implementation(skelName);
		*num = ((skeletalMeshComponent_Implementation != null) ? ((UnrealObject)skeletalMeshComponent_Implementation).NativePtr : 0);
	}

	protected unsafe override void __CPPCALL_GetSkeletalMeshComponentBodyName_Implementation(__GetSkeletalMeshComponentBodyName_FunctionParams* __Params)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__Params->skeletalComp);
		Unsafe.Write(&__Params->__Result, GetSkeletalMeshComponentBodyName_Implementation(orCreateUObjectByNativePointer));
	}

	protected unsafe override void __CPPCALL_CheckInit_Implementation(__CheckInit_FunctionParams* __Params)
	{
		__Params->__Result = CheckInit_Implementation();
	}

	protected unsafe override void __CPPCALL_SetDebug_Implementation(__SetDebug_FunctionParams* __Params)
	{
		SetDebug_Implementation(__Params->value);
	}

	protected unsafe override void __CPPCALL_GetDebugInfo_Implementation(__GetDebugInfo_FunctionParams* __Params)
	{
		nint* num = &__Params->__Result;
		PD_MaterialDebug_C? debugInfo_Implementation = GetDebugInfo_Implementation();
		*num = ((debugInfo_Implementation != null) ? ((UnrealObject)debugInfo_Implementation).NativePtr : 0);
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

	protected unsafe override void __CPPCALL_GetInWater_Implementation(__GetInWater_FunctionParams* __Params)
	{
		__Params->__Result = GetInWater_Implementation(__Params->depthThreshold);
	}

	protected unsafe override void __CPPCALL_GetInAudioShr_Implementation(__GetInAudioShr_FunctionParams* __Params)
	{
		__Params->__Result = GetInAudioShr_Implementation();
	}

	protected override void __CPPCALL_ResetAllRenderingState_Implementation()
	{
		ResetAllRenderingState_Implementation();
	}

	protected unsafe override void __CPPCALL_AddMaterialControllerDataGroup_Implementation(__AddMaterialControllerDataGroup_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		__Params->__Result = AddMaterialControllerDataGroup_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_AddMaterialControllerDataGroupWithAnimObject_Implementation(__AddMaterialControllerDataGroupWithAnimObject_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		USkeletalMeshComponent orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__Params->animObject);
		__Params->__Result = AddMaterialControllerDataGroupWithAnimObject_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe override void __CPPCALL_RemoveMaterialControllerDataGroup_Implementation(__RemoveMaterialControllerDataGroup_FunctionParams* __Params)
	{
		RemoveMaterialControllerDataGroup_Implementation(__Params->handle);
	}

	protected unsafe override void __CPPCALL_RemoveMaterialControllerDataGroupWithEnding_Implementation(__RemoveMaterialControllerDataGroupWithEnding_FunctionParams* __Params)
	{
		RemoveMaterialControllerDataGroupWithEnding_Implementation(__Params->handle);
	}

	protected unsafe override void __CPPCALL_AddMaterialControllerDataWithAnimObject_Implementation(__AddMaterialControllerDataWithAnimObject_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		USkeletalMeshComponent orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__Params->animObject);
		UObject orCreateUObjectByNativePointer3 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->userData);
		__Params->__Result = AddMaterialControllerDataWithAnimObject_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, orCreateUObjectByNativePointer3);
	}

	protected unsafe override void __CPPCALL_AddMaterialControllerData_Implementation(__AddMaterialControllerData_FunctionParams* __Params)
	{
		UObject orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__Params->data);
		__Params->__Result = AddMaterialControllerData_Implementation(orCreateUObjectByNativePointer);
	}

	protected unsafe override void __CPPCALL_RemoveMaterialControllerData_Implementation(__RemoveMaterialControllerData_FunctionParams* __Params)
	{
		RemoveMaterialControllerData_Implementation(__Params->handle);
	}

	protected unsafe override void __CPPCALL_SetEffectPause_Implementation(__SetEffectPause_FunctionParams* __Params)
	{
		SetEffectPause_Implementation(__Params->handle, __Params->paused);
	}

	protected unsafe override void __CPPCALL_RemoveMaterialControllerDataWithEnding_Implementation(__RemoveMaterialControllerDataWithEnding_FunctionParams* __Params)
	{
		RemoveMaterialControllerDataWithEnding_Implementation(__Params->handle);
	}

	protected unsafe override void __CPPCALL_SetDitherEffect_Implementation(__SetDitherEffect_FunctionParams* __Params)
	{
		ECharacterDitherType ditherType = (ECharacterDitherType)__Params->ditherType;
		SetDitherEffect_Implementation(__Params->ditherRate, ditherType);
	}

	protected unsafe override void __CPPCALL_SetDisableFightDither_Implementation(__SetDisableFightDither_FunctionParams* __Params)
	{
		SetDisableFightDither_Implementation(__Params->disable);
	}

	protected override void __CPPCALL_SetDitherApplyAll_Implementation()
	{
		SetDitherApplyAll_Implementation();
	}

	protected override void __CPPCALL_SetDitherApplyHeadsOnly_Implementation()
	{
		SetDitherApplyHeadsOnly_Implementation();
	}

	protected unsafe override void __CPPCALL_SetDitherUseHeadMaskHideEffect_Implementation(__SetDitherUseHeadMaskHideEffect_FunctionParams* __Params)
	{
		SetDitherUseHeadMaskHideEffect_Implementation(__Params->enable);
	}

	protected override void __CPPCALL_TempRemoveDither_Implementation()
	{
		TempRemoveDither_Implementation();
	}

	protected override void __CPPCALL_TempRecoverDither_Implementation()
	{
		TempRecoverDither_Implementation();
	}

	protected unsafe override void __CPPCALL_GetOpacityConsiderVisibility_Implementation(__GetOpacityConsiderVisibility_FunctionParams* __Params)
	{
		__Params->__Result = GetOpacityConsiderVisibility_Implementation();
	}

	protected unsafe override void __CPPCALL_SetMaterialPropertyFloat_Implementation(__SetMaterialPropertyFloat_FunctionParams* __Params)
	{
		ECharacterBodySpecifiedType bodyType = (ECharacterBodySpecifiedType)__Params->bodyType;
		ECharacterSlotSpecifiedType slotType = (ECharacterSlotSpecifiedType)__Params->slotType;
		string propertyName = FString.ToString((void*)(&__Params->propertyName));
		SetMaterialPropertyFloat_Implementation(bodyType, __Params->sectionIndex, slotType, propertyName, __Params->value);
	}

	protected unsafe override void __CPPCALL_SetMaterialPropertyColor_Implementation(__SetMaterialPropertyColor_FunctionParams* __Params)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		ECharacterBodySpecifiedType bodyType = (ECharacterBodySpecifiedType)__Params->bodyType;
		ECharacterSlotSpecifiedType slotType = (ECharacterSlotSpecifiedType)__Params->slotType;
		string propertyName = FString.ToString((void*)(&__Params->propertyName));
		SetMaterialPropertyColor_Implementation(bodyType, __Params->sectionIndex, slotType, propertyName, __Params->value);
	}

	protected unsafe override void __CPPCALL_SetMaterialPropertyFloatV2_Implementation(__SetMaterialPropertyFloatV2_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		EKuroCharBodySpecifiedType bodyType = (EKuroCharBodySpecifiedType)__Params->bodyType;
		EKuroCharSlotSpecifiedType slotType = (EKuroCharSlotSpecifiedType)__Params->slotType;
		EKuroCharMeshPart meshPart = (EKuroCharMeshPart)__Params->meshPart;
		SetMaterialPropertyFloatV2_Implementation(__Params->name, __Params->value, bodyType, slotType, meshPart);
	}

	protected unsafe override void __CPPCALL_AddFloatUpdateParamPermanentByIndexV2_Implementation(__AddFloatUpdateParamPermanentByIndexV2_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		AddFloatUpdateParamPermanentByIndexV2_Implementation(__Params->name, __Params->value, __Params->bodyName, __Params->materialIndex);
	}

	protected unsafe override void __CPPCALL_SetMaterialPropertyColorV2_Implementation(__SetMaterialPropertyColorV2_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		EKuroCharBodySpecifiedType bodyType = (EKuroCharBodySpecifiedType)__Params->bodyType;
		EKuroCharSlotSpecifiedType slotType = (EKuroCharSlotSpecifiedType)__Params->slotType;
		EKuroCharMeshPart meshPart = (EKuroCharMeshPart)__Params->meshPart;
		SetMaterialPropertyColorV2_Implementation(__Params->name, __Params->value, bodyType, slotType, meshPart);
	}

	protected unsafe override void __CPPCALL_SetMaterialReplaceV2_Implementation(__SetMaterialReplaceV2_FunctionParams* __Params)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UMaterialInterface orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInterface>(__Params->material);
		EKuroCharBodySpecifiedType bodyType = (EKuroCharBodySpecifiedType)__Params->bodyType;
		EKuroCharSlotSpecifiedType slotType = (EKuroCharSlotSpecifiedType)__Params->slotType;
		EKuroCharMeshPart meshPart = (EKuroCharMeshPart)__Params->meshPart;
		SetMaterialReplaceV2_Implementation(orCreateUObjectByNativePointer, bodyType, slotType, meshPart);
	}

	protected unsafe override void __CPPCALL_RemoveExternalMaterialReplaceV2_Implementation(__RemoveExternalMaterialReplaceV2_FunctionParams* __Params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		EKuroCharBodySpecifiedType bodyType = (EKuroCharBodySpecifiedType)__Params->bodyType;
		EKuroCharSlotSpecifiedType slotType = (EKuroCharSlotSpecifiedType)__Params->slotType;
		EKuroCharMeshPart meshPart = (EKuroCharMeshPart)__Params->meshPart;
		RemoveExternalMaterialReplaceV2_Implementation(bodyType, slotType, meshPart);
	}

	protected unsafe override void __CPPCALL_SetStarScarEnergy_Implementation(__SetStarScarEnergy_FunctionParams* __Params)
	{
		SetStarScarEnergy_Implementation(__Params->value);
	}

	protected unsafe override void __CPPCALL_SetCapsuleDither_Implementation(__SetCapsuleDither_FunctionParams* __Params)
	{
		SetCapsuleDither_Implementation(__Params->value);
	}

	protected unsafe override void __CPPCALL_SetDecalShadowEnabled_Implementation(__SetDecalShadowEnabled_FunctionParams* __Params)
	{
		SetDecalShadowEnabled_Implementation(__Params->enable);
	}

	protected override void __CPPCALL_DisableAllShadowByDecalShadowComponent_Implementation()
	{
		DisableAllShadowByDecalShadowComponent_Implementation();
	}

	protected unsafe override void __CPPCALL_SetShouldCastShadow_Implementation(__SetShouldCastShadow_FunctionParams* __Params)
	{
		SetShouldCastShadow_Implementation(__Params->castShadow);
	}

	protected unsafe override void __CPPCALL_SetEffectProgress_Implementation(__SetEffectProgress_FunctionParams* __Params)
	{
		SetEffectProgress_Implementation(__Params->progress, __Params->handleId);
	}

	protected unsafe override void __CPPCALL_SetEffectGroupProgress_Implementation(__SetEffectGroupProgress_FunctionParams* __Params)
	{
		SetEffectGroupProgress_Implementation(__Params->progress, __Params->groupHandleId);
	}

	protected override void __CPPCALL_RefreshMaterialController_Implementation()
	{
		RefreshMaterialController_Implementation();
	}

	protected override void __CPPCALL_Destroy_Implementation()
	{
		Destroy_Implementation();
	}

	protected override void __CPPCALL_OnFinalizedLevelSequence_Implementation()
	{
		OnFinalizedLevelSequence_Implementation();
	}

	protected unsafe override void __CPPCALL_ShouldTickAfterGoDown_Implementation(__ShouldTickAfterGoDown_FunctionParams* __Params)
	{
		__Params->__Result = ShouldTickAfterGoDown_Implementation();
	}

	protected override void __CPPCALL_ReceiveBeginPlay_Implementation()
	{
		base.ReceiveBeginPlay_Implementation();
	}

	protected unsafe override void __CPPCALL_ReceiveTick_Implementation(__ReceiveTick_FunctionParams* __Params)
	{
		base.ReceiveTick_Implementation(((__ReceiveTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected unsafe override void __CPPCALL_ReceiveSeqTick_Implementation(__ReceiveSeqTick_FunctionParams* __Params)
	{
		ReceiveSeqTick_Implementation(__Params->deltaSeconds);
	}
}
