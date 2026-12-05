using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerComponent")]
[UnrealStructLayout(640, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 640)]
public class UKuroMaterialControllerComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bInitTakeOver;

	public unsafe bool bInitTakeOver
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInitTakeOver);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInitTakeOver) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroMaterialControllerComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroMaterialControllerComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateEffects()
	{
		__UpdateEffects_Internal(NativePtr);
	}

	public void UnregisterEffectKey(FName KeyName)
	{
		__UnregisterEffectKey_Internal(NativePtr, KeyName);
	}

	public void SetUpdateForce(bool bInUpdateForce)
	{
		__SetUpdateForce_Internal(NativePtr, bInUpdateForce);
	}

	public void SetToonCustomStencilValue(int Value)
	{
		__SetToonCustomStencilValue_Internal(NativePtr, Value);
	}

	public void SetSkeletalMeshComponentUpdateGroup(FName BodyName, FName NewUpdateGroupId)
	{
		__SetSkeletalMeshComponentUpdateGroup_Internal(NativePtr, BodyName, NewUpdateGroupId);
	}

	public void SetInitTakeOver(bool InTakeOver)
	{
		__SetInitTakeOver_Internal(NativePtr, InTakeOver);
	}

	public void SetHandlePause(int HandleId, bool bPause)
	{
		__SetHandlePause_Internal(NativePtr, HandleId, bPause);
	}

	public void SetHandleLoop(int HandleId, bool bLoop, bool bSeekToEnd = false, int InstanceIndex = -1)
	{
		__SetHandleLoop_Internal(NativePtr, HandleId, bLoop, bSeekToEnd, InstanceIndex);
	}

	public void SetHandleEnabled(int HandleId, bool bEnabled)
	{
		__SetHandleEnabled_Internal(NativePtr, HandleId, bEnabled);
	}

	public unsafe void SetExternalMaterialReplaceCustom(UMaterialInterface? Mat, FName BodyName, EKuroCharSlotSpecifiedType SlotType, string CustomPartName)
	{
		FString CustomPartName2 = FString.AllocTemp(CustomPartName);
		__SetExternalMaterialReplaceCustom_Internal(NativePtr, Mat?.NativePtr ?? IntPtr.Zero, BodyName, SlotType, in CustomPartName2);
		FString.NativeDestruct(&CustomPartName2);
	}

	public void SetExternalMaterialReplaceCommon(UMaterialInterface? Mat, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType)
	{
		__SetExternalMaterialReplaceCommon_Internal(NativePtr, Mat?.NativePtr ?? IntPtr.Zero, BodyType, SlotType);
	}

	public void SetExternalMaterialReplaceByIndex(UMaterialInterface? Mat, FName BodyName, int MaterialIndex)
	{
		__SetExternalMaterialReplaceByIndex_Internal(NativePtr, Mat?.NativePtr ?? IntPtr.Zero, BodyName, MaterialIndex);
	}

	public void SetExternalMaterialReplace(UMaterialInterface? Mat, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart)
	{
		__SetExternalMaterialReplace_Internal(NativePtr, Mat?.NativePtr ?? IntPtr.Zero, BodyType, SlotType, MeshPart);
	}

	public void SetBaseMaterialByIndex(UMaterialInterface? Mat, FName BodyName, int MaterialIndex)
	{
		__SetBaseMaterialByIndex_Internal(NativePtr, Mat?.NativePtr ?? IntPtr.Zero, BodyName, MaterialIndex);
	}

	public void SetAllBodyNoWater(bool bNoWater)
	{
		__SetAllBodyNoWater_Internal(NativePtr, bNoWater);
	}

	public void SeekHandleFactor(int HandleId, float AbsoluteFactor)
	{
		__SeekHandleFactor_Internal(NativePtr, HandleId, AbsoluteFactor);
	}

	public void SeekFactor(float AbsoluteFactor, bool bIncludePaused = false)
	{
		__SeekFactor_Internal(NativePtr, AbsoluteFactor, bIncludePaused);
	}

	public void ResetAllBodyInfo()
	{
		__ResetAllBodyInfo_Internal(NativePtr);
	}

	public unsafe void RemoveTextureUpdateParamPermanentCustom(FName Name, FName BodyName, EKuroCharSlotSpecifiedType SlotType, string CustomPartName)
	{
		FString CustomPartName2 = FString.AllocTemp(CustomPartName);
		__RemoveTextureUpdateParamPermanentCustom_Internal(NativePtr, Name, BodyName, SlotType, in CustomPartName2);
		FString.NativeDestruct(&CustomPartName2);
	}

	public void RemoveTextureUpdateParamPermanentCommon(FName Name, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType)
	{
		__RemoveTextureUpdateParamPermanentCommon_Internal(NativePtr, Name, BodyType, SlotType);
	}

	public void RemoveTextureUpdateParamPermanentByIndex(FName Name, FName BodyName, int MaterialIndex)
	{
		__RemoveTextureUpdateParamPermanentByIndex_Internal(NativePtr, Name, BodyName, MaterialIndex);
	}

	public void RemoveTextureUpdateParamPermanent(FName Name, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart)
	{
		__RemoveTextureUpdateParamPermanent_Internal(NativePtr, Name, BodyType, SlotType, MeshPart);
	}

	public void RemoveSkeletalMeshComponent(FName BodyName)
	{
		__RemoveSkeletalMeshComponent_Internal(NativePtr, BodyName);
	}

	public unsafe void RemoveFloatUpdateParamPermanentCustom(FName Name, FName BodyName, EKuroCharSlotSpecifiedType SlotType, string CustomPartName)
	{
		FString CustomPartName2 = FString.AllocTemp(CustomPartName);
		__RemoveFloatUpdateParamPermanentCustom_Internal(NativePtr, Name, BodyName, SlotType, in CustomPartName2);
		FString.NativeDestruct(&CustomPartName2);
	}

	public void RemoveFloatUpdateParamPermanentCommon(FName Name, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType)
	{
		__RemoveFloatUpdateParamPermanentCommon_Internal(NativePtr, Name, BodyType, SlotType);
	}

	public void RemoveFloatUpdateParamPermanentByIndex(FName Name, FName BodyName, int MaterialIndex)
	{
		__RemoveFloatUpdateParamPermanentByIndex_Internal(NativePtr, Name, BodyName, MaterialIndex);
	}

	public void RemoveFloatUpdateParamPermanent(FName Name, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart)
	{
		__RemoveFloatUpdateParamPermanent_Internal(NativePtr, Name, BodyType, SlotType, MeshPart);
	}

	public void RemoveExternalOutlineStencilTestRefCount(EKuroCharBodySpecifiedType BodyType)
	{
		__RemoveExternalOutlineStencilTestRefCount_Internal(NativePtr, BodyType);
	}

	public unsafe void RemoveExternalMaterialReplaceCustom(FName BodyName, EKuroCharSlotSpecifiedType SlotType, string CustomPartName)
	{
		FString CustomPartName2 = FString.AllocTemp(CustomPartName);
		__RemoveExternalMaterialReplaceCustom_Internal(NativePtr, BodyName, SlotType, in CustomPartName2);
		FString.NativeDestruct(&CustomPartName2);
	}

	public void RemoveExternalMaterialReplaceCommon(EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType)
	{
		__RemoveExternalMaterialReplaceCommon_Internal(NativePtr, BodyType, SlotType);
	}

	public void RemoveExternalMaterialReplaceByIndex(FName BodyName, int MaterialIndex)
	{
		__RemoveExternalMaterialReplaceByIndex_Internal(NativePtr, BodyName, MaterialIndex);
	}

	public void RemoveExternalMaterialReplace(EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart)
	{
		__RemoveExternalMaterialReplace_Internal(NativePtr, BodyType, SlotType, MeshPart);
	}

	public void RemoveExternalBattleRefCount(EKuroCharBodySpecifiedType BodyType)
	{
		__RemoveExternalBattleRefCount_Internal(NativePtr, BodyType);
	}

	public void RemoveExternalBattleMaskRefCount(EKuroCharBodySpecifiedType BodyType)
	{
		__RemoveExternalBattleMaskRefCount_Internal(NativePtr, BodyType);
	}

	public void RemoveExternalAlphaTestRefCount(EKuroCharBodySpecifiedType BodyType)
	{
		__RemoveExternalAlphaTestRefCount_Internal(NativePtr, BodyType);
	}

	public void RemoveEffect(int HandleId, int InstanceIndex = -1)
	{
		__RemoveEffect_Internal(NativePtr, HandleId, InstanceIndex);
	}

	public TArray<int> RemoveDeadEffects()
	{
		return new TArray<int>(__RemoveDeadEffects_Internal(NativePtr), null);
	}

	public unsafe void RemoveColorUpdateParamPermanentCustom(FName Name, FName BodyName, EKuroCharSlotSpecifiedType SlotType, string CustomPartName)
	{
		FString CustomPartName2 = FString.AllocTemp(CustomPartName);
		__RemoveColorUpdateParamPermanentCustom_Internal(NativePtr, Name, BodyName, SlotType, in CustomPartName2);
		FString.NativeDestruct(&CustomPartName2);
	}

	public void RemoveColorUpdateParamPermanentCommon(FName Name, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType)
	{
		__RemoveColorUpdateParamPermanentCommon_Internal(NativePtr, Name, BodyType, SlotType);
	}

	public void RemoveColorUpdateParamPermanentByIndex(FName Name, FName BodyName, int MaterialIndex)
	{
		__RemoveColorUpdateParamPermanentByIndex_Internal(NativePtr, Name, BodyName, MaterialIndex);
	}

	public void RemoveColorUpdateParamPermanent(FName Name, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart)
	{
		__RemoveColorUpdateParamPermanent_Internal(NativePtr, Name, BodyType, SlotType, MeshPart);
	}

	public TArray<int> RemoveAllUnloopedEffects()
	{
		return new TArray<int>(__RemoveAllUnloopedEffects_Internal(NativePtr), null);
	}

	public void RemoveAllEffects(int InstanceIndex = -1)
	{
		__RemoveAllEffects_Internal(NativePtr, InstanceIndex);
	}

	public void RegisterPreBodyInfoRuntimeInitEvent(in FKuroMaterialControllerPreBodyInfoRuntimeReInit? Event)
	{
		__RegisterPreBodyInfoRuntimeInitEvent_Internal(NativePtr, Event?.NativePtr ?? 0);
	}

	public void RegisterPostBodyInfoRuntimeInitEvent(in FKuroMaterialControllerPostBodyInfoRuntimeReInit? Event)
	{
		__RegisterPostBodyInfoRuntimeInitEvent_Internal(NativePtr, Event?.NativePtr ?? 0);
	}

	public void RegisterEffectKey(FName KeyName, int HandleId)
	{
		__RegisterEffectKey_Internal(NativePtr, KeyName, HandleId);
	}

	public void RefreshFilter(int HandleId)
	{
		__RefreshFilter_Internal(NativePtr, HandleId);
	}

	public void PostComponentsVisibilityChanged()
	{
		__PostComponentsVisibilityChanged_Internal(NativePtr);
	}

	public void MarkForceUpdateAllOnce()
	{
		__MarkForceUpdateAllOnce_Internal(NativePtr);
	}

	public void ManualTick(float DeltaSeconds, bool bIncludePaused = false, bool bIncludeNewEffects = true, float LogicalTimeDilation = 1f)
	{
		__ManualTick_Internal(NativePtr, DeltaSeconds, bIncludePaused, bIncludeNewEffects, LogicalTimeDilation);
	}

	public void InitFromOwner()
	{
		__InitFromOwner_Internal(NativePtr);
	}

	public bool HasSkeletalMeshComponentName(FName BodyName)
	{
		return __HasSkeletalMeshComponentName_Internal(NativePtr, BodyName);
	}

	public bool HasSkeletalMeshComponent(USkeletalMeshComponent? SkeletalMeshComponent)
	{
		return __HasSkeletalMeshComponent_Internal(NativePtr, SkeletalMeshComponent?.NativePtr ?? IntPtr.Zero);
	}

	public FName GetSkeletalMeshComponentBodyName(USkeletalMeshComponent? SkeletalMeshComponent)
	{
		return __GetSkeletalMeshComponentBodyName_Internal(NativePtr, SkeletalMeshComponent?.NativePtr ?? IntPtr.Zero);
	}

	public USkeletalMeshComponent? GetRegisteredSkeletalMeshComponent(FName BodyName)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__GetRegisteredSkeletalMeshComponent_Internal(NativePtr, BodyName));
	}

	public TArray<float> GetInstanceUpdateParams(int InstanceIndex = -1)
	{
		return new TArray<float>(__GetInstanceUpdateParams_Internal(NativePtr, InstanceIndex), null);
	}

	public bool GetHandleLoop(int HandleId, int InstanceIndex = -1)
	{
		return __GetHandleLoop_Internal(NativePtr, HandleId, InstanceIndex);
	}

	public int GetEffectKey(FName KeyName)
	{
		return __GetEffectKey_Internal(NativePtr, KeyName);
	}

	public float GetBodyOpacity()
	{
		return __GetBodyOpacity_Internal(NativePtr);
	}

	public bool GetAnyUnloopEffect()
	{
		return __GetAnyUnloopEffect_Internal(NativePtr);
	}

	public TArray<FName> GetAllRegisteredBodyNames()
	{
		return new TArray<FName>(__GetAllRegisteredBodyNames_Internal(NativePtr), null);
	}

	public TArray<int> GetAllInstanceUpdateParamIndices()
	{
		return new TArray<int>(__GetAllInstanceUpdateParamIndices_Internal(NativePtr), null);
	}

	public TArray<int> GetAllHandles(int InstanceIndex = -1)
	{
		return new TArray<int>(__GetAllHandles_Internal(NativePtr, InstanceIndex), null);
	}

	public bool CheckInit()
	{
		return __CheckInit_Internal(NativePtr);
	}

	public unsafe void AddTextureUpdateParamPermanentCustom(FName Name, UTexture? Value, FName BodyName, EKuroCharSlotSpecifiedType SlotType, string CustomPartName)
	{
		FString CustomPartName2 = FString.AllocTemp(CustomPartName);
		__AddTextureUpdateParamPermanentCustom_Internal(NativePtr, Name, Value?.NativePtr ?? IntPtr.Zero, BodyName, SlotType, in CustomPartName2);
		FString.NativeDestruct(&CustomPartName2);
	}

	public void AddTextureUpdateParamPermanentCommon(FName Name, UTexture? Value, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType)
	{
		__AddTextureUpdateParamPermanentCommon_Internal(NativePtr, Name, Value?.NativePtr ?? IntPtr.Zero, BodyType, SlotType);
	}

	public void AddTextureUpdateParamPermanentByIndex(FName Name, UTexture? Value, FName BodyName, int MaterialIndex)
	{
		__AddTextureUpdateParamPermanentByIndex_Internal(NativePtr, Name, Value?.NativePtr ?? IntPtr.Zero, BodyName, MaterialIndex);
	}

	public void AddTextureUpdateParamPermanent(FName Name, UTexture? Value, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart)
	{
		__AddTextureUpdateParamPermanent_Internal(NativePtr, Name, Value?.NativePtr ?? IntPtr.Zero, BodyType, SlotType, MeshPart);
	}

	public void AddSkeletalMeshComponent(USkeletalMeshComponent? SkeletalMeshComponent, FName BodyName, bool bUseEmptyMaterial = false)
	{
		__AddSkeletalMeshComponent_Internal(NativePtr, SkeletalMeshComponent?.NativePtr ?? IntPtr.Zero, BodyName, bUseEmptyMaterial);
	}

	public static UKuroMaterialControllerComponent? AddOrGetMaterialControllerComponentFromActorWithoutInit(AActor? Actor)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroMaterialControllerComponent>(__AddOrGetMaterialControllerComponentFromActorWithoutInit_Internal(Actor?.NativePtr ?? IntPtr.Zero));
	}

	public static UKuroMaterialControllerComponent? AddOrGetMaterialControllerComponentFromActor(AActor? Actor)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroMaterialControllerComponent>(__AddOrGetMaterialControllerComponentFromActor_Internal(Actor?.NativePtr ?? IntPtr.Zero));
	}

	public unsafe void AddFloatUpdateParamPermanentCustom(FName Name, float Value, FName BodyName, EKuroCharSlotSpecifiedType SlotType, string CustomPartName)
	{
		FString CustomPartName2 = FString.AllocTemp(CustomPartName);
		__AddFloatUpdateParamPermanentCustom_Internal(NativePtr, Name, Value, BodyName, SlotType, in CustomPartName2);
		FString.NativeDestruct(&CustomPartName2);
	}

	public void AddFloatUpdateParamPermanentCommon(FName Name, float Value, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType)
	{
		__AddFloatUpdateParamPermanentCommon_Internal(NativePtr, Name, Value, BodyType, SlotType);
	}

	public void AddFloatUpdateParamPermanentByIndex(FName Name, float Value, FName BodyName, int MaterialIndex)
	{
		__AddFloatUpdateParamPermanentByIndex_Internal(NativePtr, Name, Value, BodyName, MaterialIndex);
	}

	public void AddFloatUpdateParamPermanent(FName Name, float Value, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart)
	{
		__AddFloatUpdateParamPermanent_Internal(NativePtr, Name, Value, BodyType, SlotType, MeshPart);
	}

	public void AddExternalOutlineStencilTestRefCount(EKuroCharBodySpecifiedType BodyType)
	{
		__AddExternalOutlineStencilTestRefCount_Internal(NativePtr, BodyType);
	}

	public void AddExternalBattleRefCount(EKuroCharBodySpecifiedType BodyType)
	{
		__AddExternalBattleRefCount_Internal(NativePtr, BodyType);
	}

	public void AddExternalBattleMaskRefCount(EKuroCharBodySpecifiedType BodyType)
	{
		__AddExternalBattleMaskRefCount_Internal(NativePtr, BodyType);
	}

	public void AddExternalAlphaTestRefCount(EKuroCharBodySpecifiedType BodyType)
	{
		__AddExternalAlphaTestRefCount_Internal(NativePtr, BodyType);
	}

	public int AddEffect_Ex(UKuroMaterialControllerDataAsset? DataAsset, bool bLoop = true, bool bPause = false, USkeletalMeshComponent? AnimObject = null, bool bHiddenOnRemove = false, int InstanceIndex = -1)
	{
		return __AddEffect_Ex_Internal(NativePtr, DataAsset?.NativePtr ?? IntPtr.Zero, bLoop, bPause, AnimObject?.NativePtr ?? IntPtr.Zero, bHiddenOnRemove, InstanceIndex);
	}

	public int AddEffect(UKuroMaterialControllerDataAsset? DataAsset, bool bLoop = true, bool bPause = false, USkeletalMeshComponent? AnimObject = null, bool bHiddenOnRemove = false, int InstanceIndex = -1)
	{
		return __AddEffect_Internal(NativePtr, DataAsset?.NativePtr ?? IntPtr.Zero, bLoop, bPause, AnimObject?.NativePtr ?? IntPtr.Zero, bHiddenOnRemove, InstanceIndex);
	}

	public unsafe void AddColorUpdateParamPermanentCustom(FName Name, FLinearColor Value, FName BodyName, EKuroCharSlotSpecifiedType SlotType, string CustomPartName)
	{
		FString CustomPartName2 = FString.AllocTemp(CustomPartName);
		__AddColorUpdateParamPermanentCustom_Internal(NativePtr, Name, Value, BodyName, SlotType, in CustomPartName2);
		FString.NativeDestruct(&CustomPartName2);
	}

	public void AddColorUpdateParamPermanentCommon(FName Name, FLinearColor Value, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType)
	{
		__AddColorUpdateParamPermanentCommon_Internal(NativePtr, Name, Value, BodyType, SlotType);
	}

	public void AddColorUpdateParamPermanentByIndex(FName Name, FLinearColor Value, FName BodyName, int MaterialIndex)
	{
		__AddColorUpdateParamPermanentByIndex_Internal(NativePtr, Name, Value, BodyName, MaterialIndex);
	}

	public void AddColorUpdateParamPermanent(FName Name, FLinearColor Value, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart)
	{
		__AddColorUpdateParamPermanent_Internal(NativePtr, Name, Value, BodyType, SlotType, MeshPart);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateEffects_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterEffectKey_Internal(nint @this, FName KeyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUpdateForce_Internal(nint @this, bool bInUpdateForce);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonCustomStencilValue_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSkeletalMeshComponentUpdateGroup_Internal(nint @this, FName BodyName, FName NewUpdateGroupId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInitTakeOver_Internal(nint @this, bool InTakeOver);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHandlePause_Internal(nint @this, int HandleId, bool bPause);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHandleLoop_Internal(nint @this, int HandleId, bool bLoop, bool bSeekToEnd, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHandleEnabled_Internal(nint @this, int HandleId, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetExternalMaterialReplaceCustom_Internal(nint @this, nint Mat, FName BodyName, EKuroCharSlotSpecifiedType SlotType, in FString CustomPartName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetExternalMaterialReplaceCommon_Internal(nint @this, nint Mat, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetExternalMaterialReplaceByIndex_Internal(nint @this, nint Mat, FName BodyName, int MaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetExternalMaterialReplace_Internal(nint @this, nint Mat, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBaseMaterialByIndex_Internal(nint @this, nint Mat, FName BodyName, int MaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllBodyNoWater_Internal(nint @this, bool bNoWater);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SeekHandleFactor_Internal(nint @this, int HandleId, float AbsoluteFactor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SeekFactor_Internal(nint @this, float AbsoluteFactor, bool bIncludePaused);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetAllBodyInfo_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveTextureUpdateParamPermanentCustom_Internal(nint @this, FName Name, FName BodyName, EKuroCharSlotSpecifiedType SlotType, in FString CustomPartName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveTextureUpdateParamPermanentCommon_Internal(nint @this, FName Name, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveTextureUpdateParamPermanentByIndex_Internal(nint @this, FName Name, FName BodyName, int MaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveTextureUpdateParamPermanent_Internal(nint @this, FName Name, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveSkeletalMeshComponent_Internal(nint @this, FName BodyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveFloatUpdateParamPermanentCustom_Internal(nint @this, FName Name, FName BodyName, EKuroCharSlotSpecifiedType SlotType, in FString CustomPartName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveFloatUpdateParamPermanentCommon_Internal(nint @this, FName Name, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveFloatUpdateParamPermanentByIndex_Internal(nint @this, FName Name, FName BodyName, int MaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveFloatUpdateParamPermanent_Internal(nint @this, FName Name, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveExternalOutlineStencilTestRefCount_Internal(nint @this, EKuroCharBodySpecifiedType BodyType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveExternalMaterialReplaceCustom_Internal(nint @this, FName BodyName, EKuroCharSlotSpecifiedType SlotType, in FString CustomPartName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveExternalMaterialReplaceCommon_Internal(nint @this, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveExternalMaterialReplaceByIndex_Internal(nint @this, FName BodyName, int MaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveExternalMaterialReplace_Internal(nint @this, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveExternalBattleRefCount_Internal(nint @this, EKuroCharBodySpecifiedType BodyType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveExternalBattleMaskRefCount_Internal(nint @this, EKuroCharBodySpecifiedType BodyType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveExternalAlphaTestRefCount_Internal(nint @this, EKuroCharBodySpecifiedType BodyType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveEffect_Internal(nint @this, int HandleId, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RemoveDeadEffects_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveColorUpdateParamPermanentCustom_Internal(nint @this, FName Name, FName BodyName, EKuroCharSlotSpecifiedType SlotType, in FString CustomPartName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveColorUpdateParamPermanentCommon_Internal(nint @this, FName Name, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveColorUpdateParamPermanentByIndex_Internal(nint @this, FName Name, FName BodyName, int MaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveColorUpdateParamPermanent_Internal(nint @this, FName Name, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RemoveAllUnloopedEffects_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveAllEffects_Internal(nint @this, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterPreBodyInfoRuntimeInitEvent_Internal(nint @this, nint Event);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterPostBodyInfoRuntimeInitEvent_Internal(nint @this, nint Event);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterEffectKey_Internal(nint @this, FName KeyName, int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshFilter_Internal(nint @this, int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostComponentsVisibilityChanged_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MarkForceUpdateAllOnce_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ManualTick_Internal(nint @this, float DeltaSeconds, bool bIncludePaused, bool bIncludeNewEffects, float LogicalTimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitFromOwner_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasSkeletalMeshComponentName_Internal(nint @this, FName BodyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasSkeletalMeshComponent_Internal(nint @this, nint SkeletalMeshComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetSkeletalMeshComponentBodyName_Internal(nint @this, nint SkeletalMeshComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRegisteredSkeletalMeshComponent_Internal(nint @this, FName BodyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInstanceUpdateParams_Internal(nint @this, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetHandleLoop_Internal(nint @this, int HandleId, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetEffectKey_Internal(nint @this, FName KeyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetBodyOpacity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAnyUnloopEffect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAllRegisteredBodyNames_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAllInstanceUpdateParamIndices_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAllHandles_Internal(nint @this, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CheckInit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddTextureUpdateParamPermanentCustom_Internal(nint @this, FName Name, nint Value, FName BodyName, EKuroCharSlotSpecifiedType SlotType, in FString CustomPartName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddTextureUpdateParamPermanentCommon_Internal(nint @this, FName Name, nint Value, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddTextureUpdateParamPermanentByIndex_Internal(nint @this, FName Name, nint Value, FName BodyName, int MaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddTextureUpdateParamPermanent_Internal(nint @this, FName Name, nint Value, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddSkeletalMeshComponent_Internal(nint @this, nint SkeletalMeshComponent, FName BodyName, bool bUseEmptyMaterial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddOrGetMaterialControllerComponentFromActorWithoutInit_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddOrGetMaterialControllerComponentFromActor_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddFloatUpdateParamPermanentCustom_Internal(nint @this, FName Name, float Value, FName BodyName, EKuroCharSlotSpecifiedType SlotType, in FString CustomPartName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddFloatUpdateParamPermanentCommon_Internal(nint @this, FName Name, float Value, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddFloatUpdateParamPermanentByIndex_Internal(nint @this, FName Name, float Value, FName BodyName, int MaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddFloatUpdateParamPermanent_Internal(nint @this, FName Name, float Value, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddExternalOutlineStencilTestRefCount_Internal(nint @this, EKuroCharBodySpecifiedType BodyType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddExternalBattleRefCount_Internal(nint @this, EKuroCharBodySpecifiedType BodyType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddExternalBattleMaskRefCount_Internal(nint @this, EKuroCharBodySpecifiedType BodyType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddExternalAlphaTestRefCount_Internal(nint @this, EKuroCharBodySpecifiedType BodyType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AddEffect_Ex_Internal(nint @this, nint DataAsset, bool bLoop, bool bPause, nint AnimObject, bool bHiddenOnRemove, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AddEffect_Internal(nint @this, nint DataAsset, bool bLoop, bool bPause, nint AnimObject, bool bHiddenOnRemove, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddColorUpdateParamPermanentCustom_Internal(nint @this, FName Name, FLinearColor Value, FName BodyName, EKuroCharSlotSpecifiedType SlotType, in FString CustomPartName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddColorUpdateParamPermanentCommon_Internal(nint @this, FName Name, FLinearColor Value, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddColorUpdateParamPermanentByIndex_Internal(nint @this, FName Name, FLinearColor Value, FName BodyName, int MaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddColorUpdateParamPermanent_Internal(nint @this, FName Name, FLinearColor Value, EKuroCharBodySpecifiedType BodyType, EKuroCharSlotSpecifiedType SlotType, EKuroCharMeshPart MeshPart);

	static UKuroMaterialControllerComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerComponent");
	}

	protected UKuroMaterialControllerComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
