#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SceneComponent")]
[UnrealStructLayout(576, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 576)]
public class USceneComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SceneComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AttachParent;

	internal static int __PropertyOffset_AttachSocketName;

	internal static int __PropertyOffset_AttachChildren;

	private TArray<USceneComponent>? _AttachChildren;

	internal static int __PropertyOffset_ClientAttachedChildren;

	private TArray<USceneComponent>? _ClientAttachedChildren;

	internal static int __PropertyOffset_Bounds;

	internal static int __PropertyOffset_RelativeLocation;

	internal static int __PropertyOffset_RelativeRotation;

	internal static int __PropertyOffset_RelativeScale3D;

	internal static int __PropertyOffset_ComponentVelocity;

	internal static int __PropertyOffset_bKuroMoveDebugLog;

	internal static int __PropertyOffset_bKuroDeferMovementChildTransforms;

	internal static int __PropertyOffset_bComponentToWorldUpdated;

	internal static byte __PropertyMask_bComponentToWorldUpdated;

	internal static int __PropertyOffset_bAbsoluteLocation;

	internal static byte __PropertyMask_bAbsoluteLocation;

	internal static int __PropertyOffset_bAbsoluteRotation;

	internal static byte __PropertyMask_bAbsoluteRotation;

	internal static int __PropertyOffset_bAbsoluteScale;

	internal static byte __PropertyMask_bAbsoluteScale;

	internal static int __PropertyOffset_bVisible;

	internal static byte __PropertyMask_bVisible;

	internal static int __PropertyOffset_bShouldBeAttached;

	internal static byte __PropertyMask_bShouldBeAttached;

	internal static int __PropertyOffset_bShouldSnapLocationWhenAttached;

	internal static byte __PropertyMask_bShouldSnapLocationWhenAttached;

	internal static int __PropertyOffset_bShouldSnapRotationWhenAttached;

	internal static byte __PropertyMask_bShouldSnapRotationWhenAttached;

	internal static int __PropertyOffset_bShouldUpdatePhysicsVolume;

	internal static byte __PropertyMask_bShouldUpdatePhysicsVolume;

	internal static int __PropertyOffset_bHiddenInGame;

	internal static byte __PropertyMask_bHiddenInGame;

	internal static int __PropertyOffset_bBoundsChangeTriggersStreamingDataRebuild;

	internal static byte __PropertyMask_bBoundsChangeTriggersStreamingDataRebuild;

	internal static int __PropertyOffset_bUseAttachParentBound;

	internal static byte __PropertyMask_bUseAttachParentBound;

	internal static int __PropertyOffset_bKuroLocationDebugLog;

	internal static byte __PropertyMask_bKuroLocationDebugLog;

	internal static int __PropertyOffset_Mobility;

	public unsafe USceneComponent? AttachParent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_AttachParent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AttachParent), value);
		}
	}

	public unsafe FName AttachSocketName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_AttachSocketName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_AttachSocketName) = value;
		}
	}

	public TArray<USceneComponent> AttachChildren
	{
		get
		{
			FastCheckIsValid();
			return _AttachChildren ?? (_AttachChildren = new TArray<USceneComponent>(NativePtr + __PropertyOffset_AttachChildren, this));
		}
		set
		{
			AttachChildren.CopyAssign(value);
		}
	}

	public TArray<USceneComponent> ClientAttachedChildren
	{
		get
		{
			FastCheckIsValid();
			return _ClientAttachedChildren ?? (_ClientAttachedChildren = new TArray<USceneComponent>(NativePtr + __PropertyOffset_ClientAttachedChildren, this));
		}
		set
		{
			ClientAttachedChildren.CopyAssign(value);
		}
	}

	public unsafe FBoxSphereBounds Bounds
	{
		get
		{
			return *(FBoxSphereBounds*)(NativePtr + __PropertyOffset_Bounds);
		}
		set
		{
			*(FBoxSphereBounds*)(NativePtr + __PropertyOffset_Bounds) = value;
		}
	}

	public unsafe FVector RelativeLocation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_RelativeLocation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_RelativeLocation) = value;
		}
	}

	public unsafe FRotator RelativeRotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_RelativeRotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_RelativeRotation) = value;
		}
	}

	public unsafe FVector RelativeScale3D
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_RelativeScale3D);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_RelativeScale3D) = value;
		}
	}

	public unsafe FVector ComponentVelocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ComponentVelocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ComponentVelocity) = value;
		}
	}

	public unsafe bool bKuroMoveDebugLog
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroMoveDebugLog);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroMoveDebugLog) = value;
		}
	}

	public unsafe bool bKuroDeferMovementChildTransforms
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroDeferMovementChildTransforms);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroDeferMovementChildTransforms) = value;
		}
	}

	public unsafe bool bComponentToWorldUpdated
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bComponentToWorldUpdated) & __PropertyMask_bComponentToWorldUpdated) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bComponentToWorldUpdated) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bComponentToWorldUpdated) & ~__PropertyMask_bComponentToWorldUpdated) | (value ? __PropertyMask_bComponentToWorldUpdated : 0));
		}
	}

	public unsafe bool bAbsoluteLocation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAbsoluteLocation) & __PropertyMask_bAbsoluteLocation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAbsoluteLocation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAbsoluteLocation) & ~__PropertyMask_bAbsoluteLocation) | (value ? __PropertyMask_bAbsoluteLocation : 0));
		}
	}

	public unsafe bool bAbsoluteRotation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAbsoluteRotation) & __PropertyMask_bAbsoluteRotation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAbsoluteRotation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAbsoluteRotation) & ~__PropertyMask_bAbsoluteRotation) | (value ? __PropertyMask_bAbsoluteRotation : 0));
		}
	}

	public unsafe bool bAbsoluteScale
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAbsoluteScale) & __PropertyMask_bAbsoluteScale) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAbsoluteScale) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAbsoluteScale) & ~__PropertyMask_bAbsoluteScale) | (value ? __PropertyMask_bAbsoluteScale : 0));
		}
	}

	public unsafe bool bVisible
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bVisible) & __PropertyMask_bVisible) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bVisible) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bVisible) & ~__PropertyMask_bVisible) | (value ? __PropertyMask_bVisible : 0));
		}
	}

	public unsafe bool bShouldBeAttached
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldBeAttached) & __PropertyMask_bShouldBeAttached) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldBeAttached) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldBeAttached) & ~__PropertyMask_bShouldBeAttached) | (value ? __PropertyMask_bShouldBeAttached : 0));
		}
	}

	public unsafe bool bShouldSnapLocationWhenAttached
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldSnapLocationWhenAttached) & __PropertyMask_bShouldSnapLocationWhenAttached) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldSnapLocationWhenAttached) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldSnapLocationWhenAttached) & ~__PropertyMask_bShouldSnapLocationWhenAttached) | (value ? __PropertyMask_bShouldSnapLocationWhenAttached : 0));
		}
	}

	public unsafe bool bShouldSnapRotationWhenAttached
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldSnapRotationWhenAttached) & __PropertyMask_bShouldSnapRotationWhenAttached) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldSnapRotationWhenAttached) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldSnapRotationWhenAttached) & ~__PropertyMask_bShouldSnapRotationWhenAttached) | (value ? __PropertyMask_bShouldSnapRotationWhenAttached : 0));
		}
	}

	public unsafe bool bShouldUpdatePhysicsVolume
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldUpdatePhysicsVolume) & __PropertyMask_bShouldUpdatePhysicsVolume) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldUpdatePhysicsVolume) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldUpdatePhysicsVolume) & ~__PropertyMask_bShouldUpdatePhysicsVolume) | (value ? __PropertyMask_bShouldUpdatePhysicsVolume : 0));
		}
	}

	public unsafe bool bHiddenInGame
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHiddenInGame) & __PropertyMask_bHiddenInGame) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHiddenInGame) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHiddenInGame) & ~__PropertyMask_bHiddenInGame) | (value ? __PropertyMask_bHiddenInGame : 0));
		}
	}

	public unsafe bool bBoundsChangeTriggersStreamingDataRebuild
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bBoundsChangeTriggersStreamingDataRebuild) & __PropertyMask_bBoundsChangeTriggersStreamingDataRebuild) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bBoundsChangeTriggersStreamingDataRebuild) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bBoundsChangeTriggersStreamingDataRebuild) & ~__PropertyMask_bBoundsChangeTriggersStreamingDataRebuild) | (value ? __PropertyMask_bBoundsChangeTriggersStreamingDataRebuild : 0));
		}
	}

	public unsafe bool bUseAttachParentBound
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseAttachParentBound) & __PropertyMask_bUseAttachParentBound) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseAttachParentBound) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseAttachParentBound) & ~__PropertyMask_bUseAttachParentBound) | (value ? __PropertyMask_bUseAttachParentBound : 0));
		}
	}

	public unsafe bool bKuroLocationDebugLog
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroLocationDebugLog) & __PropertyMask_bKuroLocationDebugLog) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroLocationDebugLog) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroLocationDebugLog) & ~__PropertyMask_bKuroLocationDebugLog) | (value ? __PropertyMask_bKuroLocationDebugLog : 0));
		}
	}

	public unsafe TEnumAsByte<EComponentMobility> Mobility
	{
		get
		{
			return *(TEnumAsByte<EComponentMobility>*)(NativePtr + __PropertyOffset_Mobility);
		}
		set
		{
			*(TEnumAsByte<EComponentMobility>*)(NativePtr + __PropertyOffset_Mobility) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USceneComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USceneComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void ToggleVisibility(bool bPropagateToChildren = false)
	{
		__ToggleVisibility_Internal(NativePtr, bPropagateToChildren);
	}

	public bool SnapTo(USceneComponent? InParent, FName InSocketName = default(FName))
	{
		return __SnapTo_Internal(NativePtr, InParent?.NativePtr ?? IntPtr.Zero, InSocketName);
	}

	public void SetWorldScale3D(FVector NewScale)
	{
		__SetWorldScale3D_Internal(NativePtr, NewScale);
	}

	public void SetVisibility(bool bNewVisibility, bool bPropagateToChildren = false)
	{
		__SetVisibility_Internal(NativePtr, bNewVisibility, bPropagateToChildren);
	}

	public void SetShouldUpdatePhysicsVolume(bool bInShouldUpdatePhysicsVolume)
	{
		__SetShouldUpdatePhysicsVolume_Internal(NativePtr, bInShouldUpdatePhysicsVolume);
	}

	public void SetRelativeScale3D(FVector NewScale3D)
	{
		__SetRelativeScale3D_Internal(NativePtr, NewScale3D);
	}

	public void SetMobility(EComponentMobility NewMobility)
	{
		__SetMobility_Internal(NativePtr, NewMobility);
	}

	public void SetHiddenInGame(bool NewHidden, bool bPropagateToChildren = false)
	{
		__SetHiddenInGame_Internal(NativePtr, NewHidden, bPropagateToChildren);
	}

	public void SetAbsolute(bool bNewAbsoluteLocation = false, bool bNewAbsoluteRotation = false, bool bNewAbsoluteScale = false)
	{
		__SetAbsolute_Internal(NativePtr, bNewAbsoluteLocation, bNewAbsoluteRotation, bNewAbsoluteScale);
	}

	public void ResetRelativeTransform()
	{
		__ResetRelativeTransform_Internal(NativePtr);
	}

	public void OnRep_Visibility(bool OldValue)
	{
		__OnRep_Visibility_Internal(NativePtr, OldValue);
	}

	public void OnRep_Transform()
	{
		__OnRep_Transform_Internal(NativePtr);
	}

	public void OnRep_AttachSocketName()
	{
		__OnRep_AttachSocketName_Internal(NativePtr);
	}

	public void OnRep_AttachParent()
	{
		__OnRep_AttachParent_Internal(NativePtr);
	}

	public void OnRep_AttachChildren()
	{
		__OnRep_AttachChildren_Internal(NativePtr);
	}

	public void KuroRefreshCacheLocalTransform()
	{
		__KuroRefreshCacheLocalTransform_Internal(NativePtr);
	}

	public unsafe void K2_SetWorldTransform(in FTransform NewTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = NewTransform;
		__K2_SetWorldTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_SetWorldRotation(FRotator NewRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_SetWorldRotation_Internal(NativePtr, NewRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_SetWorldLocationAndRotation(FVector NewLocation, FRotator NewRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_SetWorldLocationAndRotation_Internal(NativePtr, NewLocation, NewRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_SetWorldLocation(FVector NewLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_SetWorldLocation_Internal(NativePtr, NewLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public unsafe void K2_SetRelativeTransform(in FTransform NewTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = NewTransform;
		__K2_SetRelativeTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_SetRelativeRotation(FRotator NewRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_SetRelativeRotation_Internal(NativePtr, NewRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_SetRelativeLocationAndRotation(FVector NewLocation, FRotator NewRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_SetRelativeLocationAndRotation_Internal(NativePtr, NewLocation, NewRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_SetRelativeLocation(FVector NewLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_SetRelativeLocation_Internal(NativePtr, NewLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public FTransform K2_GetComponentToWorldWithUpdate()
	{
		return __K2_GetComponentToWorldWithUpdate_Internal(NativePtr);
	}

	public FTransform K2_GetComponentToWorld()
	{
		return __K2_GetComponentToWorld_Internal(NativePtr);
	}

	public FVector K2_GetComponentScale()
	{
		return __K2_GetComponentScale_Internal(NativePtr);
	}

	public FRotator K2_GetComponentRotation()
	{
		return __K2_GetComponentRotation_Internal(NativePtr);
	}

	public FQuat K2_GetComponentQuaternion()
	{
		return __K2_GetComponentQuaternion_Internal(NativePtr);
	}

	public FVector K2_GetComponentLocation()
	{
		return __K2_GetComponentLocation_Internal(NativePtr);
	}

	public void K2_DetachFromComponent(EDetachmentRule LocationRule = EDetachmentRule.KeepRelative, EDetachmentRule RotationRule = EDetachmentRule.KeepRelative, EDetachmentRule ScaleRule = EDetachmentRule.KeepRelative, bool bCallModify = true)
	{
		__K2_DetachFromComponent_Internal(NativePtr, LocationRule, RotationRule, ScaleRule, bCallModify);
	}

	public bool K2_AttachToComponent(USceneComponent? Parent, FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies, bool bCalcWorldOrigin = true)
	{
		return __K2_AttachToComponent_Internal(NativePtr, Parent?.NativePtr ?? IntPtr.Zero, SocketName, LocationRule, RotationRule, ScaleRule, bWeldSimulatedBodies, bCalcWorldOrigin);
	}

	public bool K2_AttachTo(USceneComponent? InParent, FName InSocketName = default(FName), EAttachLocation AttachType = EAttachLocation.KeepRelativeOffset, bool bWeldSimulatedBodies = true)
	{
		return __K2_AttachTo_Internal(NativePtr, InParent?.NativePtr ?? IntPtr.Zero, InSocketName, AttachType, bWeldSimulatedBodies);
	}

	public unsafe void K2_AddWorldTransformKeepScale(in FTransform DeltaTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = DeltaTransform;
		__K2_AddWorldTransformKeepScale_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public unsafe void K2_AddWorldTransform(in FTransform DeltaTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = DeltaTransform;
		__K2_AddWorldTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_AddWorldRotation(FRotator DeltaRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_AddWorldRotation_Internal(NativePtr, DeltaRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_AddWorldOffset(FVector DeltaLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_AddWorldOffset_Internal(NativePtr, DeltaLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_AddRelativeRotation(FRotator DeltaRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_AddRelativeRotation_Internal(NativePtr, DeltaRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_AddRelativeLocation(FVector DeltaLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_AddRelativeLocation_Internal(NativePtr, DeltaLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public unsafe void K2_AddLocalTransform(in FTransform DeltaTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = DeltaTransform;
		__K2_AddLocalTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_AddLocalRotation(FRotator DeltaRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_AddLocalRotation_Internal(NativePtr, DeltaRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_AddLocalOffset(FVector DeltaLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_AddLocalOffset_Internal(NativePtr, DeltaLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public bool IsVisible()
	{
		return __IsVisible_Internal(NativePtr);
	}

	public bool IsSimulatingPhysics(FName BoneName = default(FName))
	{
		return __IsSimulatingPhysics_Internal(NativePtr, BoneName);
	}

	public bool IsAttachedTo(USceneComponent? TestComp)
	{
		return __IsAttachedTo_Internal(NativePtr, TestComp?.NativePtr ?? IntPtr.Zero);
	}

	public bool IsAnySimulatingPhysics()
	{
		return __IsAnySimulatingPhysics_Internal(NativePtr);
	}

	public FVector GetUpVector()
	{
		return __GetUpVector_Internal(NativePtr);
	}

	public FTransform GetSocketTransform(FName InSocketName, ERelativeTransformSpace TransformSpace = ERelativeTransformSpace.RTS_World)
	{
		return __GetSocketTransform_Internal(NativePtr, InSocketName, TransformSpace);
	}

	public FRotator GetSocketRotation(FName InSocketName)
	{
		return __GetSocketRotation_Internal(NativePtr, InSocketName);
	}

	public FQuat GetSocketQuaternion(FName InSocketName)
	{
		return __GetSocketQuaternion_Internal(NativePtr, InSocketName);
	}

	public FVector GetSocketLocation(FName InSocketName)
	{
		return __GetSocketLocation_Internal(NativePtr, InSocketName);
	}

	public bool GetShouldUpdatePhysicsVolume()
	{
		return __GetShouldUpdatePhysicsVolume_Internal(NativePtr);
	}

	public FVector GetRightVector()
	{
		return __GetRightVector_Internal(NativePtr);
	}

	public FTransform GetRelativeTransform()
	{
		return __GetRelativeTransform_Internal(NativePtr);
	}

	public void GetParentComponents(ref TArray<USceneComponent>? Parents)
	{
		__GetParentComponents_Internal(NativePtr, (Parents ?? new TArray<USceneComponent>()).NativePtr);
	}

	public int GetNumChildrenComponents()
	{
		return __GetNumChildrenComponents_Internal(NativePtr);
	}

	public FVector GetForwardVector()
	{
		return __GetForwardVector_Internal(NativePtr);
	}

	public FVector GetComponentVelocity()
	{
		return __GetComponentVelocity_Internal(NativePtr);
	}

	public void GetChildrenComponents(bool bIncludeAllDescendants, ref TArray<USceneComponent>? Children)
	{
		__GetChildrenComponents_Internal(NativePtr, bIncludeAllDescendants, (Children ?? new TArray<USceneComponent>()).NativePtr);
	}

	public USceneComponent? GetChildComponent(int ChildIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(__GetChildComponent_Internal(NativePtr, ChildIndex));
	}

	public FName GetAttachSocketName()
	{
		return __GetAttachSocketName_Internal(NativePtr);
	}

	public USceneComponent? GetAttachParent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(__GetAttachParent_Internal(NativePtr));
	}

	public TArray<FName> GetAllSocketNames()
	{
		return new TArray<FName>(__GetAllSocketNames_Internal(NativePtr), null);
	}

	public bool DoesSocketExist(FName InSocketName)
	{
		return __DoesSocketExist_Internal(NativePtr, InSocketName);
	}

	public void DetachFromParent(bool bMaintainWorldPosition = false, bool bCallModify = true)
	{
		__DetachFromParent_Internal(NativePtr, bMaintainWorldPosition, bCallModify);
	}

	public void D_SetWorldScale3D(FVectorDouble NewScale)
	{
		__D_SetWorldScale3D_Internal(NativePtr, NewScale);
	}

	public void D_SetRelativeScale3D(FVectorDouble NewScale3D)
	{
		__D_SetRelativeScale3D_Internal(NativePtr, NewScale3D);
	}

	public unsafe void D_K2_SetWorldTransform(in FTransformDouble NewTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = NewTransform;
		__D_K2_SetWorldTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void D_K2_SetWorldLocationAndRotation(FVectorDouble NewLocation, FRotator NewRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__D_K2_SetWorldLocationAndRotation_Internal(NativePtr, NewLocation, NewRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void D_K2_SetWorldLocation(FVectorDouble NewLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__D_K2_SetWorldLocation_Internal(NativePtr, NewLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public unsafe void D_K2_SetRelativeTransform(in FTransformDouble NewTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = NewTransform;
		__D_K2_SetRelativeTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void D_K2_SetRelativeLocationAndRotation(FVectorDouble NewLocation, FRotator NewRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__D_K2_SetRelativeLocationAndRotation_Internal(NativePtr, NewLocation, NewRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void D_K2_SetRelativeLocation(FVectorDouble NewLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__D_K2_SetRelativeLocation_Internal(NativePtr, NewLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public FTransformDouble D_K2_GetComponentToWorldWithUpdate()
	{
		return __D_K2_GetComponentToWorldWithUpdate_Internal(NativePtr);
	}

	public FTransformDouble D_K2_GetComponentToWorld()
	{
		return __D_K2_GetComponentToWorld_Internal(NativePtr);
	}

	public FVectorDouble D_K2_GetComponentScale()
	{
		return __D_K2_GetComponentScale_Internal(NativePtr);
	}

	public FVectorDouble D_K2_GetComponentLocation()
	{
		return __D_K2_GetComponentLocation_Internal(NativePtr);
	}

	public FVectorDouble D_GetUpVector()
	{
		return __D_GetUpVector_Internal(NativePtr);
	}

	public FTransformDouble D_GetSocketTransform(FName InSocketName, ERelativeTransformSpace TransformSpace = ERelativeTransformSpace.RTS_World)
	{
		return __D_GetSocketTransform_Internal(NativePtr, InSocketName, TransformSpace);
	}

	public FVectorDouble D_GetSocketLocation(FName InSocketName)
	{
		return __D_GetSocketLocation_Internal(NativePtr, InSocketName);
	}

	public FVectorDouble D_GetRightVector()
	{
		return __D_GetRightVector_Internal(NativePtr);
	}

	public FTransformDouble D_GetRelativeTransform()
	{
		return __D_GetRelativeTransform_Internal(NativePtr);
	}

	public FVectorDouble D_GetForwardVector()
	{
		return __D_GetForwardVector_Internal(NativePtr);
	}

	public FVectorDouble D_GetComponentVelocity()
	{
		return __D_GetComponentVelocity_Internal(NativePtr);
	}

	public FBoxSphereBounds D_GetComponentBounds()
	{
		return __D_GetComponentBounds_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ToggleVisibility_Internal(nint @this, bool bPropagateToChildren);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SnapTo_Internal(nint @this, nint InParent, FName InSocketName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldScale3D_Internal(nint @this, FVector NewScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVisibility_Internal(nint @this, bool bNewVisibility, bool bPropagateToChildren);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShouldUpdatePhysicsVolume_Internal(nint @this, bool bInShouldUpdatePhysicsVolume);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRelativeScale3D_Internal(nint @this, FVector NewScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMobility_Internal(nint @this, TEnumAsByte<EComponentMobility> NewMobility);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHiddenInGame_Internal(nint @this, bool NewHidden, bool bPropagateToChildren);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAbsolute_Internal(nint @this, bool bNewAbsoluteLocation, bool bNewAbsoluteRotation, bool bNewAbsoluteScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetRelativeTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_Visibility_Internal(nint @this, bool OldValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_Transform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_AttachSocketName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_AttachParent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_AttachChildren_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroRefreshCacheLocalTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetWorldTransform_Internal(nint @this, in FTransform NewTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetWorldRotation_Internal(nint @this, FRotator NewRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetWorldLocationAndRotation_Internal(nint @this, FVector NewLocation, FRotator NewRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetWorldLocation_Internal(nint @this, FVector NewLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetRelativeTransform_Internal(nint @this, in FTransform NewTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetRelativeRotation_Internal(nint @this, FRotator NewRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetRelativeLocationAndRotation_Internal(nint @this, FVector NewLocation, FRotator NewRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetRelativeLocation_Internal(nint @this, FVector NewLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __K2_GetComponentToWorldWithUpdate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __K2_GetComponentToWorld_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __K2_GetComponentScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __K2_GetComponentRotation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __K2_GetComponentQuaternion_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __K2_GetComponentLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_DetachFromComponent_Internal(nint @this, EDetachmentRule LocationRule, EDetachmentRule RotationRule, EDetachmentRule ScaleRule, bool bCallModify);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_AttachToComponent_Internal(nint @this, nint Parent, FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies, bool bCalcWorldOrigin);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_AttachTo_Internal(nint @this, nint InParent, FName InSocketName, TEnumAsByte<EAttachLocation> AttachType, bool bWeldSimulatedBodies);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddWorldTransformKeepScale_Internal(nint @this, in FTransform DeltaTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddWorldTransform_Internal(nint @this, in FTransform DeltaTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddWorldRotation_Internal(nint @this, FRotator DeltaRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddWorldOffset_Internal(nint @this, FVector DeltaLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddRelativeRotation_Internal(nint @this, FRotator DeltaRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddRelativeLocation_Internal(nint @this, FVector DeltaLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddLocalTransform_Internal(nint @this, in FTransform DeltaTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddLocalRotation_Internal(nint @this, FRotator DeltaRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddLocalOffset_Internal(nint @this, FVector DeltaLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsVisible_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsSimulatingPhysics_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAttachedTo_Internal(nint @this, nint TestComp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAnySimulatingPhysics_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetUpVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetSocketTransform_Internal(nint @this, FName InSocketName, TEnumAsByte<ERelativeTransformSpace> TransformSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetSocketRotation_Internal(nint @this, FName InSocketName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __GetSocketQuaternion_Internal(nint @this, FName InSocketName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetSocketLocation_Internal(nint @this, FName InSocketName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetShouldUpdatePhysicsVolume_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetRightVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetRelativeTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetParentComponents_Internal(nint @this, nint Parents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumChildrenComponents_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetForwardVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetComponentVelocity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetChildrenComponents_Internal(nint @this, bool bIncludeAllDescendants, nint Children);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetChildComponent_Internal(nint @this, int ChildIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetAttachSocketName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAttachParent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAllSocketNames_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DoesSocketExist_Internal(nint @this, FName InSocketName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DetachFromParent_Internal(nint @this, bool bMaintainWorldPosition, bool bCallModify);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_SetWorldScale3D_Internal(nint @this, FVectorDouble NewScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_SetRelativeScale3D_Internal(nint @this, FVectorDouble NewScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_K2_SetWorldTransform_Internal(nint @this, in FTransformDouble NewTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_K2_SetWorldLocationAndRotation_Internal(nint @this, FVectorDouble NewLocation, FRotator NewRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_K2_SetWorldLocation_Internal(nint @this, FVectorDouble NewLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_K2_SetRelativeTransform_Internal(nint @this, in FTransformDouble NewTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_K2_SetRelativeLocationAndRotation_Internal(nint @this, FVectorDouble NewLocation, FRotator NewRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_K2_SetRelativeLocation_Internal(nint @this, FVectorDouble NewLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_K2_GetComponentToWorldWithUpdate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_K2_GetComponentToWorld_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_K2_GetComponentScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_K2_GetComponentLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetUpVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_GetSocketTransform_Internal(nint @this, FName InSocketName, TEnumAsByte<ERelativeTransformSpace> TransformSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetSocketLocation_Internal(nint @this, FName InSocketName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetRightVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_GetRelativeTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetForwardVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetComponentVelocity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds __D_GetComponentBounds_Internal(nint @this);

	static USceneComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SceneComponent");
	}

	protected USceneComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
