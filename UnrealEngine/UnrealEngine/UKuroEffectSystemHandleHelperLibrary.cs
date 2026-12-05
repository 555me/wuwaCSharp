using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroEffectSystemHandleHelperLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroEffectSystemHandleHelperLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroEffectSystemHandleHelperLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroEffectSystemHandleHelperLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroEffectSystemHandleHelperLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NiagaraComponentHandle_SetVectorParameter(int Id, in FName ParameterName, in FVector Param);

	public unsafe static void NiagaraComponentHandle_SetVariableTypedObject(int Id, in FName InVariableName, UClassStackOnlyPtr TypeClass, UObject? Object)
	{
		fixed (FName* ptr = &InVariableName)
		{
			void* ptr2 = ptr;
			__NiagaraComponentHandle_SetVariableTypedObject_Internal(Id, in InVariableName, TypeClass._NativePtr, Object?.NativePtr ?? IntPtr.Zero);
		}
	}

	public unsafe static void NiagaraComponentHandle_SetNiagaraVariableVec3(int Id, string InVariableName, in FVector InValue)
	{
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__NiagaraComponentHandle_SetNiagaraVariableVec3_Internal(Id, in InVariableName2, in InValue);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe static void NiagaraComponentHandle_SetNiagaraVariableLinearColor(int Id, string InVariableName, in FLinearColor InValue)
	{
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__NiagaraComponentHandle_SetNiagaraVariableLinearColor_Internal(Id, in InVariableName2, in InValue);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe static void NiagaraComponentHandle_SetNiagaraVariableFloat(int Id, string InVariableName, float InValue)
	{
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__NiagaraComponentHandle_SetNiagaraVariableFloat_Internal(Id, in InVariableName2, InValue);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe static void NiagaraComponentHandle_SetKuroNiagaraEmitterVectorParam(int Id, string InEmitterName, string InVariableName, in FVector4 InValue)
	{
		FString InEmitterName2 = FString.AllocTemp(InEmitterName);
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InValue;
		__NiagaraComponentHandle_SetKuroNiagaraEmitterVectorParam_Internal(Id, in InEmitterName2, in InVariableName2, in reference);
		FString.NativeDestruct(&InEmitterName2);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe static void NiagaraComponentHandle_SetKuroNiagaraEmitterFloatParam(int Id, string InEmitterName, string InVariableName, float InValue)
	{
		FString InEmitterName2 = FString.AllocTemp(InEmitterName);
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__NiagaraComponentHandle_SetKuroNiagaraEmitterFloatParam_Internal(Id, in InEmitterName2, in InVariableName2, InValue);
		FString.NativeDestruct(&InEmitterName2);
		FString.NativeDestruct(&InVariableName2);
	}

	public unsafe static void NiagaraComponentHandle_SetKuroNiagaraEmitterCustomTexture(int Id, string InEmitterName, string InVariableName, UTexture? InValue)
	{
		FString InEmitterName2 = FString.AllocTemp(InEmitterName);
		FString InVariableName2 = FString.AllocTemp(InVariableName);
		__NiagaraComponentHandle_SetKuroNiagaraEmitterCustomTexture_Internal(Id, in InEmitterName2, in InVariableName2, InValue?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&InEmitterName2);
		FString.NativeDestruct(&InVariableName2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NiagaraComponentHandle_SetIntParameter(int Id, in FName ParameterName, int Param);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NiagaraComponentHandle_SetForceSolo(int Id, bool bForceSolo);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NiagaraComponentHandle_SetFloatParameter(int Id, in FName ParameterName, float Param);

	public static void NiagaraComponentHandle_SetEnviInteractionComp(int Id, UKuroEnviInteractionComponent? EIComp)
	{
		__NiagaraComponentHandle_SetEnviInteractionComp_Internal(Id, EIComp?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NiagaraComponentHandle_SetColorParameter(int Id, in FName ParameterName, in FLinearColor Param);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NiagaraComponentHandle_SetCastShadow(int Id, bool InCastShadow);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NiagaraComponentHandle_IsValid(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NiagaraComponentHandle_GetForceSolo(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ActorHandle_SetActorHiddenInGame(int Id, bool InHiddenInGame);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool ActorHandle_K2_SetActorRotation(int Id, in FRotator Rotation, bool bTeleportPhysics);

	public static void ActorHandle_K2_SetActorRelativeRotation(int Id, in FRotator RelativeRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__ActorHandle_K2_SetActorRelativeRotation_Internal(Id, in RelativeRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator ActorHandle_K2_GetActorRotation(int Id);

	public unsafe static void ActorHandle_K2_AttachToComponent(int Id, USceneComponent? SceneComponent, in FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies)
	{
		fixed (FName* ptr = &SocketName)
		{
			void* ptr2 = ptr;
			__ActorHandle_K2_AttachToComponent_Internal(Id, SceneComponent?.NativePtr ?? IntPtr.Zero, in SocketName, LocationRule, RotationRule, ScaleRule, bWeldSimulatedBodies);
		}
	}

	public unsafe static void ActorHandle_K2_AttachToActor(int Id, AActor? Parent, in FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies)
	{
		fixed (FName* ptr = &SocketName)
		{
			void* ptr2 = ptr;
			__ActorHandle_K2_AttachToActor_Internal(Id, Parent?.NativePtr ?? IntPtr.Zero, in SocketName, LocationRule, RotationRule, ScaleRule, bWeldSimulatedBodies);
		}
	}

	public unsafe static void ActorHandle_K2_AddActorLocalTransform(int Id, in FTransform Transform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = Transform;
		__ActorHandle_K2_AddActorLocalTransform_Internal(Id, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool ActorHandle_IsValid(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble ActorHandle_GetActorLocation(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ActorHandle_D_SetActorScale3D(int Id, in FVectorDouble Scale);

	public unsafe static bool ActorHandle_D_K2_SetActorTransform(int Id, in FTransformDouble InTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = InTransform;
		return __ActorHandle_D_K2_SetActorTransform_Internal(Id, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public unsafe static void ActorHandle_D_K2_SetActorRelativeTransform(int Id, in FTransformDouble RelativeTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = RelativeTransform;
		__ActorHandle_D_K2_SetActorRelativeTransform_Internal(Id, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public static void ActorHandle_D_K2_SetActorRelativeLocation(int Id, in FVectorDouble RelativeLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__ActorHandle_D_K2_SetActorRelativeLocation_Internal(Id, in RelativeLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public static bool ActorHandle_D_K2_SetActorLocationAndRotation(int Id, in FVectorDouble Location, in FRotator Rotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		return __ActorHandle_D_K2_SetActorLocationAndRotation_Internal(Id, in Location, in Rotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public static bool ActorHandle_D_K2_SetActorLocation(int Id, in FVectorDouble Location, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		return __ActorHandle_D_K2_SetActorLocation_Internal(Id, in Location, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble ActorHandle_D_K2_GetActorLocation(int Id);

	public static void ActorHandle_D_K2_AddActorWorldOffset(int Id, in FVectorDouble DeltaLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__ActorHandle_D_K2_AddActorWorldOffset_Internal(Id, in DeltaLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble ActorHandle_D_GetActorScale3D(int Id);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NiagaraComponentHandle_SetVariableTypedObject_Internal(int Id, in FName InVariableName, nint TypeClass, nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NiagaraComponentHandle_SetNiagaraVariableVec3_Internal(int Id, in FString InVariableName, in FVector InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NiagaraComponentHandle_SetNiagaraVariableLinearColor_Internal(int Id, in FString InVariableName, in FLinearColor InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NiagaraComponentHandle_SetNiagaraVariableFloat_Internal(int Id, in FString InVariableName, float InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NiagaraComponentHandle_SetKuroNiagaraEmitterVectorParam_Internal(int Id, in FString InEmitterName, in FString InVariableName, in FVector4 InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NiagaraComponentHandle_SetKuroNiagaraEmitterFloatParam_Internal(int Id, in FString InEmitterName, in FString InVariableName, float InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NiagaraComponentHandle_SetKuroNiagaraEmitterCustomTexture_Internal(int Id, in FString InEmitterName, in FString InVariableName, nint InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __NiagaraComponentHandle_SetEnviInteractionComp_Internal(int Id, nint EIComp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ActorHandle_K2_SetActorRelativeRotation_Internal(int Id, in FRotator RelativeRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ActorHandle_K2_AttachToComponent_Internal(int Id, nint SceneComponent, in FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ActorHandle_K2_AttachToActor_Internal(int Id, nint Parent, in FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ActorHandle_K2_AddActorLocalTransform_Internal(int Id, in FTransform Transform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ActorHandle_D_K2_SetActorTransform_Internal(int Id, in FTransformDouble InTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ActorHandle_D_K2_SetActorRelativeTransform_Internal(int Id, in FTransformDouble RelativeTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ActorHandle_D_K2_SetActorRelativeLocation_Internal(int Id, in FVectorDouble RelativeLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ActorHandle_D_K2_SetActorLocationAndRotation_Internal(int Id, in FVectorDouble Location, in FRotator Rotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ActorHandle_D_K2_SetActorLocation_Internal(int Id, in FVectorDouble Location, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ActorHandle_D_K2_AddActorWorldOffset_Internal(int Id, in FVectorDouble DeltaLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	static UKuroEffectSystemHandleHelperLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroEffectSystemHandleHelperLibrary");
	}

	protected UKuroEffectSystemHandleHelperLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
