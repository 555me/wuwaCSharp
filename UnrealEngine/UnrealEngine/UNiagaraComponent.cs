#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Niagara.NiagaraComponent")]
[UnrealStructLayout(2512, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2512)]
public class UNiagaraComponent : UFXSystemComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Niagara.NiagaraComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Asset;

	internal static int __PropertyOffset_bForceSolo;

	internal static byte __PropertyMask_bForceSolo;

	internal static int __PropertyOffset_bEnableGpuComputeDebug;

	internal static byte __PropertyMask_bEnableGpuComputeDebug;

	internal static int __PropertyOffset_bAllowSystemWarmup;

	internal static int __PropertyOffset_DesiredAgeOverride;

	internal static int __PropertyOffset_bAutoDestroy;

	internal static byte __PropertyMask_bAutoDestroy;

	internal static int __PropertyOffset_bRenderingEnabled;

	internal static byte __PropertyMask_bRenderingEnabled;

	internal static int __PropertyOffset_RuntimeEffectType;

	internal static int __PropertyOffset_bAutoManageAttachment;

	internal static byte __PropertyMask_bAutoManageAttachment;

	internal static int __PropertyOffset_bAutoAttachWeldSimulatedBodies;

	internal static byte __PropertyMask_bAutoAttachWeldSimulatedBodies;

	internal static int __PropertyOffset_MaxTimeBeforeForceUpdateTransform;

	internal static int __PropertyOffset_NiagaraEffectType;

	internal static int __PropertyOffset_KuroGlobalScale;

	internal static int __PropertyOffset_KuroGlobalColor;

	internal static int __PropertyOffset_KuroGlobalAlpha;

	internal static int __PropertyOffset_bAllowOcclusionCulling;

	internal static byte __PropertyMask_bAllowOcclusionCulling;

	internal static int __PropertyOffset_OnSystemInstancePausedDelegate;

	private FOnSystemInstancePaused? _OnSystemInstancePausedDelegate;

	internal static int __PropertyOffset_OnSystemFinished;

	private FOnNiagaraSystemFinished? _OnSystemFinished;

	internal static int __PropertyOffset_AutoAttachParent;

	internal static int __PropertyOffset_AutoAttachSocketName;

	internal static int __PropertyOffset_AutoAttachLocationRule;

	internal static int __PropertyOffset_AutoAttachRotationRule;

	internal static int __PropertyOffset_AutoAttachScaleRule;

	public unsafe UNiagaraSystem? Asset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraSystem>((void**)(NativePtr + __PropertyOffset_Asset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Asset), value);
		}
	}

	public unsafe bool bForceSolo
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceSolo) & __PropertyMask_bForceSolo) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceSolo) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceSolo) & ~__PropertyMask_bForceSolo) | (value ? __PropertyMask_bForceSolo : 0));
		}
	}

	public unsafe bool bEnableGpuComputeDebug
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableGpuComputeDebug) & __PropertyMask_bEnableGpuComputeDebug) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableGpuComputeDebug) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableGpuComputeDebug) & ~__PropertyMask_bEnableGpuComputeDebug) | (value ? __PropertyMask_bEnableGpuComputeDebug : 0));
		}
	}

	public unsafe bool bAllowSystemWarmup
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllowSystemWarmup);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllowSystemWarmup) = value;
		}
	}

	public unsafe float DesiredAgeOverride
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DesiredAgeOverride);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DesiredAgeOverride) = value;
		}
	}

	public unsafe bool bAutoDestroy
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoDestroy) & __PropertyMask_bAutoDestroy) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoDestroy) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoDestroy) & ~__PropertyMask_bAutoDestroy) | (value ? __PropertyMask_bAutoDestroy : 0));
		}
	}

	public unsafe bool bRenderingEnabled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderingEnabled) & __PropertyMask_bRenderingEnabled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderingEnabled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderingEnabled) & ~__PropertyMask_bRenderingEnabled) | (value ? __PropertyMask_bRenderingEnabled : 0));
		}
	}

	public unsafe UNiagaraEffectType? RuntimeEffectType
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraEffectType>((void**)(NativePtr + __PropertyOffset_RuntimeEffectType));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RuntimeEffectType), value);
		}
	}

	public unsafe bool bAutoManageAttachment
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoManageAttachment) & __PropertyMask_bAutoManageAttachment) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoManageAttachment) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoManageAttachment) & ~__PropertyMask_bAutoManageAttachment) | (value ? __PropertyMask_bAutoManageAttachment : 0));
		}
	}

	public unsafe bool bAutoAttachWeldSimulatedBodies
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoAttachWeldSimulatedBodies) & __PropertyMask_bAutoAttachWeldSimulatedBodies) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoAttachWeldSimulatedBodies) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoAttachWeldSimulatedBodies) & ~__PropertyMask_bAutoAttachWeldSimulatedBodies) | (value ? __PropertyMask_bAutoAttachWeldSimulatedBodies : 0));
		}
	}

	public unsafe float MaxTimeBeforeForceUpdateTransform
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxTimeBeforeForceUpdateTransform);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxTimeBeforeForceUpdateTransform) = value;
		}
	}

	public unsafe int NiagaraEffectType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NiagaraEffectType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NiagaraEffectType) = value;
		}
	}

	public unsafe float KuroGlobalScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroGlobalScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroGlobalScale) = value;
		}
	}

	public unsafe FLinearColor KuroGlobalColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_KuroGlobalColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_KuroGlobalColor) = value;
		}
	}

	public unsafe float KuroGlobalAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroGlobalAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroGlobalAlpha) = value;
		}
	}

	public unsafe bool bAllowOcclusionCulling
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowOcclusionCulling) & __PropertyMask_bAllowOcclusionCulling) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowOcclusionCulling) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowOcclusionCulling) & ~__PropertyMask_bAllowOcclusionCulling) | (value ? __PropertyMask_bAllowOcclusionCulling : 0));
		}
	}

	public FOnSystemInstancePaused OnSystemInstancePausedDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnSystemInstancePausedDelegate ?? (_OnSystemInstancePausedDelegate = new FOnSystemInstancePaused(NativePtr + __PropertyOffset_OnSystemInstancePausedDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSystemInstancePausedDelegate, value?.NativePtr ?? 0);
		}
	}

	public FOnNiagaraSystemFinished OnSystemFinished
	{
		get
		{
			FastCheckIsValid();
			return _OnSystemFinished ?? (_OnSystemFinished = new FOnNiagaraSystemFinished(NativePtr + __PropertyOffset_OnSystemFinished, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSystemFinished, value?.NativePtr ?? 0);
		}
	}

	public unsafe TWeakObjectPtr<USceneComponent> AutoAttachParent
	{
		get
		{
			return *(TWeakObjectPtr<USceneComponent>*)(NativePtr + __PropertyOffset_AutoAttachParent);
		}
		set
		{
			*(TWeakObjectPtr<USceneComponent>*)(NativePtr + __PropertyOffset_AutoAttachParent) = value;
		}
	}

	public unsafe FName AutoAttachSocketName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_AutoAttachSocketName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_AutoAttachSocketName) = value;
		}
	}

	public unsafe EAttachmentRule AutoAttachLocationRule
	{
		get
		{
			return *(EAttachmentRule*)(NativePtr + __PropertyOffset_AutoAttachLocationRule);
		}
		set
		{
			*(EAttachmentRule*)(NativePtr + __PropertyOffset_AutoAttachLocationRule) = value;
		}
	}

	public unsafe EAttachmentRule AutoAttachRotationRule
	{
		get
		{
			return *(EAttachmentRule*)(NativePtr + __PropertyOffset_AutoAttachRotationRule);
		}
		set
		{
			*(EAttachmentRule*)(NativePtr + __PropertyOffset_AutoAttachRotationRule) = value;
		}
	}

	public unsafe EAttachmentRule AutoAttachScaleRule
	{
		get
		{
			return *(EAttachmentRule*)(NativePtr + __PropertyOffset_AutoAttachScaleRule);
		}
		set
		{
			*(EAttachmentRule*)(NativePtr + __PropertyOffset_AutoAttachScaleRule) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UNiagaraComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UNiagaraComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetVisibleInRayTracing(bool NewValue)
	{
		__SetVisibleInRayTracing_Internal(NativePtr, NewValue);
	}

	public unsafe void SetVariableVec4(FName InVariableName, in FVector4 InValue)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InValue;
		__SetVariableVec4_Internal(NativePtr, InVariableName, in reference);
	}

	public void SetVariableVec3(FName InVariableName, FVector InValue)
	{
		__SetVariableVec3_Internal(NativePtr, InVariableName, InValue);
	}

	public void SetVariableVec2(FName InVariableName, FVector2D InValue)
	{
		__SetVariableVec2_Internal(NativePtr, InVariableName, InValue);
	}

	public void SetVariableTypedObject(FName InVariableName, UClassStackOnlyPtr TypeClass, UObject? Object)
	{
		__SetVariableTypedObject_Internal(NativePtr, InVariableName, TypeClass._NativePtr, Object?.NativePtr ?? IntPtr.Zero);
	}

	public void SetVariableTextureRenderTarget(FName InVariableName, UTextureRenderTarget? TextureRenderTarget)
	{
		__SetVariableTextureRenderTarget_Internal(NativePtr, InVariableName, TextureRenderTarget?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe void SetVariableQuat(FName InVariableName, in FQuat InValue)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InValue;
		__SetVariableQuat_Internal(NativePtr, InVariableName, in reference);
	}

	public void SetVariableObject(FName InVariableName, UObject? Object)
	{
		__SetVariableObject_Internal(NativePtr, InVariableName, Object?.NativePtr ?? IntPtr.Zero);
	}

	public void SetVariableMaterial(FName InVariableName, UMaterialInterface? Object)
	{
		__SetVariableMaterial_Internal(NativePtr, InVariableName, Object?.NativePtr ?? IntPtr.Zero);
	}

	public void SetVariableLinearColor(FName InVariableName, in FLinearColor InValue)
	{
		__SetVariableLinearColor_Internal(NativePtr, InVariableName, in InValue);
	}

	public void SetVariableInt(FName InVariableName, int InValue)
	{
		__SetVariableInt_Internal(NativePtr, InVariableName, InValue);
	}

	public void SetVariableFloat(FName InVariableName, float InValue)
	{
		__SetVariableFloat_Internal(NativePtr, InVariableName, InValue);
	}

	public void SetVariableBool(FName InVariableName, bool InValue)
	{
		__SetVariableBool_Internal(NativePtr, InVariableName, InValue);
	}

	public void SetVariableActor(FName InVariableName, AActor? Actor)
	{
		__SetVariableActor_Internal(NativePtr, InVariableName, Actor?.NativePtr ?? IntPtr.Zero);
	}

	public void SetTickTimeDilation(float InTimeDilation)
	{
		__SetTickTimeDilation_Internal(NativePtr, InTimeDilation);
	}

	public void SetSeekDelta(float InSeekDelta)
	{
		__SetSeekDelta_Internal(NativePtr, InSeekDelta);
	}

	public void SetRuntimeEffectType(UNiagaraEffectType? EffectType)
	{
		__SetRuntimeEffectType_Internal(NativePtr, EffectType?.NativePtr ?? IntPtr.Zero);
	}

	public void SetRenderingEnabled(bool bInRenderingEnabled)
	{
		__SetRenderingEnabled_Internal(NativePtr, bInRenderingEnabled);
	}

	public void SetPreviewLODDistance(bool bEnablePreviewLODDistance, float PreviewLODDistance)
	{
		__SetPreviewLODDistance_Internal(NativePtr, bEnablePreviewLODDistance, PreviewLODDistance);
	}

	public void SetPaused(bool bInPaused, bool bNotify = true)
	{
		__SetPaused_Internal(NativePtr, bInPaused, bNotify);
	}

	public unsafe void SetNiagaraVariableVec4(string InVariableName, in FVector4 InValue)
	{
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InValue;
		__SetNiagaraVariableVec4_Internal(NativePtr, in InVariableName2, in reference);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetNiagaraVariableVec3(string InVariableName, FVector InValue)
	{
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__SetNiagaraVariableVec3_Internal(NativePtr, in InVariableName2, InValue);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetNiagaraVariableVec2(string InVariableName, FVector2D InValue)
	{
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__SetNiagaraVariableVec2_Internal(NativePtr, in InVariableName2, InValue);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetNiagaraVariableQuat(string InVariableName, in FQuat InValue)
	{
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InValue;
		__SetNiagaraVariableQuat_Internal(NativePtr, in InVariableName2, in reference);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetNiagaraVariableObject(string InVariableName, UObject? Object)
	{
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__SetNiagaraVariableObject_Internal(NativePtr, in InVariableName2, Object?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetNiagaraVariableLinearColor(string InVariableName, in FLinearColor InValue)
	{
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__SetNiagaraVariableLinearColor_Internal(NativePtr, in InVariableName2, in InValue);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetNiagaraVariableInt(string InVariableName, int InValue)
	{
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__SetNiagaraVariableInt_Internal(NativePtr, in InVariableName2, InValue);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetNiagaraVariableFloat(string InVariableName, float InValue)
	{
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__SetNiagaraVariableFloat_Internal(NativePtr, in InVariableName2, InValue);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetNiagaraVariableBool(string InVariableName, bool InValue)
	{
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__SetNiagaraVariableBool_Internal(NativePtr, in InVariableName2, InValue);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetNiagaraVariableActor(string InVariableName, AActor? Actor)
	{
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__SetNiagaraVariableActor_Internal(NativePtr, in InVariableName2, Actor?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&InVariableName2);
	}

	public void SetMaxSimTime(float InMaxTime)
	{
		__SetMaxSimTime_Internal(NativePtr, InMaxTime);
	}

	public void SetMaterialUseLocalTime(bool InUseLocalTime)
	{
		__SetMaterialUseLocalTime_Internal(NativePtr, InUseLocalTime);
	}

	public void SetLockDesiredAgeDeltaTimeToSeekDelta(bool bLock)
	{
		__SetLockDesiredAgeDeltaTimeToSeekDelta_Internal(NativePtr, bLock);
	}

	public unsafe void SetKuroNiagaraEmitterVectorParam(string InEmitterName, string InVariableName, FVector4 InVector)
	{
		FString InEmitterName2 = FString.AllocTemp(InEmitterName);
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InVector;
		__SetKuroNiagaraEmitterVectorParam_Internal(NativePtr, in InEmitterName2, in InVariableName2, in reference);
		FString.NativeDestruct(&InEmitterName2);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetKuroNiagaraEmitterFloatParam(string InEmitterName, string InVariableName, float Value)
	{
		FString InEmitterName2 = FString.AllocTemp(InEmitterName);
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__SetKuroNiagaraEmitterFloatParam_Internal(NativePtr, in InEmitterName2, in InVariableName2, Value);
		FString.NativeDestruct(&InEmitterName2);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetKuroNiagaraEmitterCustomTexture(string InEmitterName, string InVariableName, UTexture? Texture)
	{
		FString InEmitterName2 = FString.AllocTemp(InEmitterName);
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__SetKuroNiagaraEmitterCustomTexture_Internal(NativePtr, in InEmitterName2, in InVariableName2, Texture?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&InEmitterName2);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe void SetKuroMaterialVectorParametre(FName InVariableName, ref FLinearColor vec)
	{
		fixed (FLinearColor* ptr = &vec)
		{
			void* ptr2 = ptr;
			__SetKuroMaterialVectorParametre_Internal(NativePtr, InVariableName, ref vec);
		}
	}

	public void SetKuroMaterialScalarParametre(FName InVariableName, float val)
	{
		__SetKuroMaterialScalarParametre_Internal(NativePtr, InVariableName, val);
	}

	public void SetKuroMaterial(FName InEmitterName, UMaterialInterface? Mat)
	{
		__SetKuroMaterial_Internal(NativePtr, InEmitterName, Mat?.NativePtr ?? IntPtr.Zero);
	}

	public void SetKuroCustomTexture(FName InVariableName, UTexture? Texture)
	{
		__SetKuroCustomTexture_Internal(NativePtr, InVariableName, Texture?.NativePtr ?? IntPtr.Zero);
	}

	public void SetGpuComputeDebug(bool bEnableDebug)
	{
		__SetGpuComputeDebug_Internal(NativePtr, bEnableDebug);
	}

	public void SetForceSolo(bool bInForceSolo)
	{
		__SetForceSolo_Internal(NativePtr, bInForceSolo);
	}

	public void SetEmitterQualityLevelBias(int InBias)
	{
		__SetEmitterQualityLevelBias_Internal(NativePtr, InBias);
	}

	public void SetDesiredAgeOverride(float InDesiredAgeOverride)
	{
		__SetDesiredAgeOverride_Internal(NativePtr, InDesiredAgeOverride);
	}

	public void SetDesiredAge(float InDesiredAge)
	{
		__SetDesiredAge_Internal(NativePtr, InDesiredAge);
	}

	public void SetCanRenderWhileSeeking(bool bInCanRenderWhileSeeking)
	{
		__SetCanRenderWhileSeeking_Internal(NativePtr, bInCanRenderWhileSeeking);
	}

	public void SetAutoDestroy(bool bInAutoDestroy)
	{
		__SetAutoDestroy_Internal(NativePtr, bInAutoDestroy);
	}

	public void SetAsset(UNiagaraSystem? InAsset, bool bResetExistingOverrideParameters = true)
	{
		__SetAsset_Internal(NativePtr, InAsset?.NativePtr ?? IntPtr.Zero, bResetExistingOverrideParameters);
	}

	public void SetAllowSystemWarmup(bool bAllow)
	{
		__SetAllowSystemWarmup_Internal(NativePtr, bAllow);
	}

	public void SetAllowScalability(bool bAllow)
	{
		__SetAllowScalability_Internal(NativePtr, bAllow);
	}

	public void SetAllowOcclusionCulling(bool bInAllowOcclusionCulling)
	{
		__SetAllowOcclusionCulling_Internal(NativePtr, bInAllowOcclusionCulling);
	}

	public void SeekToDesiredAge(float InDesiredAge)
	{
		__SeekToDesiredAge_Internal(NativePtr, InDesiredAge);
	}

	public void ResetSystem()
	{
		__ResetSystem_Internal(NativePtr);
	}

	public unsafe bool ResetOverrideParametersAndActivate(bool bReset = true, string ExceptOverrideName = "")
	{
		FString ExceptOverrideName2 = FString.AllocTemp(ExceptOverrideName);
		bool result = __ResetOverrideParametersAndActivate_Internal(NativePtr, bReset, in ExceptOverrideName2);
		FString.NativeDestruct(&ExceptOverrideName2);
		return result;
	}

	public void ReinitializeSystem()
	{
		__ReinitializeSystem_Internal(NativePtr);
	}

	public bool IsSystemWarmupAllowed()
	{
		return __IsSystemWarmupAllowed_Internal(NativePtr);
	}

	public bool IsPaused()
	{
		return __IsPaused_Internal(NativePtr);
	}

	public bool HasSkeletalMeshDataInterface()
	{
		return __HasSkeletalMeshDataInterface_Internal(NativePtr);
	}

	public bool HasDataInterface(UClassStackOnlyPtr DataInterfaceClass)
	{
		return __HasDataInterface_Internal(NativePtr, DataInterfaceClass._NativePtr);
	}

	public bool HasAnyEmittersComplete()
	{
		return __HasAnyEmittersComplete_Internal(NativePtr);
	}

	public float GetSeekDelta()
	{
		return __GetSeekDelta_Internal(NativePtr);
	}

	public UNiagaraEffectType? GetRuntimeEffectType()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UNiagaraEffectType>(__GetRuntimeEffectType_Internal(NativePtr));
	}

	public bool GetPreviewLODDistanceEnabled()
	{
		return __GetPreviewLODDistanceEnabled_Internal(NativePtr);
	}

	public int GetPreviewLODDistance()
	{
		return __GetPreviewLODDistance_Internal(NativePtr);
	}

	public unsafe TArray<FVector> GetNiagaraParticleValueVec3_DebugOnly(string InEmitterName, string InValueName)
	{
		FString InEmitterName2 = FString.AllocTemp(InEmitterName);
		FString InValueName2 = FString.AllocTemp(InValueName);
		TArray<FVector> result = new TArray<FVector>(__GetNiagaraParticleValueVec3_DebugOnly_Internal(NativePtr, in InEmitterName2, in InValueName2), null);
		FString.NativeDestruct(&InEmitterName2);
		FString.NativeDestruct(&InValueName2);
		return result;
	}

	public unsafe TArray<float> GetNiagaraParticleValues_DebugOnly(string InEmitterName, string InValueName)
	{
		FString InEmitterName2 = FString.AllocTemp(InEmitterName);
		FString InValueName2 = FString.AllocTemp(InValueName);
		TArray<float> result = new TArray<float>(__GetNiagaraParticleValues_DebugOnly_Internal(NativePtr, in InEmitterName2, in InValueName2), null);
		FString.NativeDestruct(&InEmitterName2);
		FString.NativeDestruct(&InValueName2);
		return result;
	}

	public unsafe TArray<FVector> GetNiagaraParticlePositions_DebugOnly(string InEmitterName)
	{
		FString InEmitterName2 = FString.AllocTemp(InEmitterName);
		TArray<FVector> result = new TArray<FVector>(__GetNiagaraParticlePositions_DebugOnly_Internal(NativePtr, in InEmitterName2), null);
		FString.NativeDestruct(&InEmitterName2);
		return result;
	}

	public float GetMaxSimTime()
	{
		return __GetMaxSimTime_Internal(NativePtr);
	}

	public bool GetLockDesiredAgeDeltaTimeToSeekDelta()
	{
		return __GetLockDesiredAgeDeltaTimeToSeekDelta_Internal(NativePtr);
	}

	public bool GetForceSolo()
	{
		return __GetForceSolo_Internal(NativePtr);
	}

	public float GetDesiredAgeOverride()
	{
		return __GetDesiredAgeOverride_Internal(NativePtr);
	}

	public float GetDesiredAge()
	{
		return __GetDesiredAge_Internal(NativePtr);
	}

	public UNiagaraSystem? GetAsset()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UNiagaraSystem>(__GetAsset_Internal(NativePtr));
	}

	public UNiagaraEffectType? GetActualEffectType()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UNiagaraEffectType>(__GetActualEffectType_Internal(NativePtr));
	}

	public void AdvanceSimulationByTime(float SimulateTime, float TickDeltaSeconds)
	{
		__AdvanceSimulationByTime_Internal(NativePtr, SimulateTime, TickDeltaSeconds);
	}

	public void AdvanceSimulation(int TickCount, float TickDeltaSeconds)
	{
		__AdvanceSimulation_Internal(NativePtr, TickCount, TickDeltaSeconds);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVisibleInRayTracing_Internal(nint @this, bool NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVariableVec4_Internal(nint @this, FName InVariableName, in FVector4 InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVariableVec3_Internal(nint @this, FName InVariableName, FVector InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVariableVec2_Internal(nint @this, FName InVariableName, FVector2D InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVariableTypedObject_Internal(nint @this, FName InVariableName, nint TypeClass, nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVariableTextureRenderTarget_Internal(nint @this, FName InVariableName, nint TextureRenderTarget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVariableQuat_Internal(nint @this, FName InVariableName, in FQuat InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVariableObject_Internal(nint @this, FName InVariableName, nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVariableMaterial_Internal(nint @this, FName InVariableName, nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVariableLinearColor_Internal(nint @this, FName InVariableName, in FLinearColor InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVariableInt_Internal(nint @this, FName InVariableName, int InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVariableFloat_Internal(nint @this, FName InVariableName, float InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVariableBool_Internal(nint @this, FName InVariableName, bool InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVariableActor_Internal(nint @this, FName InVariableName, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTickTimeDilation_Internal(nint @this, float InTimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSeekDelta_Internal(nint @this, float InSeekDelta);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRuntimeEffectType_Internal(nint @this, nint EffectType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderingEnabled_Internal(nint @this, bool bInRenderingEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPreviewLODDistance_Internal(nint @this, bool bEnablePreviewLODDistance, float PreviewLODDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPaused_Internal(nint @this, bool bInPaused, bool bNotify);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVariableVec4_Internal(nint @this, in FString InVariableName, in FVector4 InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVariableVec3_Internal(nint @this, in FString InVariableName, FVector InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVariableVec2_Internal(nint @this, in FString InVariableName, FVector2D InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVariableQuat_Internal(nint @this, in FString InVariableName, in FQuat InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVariableObject_Internal(nint @this, in FString InVariableName, nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVariableLinearColor_Internal(nint @this, in FString InVariableName, in FLinearColor InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVariableInt_Internal(nint @this, in FString InVariableName, int InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVariableFloat_Internal(nint @this, in FString InVariableName, float InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVariableBool_Internal(nint @this, in FString InVariableName, bool InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraVariableActor_Internal(nint @this, in FString InVariableName, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaxSimTime_Internal(nint @this, float InMaxTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaterialUseLocalTime_Internal(nint @this, bool InUseLocalTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLockDesiredAgeDeltaTimeToSeekDelta_Internal(nint @this, bool bLock);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroNiagaraEmitterVectorParam_Internal(nint @this, in FString InEmitterName, in FString InVariableName, in FVector4 InVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroNiagaraEmitterFloatParam_Internal(nint @this, in FString InEmitterName, in FString InVariableName, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroNiagaraEmitterCustomTexture_Internal(nint @this, in FString InEmitterName, in FString InVariableName, nint Texture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroMaterialVectorParametre_Internal(nint @this, FName InVariableName, ref FLinearColor vec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroMaterialScalarParametre_Internal(nint @this, FName InVariableName, float val);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroMaterial_Internal(nint @this, FName InEmitterName, nint Mat);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroCustomTexture_Internal(nint @this, FName InVariableName, nint Texture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGpuComputeDebug_Internal(nint @this, bool bEnableDebug);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceSolo_Internal(nint @this, bool bInForceSolo);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEmitterQualityLevelBias_Internal(nint @this, int InBias);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDesiredAgeOverride_Internal(nint @this, float InDesiredAgeOverride);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDesiredAge_Internal(nint @this, float InDesiredAge);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCanRenderWhileSeeking_Internal(nint @this, bool bInCanRenderWhileSeeking);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAutoDestroy_Internal(nint @this, bool bInAutoDestroy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAsset_Internal(nint @this, nint InAsset, bool bResetExistingOverrideParameters);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllowSystemWarmup_Internal(nint @this, bool bAllow);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllowScalability_Internal(nint @this, bool bAllow);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllowOcclusionCulling_Internal(nint @this, bool bInAllowOcclusionCulling);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SeekToDesiredAge_Internal(nint @this, float InDesiredAge);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetSystem_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ResetOverrideParametersAndActivate_Internal(nint @this, bool bReset, in FString ExceptOverrideName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReinitializeSystem_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsSystemWarmupAllowed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPaused_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasSkeletalMeshDataInterface_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasDataInterface_Internal(nint @this, nint DataInterfaceClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasAnyEmittersComplete_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSeekDelta_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRuntimeEffectType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetPreviewLODDistanceEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetPreviewLODDistance_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNiagaraParticleValueVec3_DebugOnly_Internal(nint @this, in FString InEmitterName, in FString InValueName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNiagaraParticleValues_DebugOnly_Internal(nint @this, in FString InEmitterName, in FString InValueName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNiagaraParticlePositions_DebugOnly_Internal(nint @this, in FString InEmitterName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMaxSimTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetLockDesiredAgeDeltaTimeToSeekDelta_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetForceSolo_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDesiredAgeOverride_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDesiredAge_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAsset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActualEffectType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AdvanceSimulationByTime_Internal(nint @this, float SimulateTime, float TickDeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AdvanceSimulation_Internal(nint @this, int TickCount, float TickDeltaSeconds);

	static UNiagaraComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Niagara.NiagaraComponent");
	}

	protected UNiagaraComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
