#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Character")]
[UnrealStructLayout(1824, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1824)]
public class ACharacter : APawn, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __OnWalkingOffLedge_FunctionParams
	{
		[FieldOffset(0)]
		public FVector PreviousFloorImpactNormal;

		[FieldOffset(12)]
		public FVector PreviousFloorContactNormal;

		[FieldOffset(24)]
		public FVector PreviousLocation;

		[FieldOffset(36)]
		public float TimeDelta;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnLaunched_FunctionParams
	{
		[FieldOffset(0)]
		public FVector LaunchVelocity;

		[FieldOffset(12)]
		public bool bXYOverride;

		[FieldOffset(13)]
		public bool bZOverride;
	}

	[StructLayout(LayoutKind.Explicit, Size = 148)]
	protected ref struct __OnLanded_FunctionParams
	{
		[FieldOffset(0)]
		public byte Hit;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __K2_UpdateCustomMovement_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __K2_OnStartCrouch_FunctionParams
	{
		[FieldOffset(0)]
		public float HalfHeightAdjust;

		[FieldOffset(4)]
		public float ScaledHalfHeightAdjust;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __K2_OnMovementModeChanged_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EMovementMode> PrevMovementMode;

		[FieldOffset(1)]
		public TEnumAsByte<EMovementMode> NewMovementMode;

		[FieldOffset(2)]
		public byte PrevCustomMode;

		[FieldOffset(3)]
		public byte NewCustomMode;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __K2_OnEndCrouch_FunctionParams
	{
		[FieldOffset(0)]
		public float HalfHeightAdjust;

		[FieldOffset(4)]
		public float ScaledHalfHeightAdjust;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __CanJumpInternal_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.Character";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Mesh;

	internal static int __PropertyOffset_CharacterMovement;

	internal static int __PropertyOffset_CapsuleComponent;

	internal static int __PropertyOffset_BasedMovement;

	private FBasedMovementInfo? _BasedMovement;

	internal static int __PropertyOffset_ReplicatedBasedMovement;

	private FBasedMovementInfo? _ReplicatedBasedMovement;

	internal static int __PropertyOffset_AnimRootMotionTranslationScale;

	internal static int __PropertyOffset_BaseTranslationOffset;

	internal static int __PropertyOffset_BaseRotationOffset;

	internal static int __PropertyOffset_ReplicatedServerLastTransformUpdateTimeStamp;

	internal static int __PropertyOffset_ReplayLastTransformUpdateTimeStamp;

	internal static int __PropertyOffset_ReplicatedMovementMode;

	internal static int __PropertyOffset_bInBaseReplication;

	internal static int __PropertyOffset_CrouchedEyeHeight;

	internal static int __PropertyOffset_bIsCrouched;

	internal static byte __PropertyMask_bIsCrouched;

	internal static int __PropertyOffset_bProxyIsJumpForceApplied;

	internal static byte __PropertyMask_bProxyIsJumpForceApplied;

	internal static int __PropertyOffset_bPressedJump;

	internal static byte __PropertyMask_bPressedJump;

	internal static int __PropertyOffset_bClientUpdating;

	internal static byte __PropertyMask_bClientUpdating;

	internal static int __PropertyOffset_bClientWasFalling;

	internal static byte __PropertyMask_bClientWasFalling;

	internal static int __PropertyOffset_bClientResimulateRootMotion;

	internal static byte __PropertyMask_bClientResimulateRootMotion;

	internal static int __PropertyOffset_bClientResimulateRootMotionSources;

	internal static byte __PropertyMask_bClientResimulateRootMotionSources;

	internal static int __PropertyOffset_bSimGravityDisabled;

	internal static byte __PropertyMask_bSimGravityDisabled;

	internal static int __PropertyOffset_bClientCheckEncroachmentOnNetUpdate;

	internal static byte __PropertyMask_bClientCheckEncroachmentOnNetUpdate;

	internal static int __PropertyOffset_bServerMoveIgnoreRootMotion;

	internal static byte __PropertyMask_bServerMoveIgnoreRootMotion;

	internal static int __PropertyOffset_bWasJumping;

	internal static byte __PropertyMask_bWasJumping;

	internal static int __PropertyOffset_JumpKeyHoldTime;

	internal static int __PropertyOffset_JumpForceTimeRemaining;

	internal static int __PropertyOffset_ProxyJumpForceStartedTime;

	internal static int __PropertyOffset_JumpMaxHoldTime;

	internal static int __PropertyOffset_JumpMaxCount;

	internal static int __PropertyOffset_JumpCurrentCount;

	internal static int __PropertyOffset_JumpCurrentCountPreJump;

	internal static int __PropertyOffset_OnReachedJumpApex;

	private FCharacterReachedApexSignature? _OnReachedJumpApex;

	internal static int __PropertyOffset_MovementModeChangedDelegate;

	private FMovementModeChangedSignature? _MovementModeChangedDelegate;

	internal static int __PropertyOffset_OnCharacterMovementUpdated;

	private FCharacterMovementUpdatedSignature? _OnCharacterMovementUpdated;

	internal static int __PropertyOffset_ClientRootMotionParams;

	private FRootMotionMovementParams? _ClientRootMotionParams;

	public unsafe USkeletalMeshComponent? Mesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_Mesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Mesh), value);
		}
	}

	public unsafe UCharacterMovementComponent? CharacterMovement
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCharacterMovementComponent>((void**)(NativePtr + __PropertyOffset_CharacterMovement));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CharacterMovement), value);
		}
	}

	public unsafe UCapsuleComponent? CapsuleComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCapsuleComponent>((void**)(NativePtr + __PropertyOffset_CapsuleComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CapsuleComponent), value);
		}
	}

	public FBasedMovementInfo BasedMovement
	{
		get
		{
			FastCheckIsValid();
			return _BasedMovement ?? (_BasedMovement = new FBasedMovementInfo(NativePtr + __PropertyOffset_BasedMovement, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FBasedMovementInfo.StaticStruct(), NativePtr + __PropertyOffset_BasedMovement, value.NativePtr);
		}
	}

	public FBasedMovementInfo ReplicatedBasedMovement
	{
		get
		{
			FastCheckIsValid();
			return _ReplicatedBasedMovement ?? (_ReplicatedBasedMovement = new FBasedMovementInfo(NativePtr + __PropertyOffset_ReplicatedBasedMovement, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FBasedMovementInfo.StaticStruct(), NativePtr + __PropertyOffset_ReplicatedBasedMovement, value.NativePtr);
		}
	}

	public unsafe float AnimRootMotionTranslationScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimRootMotionTranslationScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimRootMotionTranslationScale) = value;
		}
	}

	public unsafe FVector BaseTranslationOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_BaseTranslationOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_BaseTranslationOffset) = value;
		}
	}

	public unsafe FQuat BaseRotationOffset
	{
		get
		{
			return *(FQuat*)(NativePtr + __PropertyOffset_BaseRotationOffset);
		}
		set
		{
			*(FQuat*)(NativePtr + __PropertyOffset_BaseRotationOffset) = value;
		}
	}

	public unsafe float ReplicatedServerLastTransformUpdateTimeStamp
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ReplicatedServerLastTransformUpdateTimeStamp);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ReplicatedServerLastTransformUpdateTimeStamp) = value;
		}
	}

	public unsafe float ReplayLastTransformUpdateTimeStamp
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ReplayLastTransformUpdateTimeStamp);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ReplayLastTransformUpdateTimeStamp) = value;
		}
	}

	public unsafe byte ReplicatedMovementMode
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_ReplicatedMovementMode);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_ReplicatedMovementMode) = value;
		}
	}

	public unsafe bool bInBaseReplication
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInBaseReplication);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInBaseReplication) = value;
		}
	}

	public unsafe float CrouchedEyeHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CrouchedEyeHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CrouchedEyeHeight) = value;
		}
	}

	public unsafe bool bIsCrouched
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsCrouched) & __PropertyMask_bIsCrouched) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsCrouched) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsCrouched) & ~__PropertyMask_bIsCrouched) | (value ? __PropertyMask_bIsCrouched : 0));
		}
	}

	public unsafe bool bProxyIsJumpForceApplied
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bProxyIsJumpForceApplied) & __PropertyMask_bProxyIsJumpForceApplied) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bProxyIsJumpForceApplied) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bProxyIsJumpForceApplied) & ~__PropertyMask_bProxyIsJumpForceApplied) | (value ? __PropertyMask_bProxyIsJumpForceApplied : 0));
		}
	}

	public unsafe bool bPressedJump
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPressedJump) & __PropertyMask_bPressedJump) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPressedJump) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPressedJump) & ~__PropertyMask_bPressedJump) | (value ? __PropertyMask_bPressedJump : 0));
		}
	}

	public unsafe bool bClientUpdating
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bClientUpdating) & __PropertyMask_bClientUpdating) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bClientUpdating) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bClientUpdating) & ~__PropertyMask_bClientUpdating) | (value ? __PropertyMask_bClientUpdating : 0));
		}
	}

	public unsafe bool bClientWasFalling
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bClientWasFalling) & __PropertyMask_bClientWasFalling) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bClientWasFalling) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bClientWasFalling) & ~__PropertyMask_bClientWasFalling) | (value ? __PropertyMask_bClientWasFalling : 0));
		}
	}

	public unsafe bool bClientResimulateRootMotion
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bClientResimulateRootMotion) & __PropertyMask_bClientResimulateRootMotion) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bClientResimulateRootMotion) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bClientResimulateRootMotion) & ~__PropertyMask_bClientResimulateRootMotion) | (value ? __PropertyMask_bClientResimulateRootMotion : 0));
		}
	}

	public unsafe bool bClientResimulateRootMotionSources
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bClientResimulateRootMotionSources) & __PropertyMask_bClientResimulateRootMotionSources) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bClientResimulateRootMotionSources) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bClientResimulateRootMotionSources) & ~__PropertyMask_bClientResimulateRootMotionSources) | (value ? __PropertyMask_bClientResimulateRootMotionSources : 0));
		}
	}

	public unsafe bool bSimGravityDisabled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSimGravityDisabled) & __PropertyMask_bSimGravityDisabled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSimGravityDisabled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSimGravityDisabled) & ~__PropertyMask_bSimGravityDisabled) | (value ? __PropertyMask_bSimGravityDisabled : 0));
		}
	}

	public unsafe bool bClientCheckEncroachmentOnNetUpdate
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bClientCheckEncroachmentOnNetUpdate) & __PropertyMask_bClientCheckEncroachmentOnNetUpdate) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bClientCheckEncroachmentOnNetUpdate) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bClientCheckEncroachmentOnNetUpdate) & ~__PropertyMask_bClientCheckEncroachmentOnNetUpdate) | (value ? __PropertyMask_bClientCheckEncroachmentOnNetUpdate : 0));
		}
	}

	public unsafe bool bServerMoveIgnoreRootMotion
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bServerMoveIgnoreRootMotion) & __PropertyMask_bServerMoveIgnoreRootMotion) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bServerMoveIgnoreRootMotion) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bServerMoveIgnoreRootMotion) & ~__PropertyMask_bServerMoveIgnoreRootMotion) | (value ? __PropertyMask_bServerMoveIgnoreRootMotion : 0));
		}
	}

	public unsafe bool bWasJumping
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bWasJumping) & __PropertyMask_bWasJumping) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bWasJumping) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bWasJumping) & ~__PropertyMask_bWasJumping) | (value ? __PropertyMask_bWasJumping : 0));
		}
	}

	public unsafe float JumpKeyHoldTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_JumpKeyHoldTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_JumpKeyHoldTime) = value;
		}
	}

	public unsafe float JumpForceTimeRemaining
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_JumpForceTimeRemaining);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_JumpForceTimeRemaining) = value;
		}
	}

	public unsafe float ProxyJumpForceStartedTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ProxyJumpForceStartedTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ProxyJumpForceStartedTime) = value;
		}
	}

	public unsafe float JumpMaxHoldTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_JumpMaxHoldTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_JumpMaxHoldTime) = value;
		}
	}

	public unsafe int JumpMaxCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_JumpMaxCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_JumpMaxCount) = value;
		}
	}

	public unsafe int JumpCurrentCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_JumpCurrentCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_JumpCurrentCount) = value;
		}
	}

	public unsafe int JumpCurrentCountPreJump
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_JumpCurrentCountPreJump);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_JumpCurrentCountPreJump) = value;
		}
	}

	public FCharacterReachedApexSignature OnReachedJumpApex
	{
		get
		{
			FastCheckIsValid();
			return _OnReachedJumpApex ?? (_OnReachedJumpApex = new FCharacterReachedApexSignature(NativePtr + __PropertyOffset_OnReachedJumpApex, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnReachedJumpApex, value?.NativePtr ?? 0);
		}
	}

	public FMovementModeChangedSignature MovementModeChangedDelegate
	{
		get
		{
			FastCheckIsValid();
			return _MovementModeChangedDelegate ?? (_MovementModeChangedDelegate = new FMovementModeChangedSignature(NativePtr + __PropertyOffset_MovementModeChangedDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_MovementModeChangedDelegate, value?.NativePtr ?? 0);
		}
	}

	public FCharacterMovementUpdatedSignature OnCharacterMovementUpdated
	{
		get
		{
			FastCheckIsValid();
			return _OnCharacterMovementUpdated ?? (_OnCharacterMovementUpdated = new FCharacterMovementUpdatedSignature(NativePtr + __PropertyOffset_OnCharacterMovementUpdated, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnCharacterMovementUpdated, value?.NativePtr ?? 0);
		}
	}

	public FRootMotionMovementParams ClientRootMotionParams
	{
		get
		{
			FastCheckIsValid();
			return _ClientRootMotionParams ?? (_ClientRootMotionParams = new FRootMotionMovementParams(NativePtr + __PropertyOffset_ClientRootMotionParams, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FRootMotionMovementParams.StaticStruct(), NativePtr + __PropertyOffset_ClientRootMotionParams, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ACharacter()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ACharacter(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnCrouch(bool bClientSimulation = false)
	{
		__UnCrouch_Internal(NativePtr, bClientSimulation);
	}

	public void StopJumping()
	{
		__StopJumping_Internal(NativePtr);
	}

	public void StopAnimMontage(UAnimMontage? AnimMontage = null)
	{
		__StopAnimMontage_Internal(NativePtr, AnimMontage?.NativePtr ?? IntPtr.Zero);
	}

	public void SetKuroReplicatedMovementMode(byte Mode)
	{
		__SetKuroReplicatedMovementMode_Internal(NativePtr, Mode);
	}

	public void SetAnimRootMotionTranslationScale(float InAnimRootMotionTranslationScale = 1f)
	{
		__SetAnimRootMotionTranslationScale_Internal(NativePtr, InAnimRootMotionTranslationScale);
	}

	public void ServerMoveOld(float OldTimeStamp, FVector_NetQuantize10 OldAccel, byte OldMoveFlags)
	{
		__ServerMoveOld_Internal(NativePtr, OldTimeStamp, OldAccel, OldMoveFlags);
	}

	public void ServerMoveNoBase(float TimeStamp, FVector_NetQuantize10 InAccel, FVector_NetQuantize100 ClientLoc, byte CompressedMoveFlags, byte ClientRoll, uint View, byte ClientMovementMode)
	{
		__ServerMoveNoBase_Internal(NativePtr, TimeStamp, InAccel, ClientLoc, CompressedMoveFlags, ClientRoll, View, ClientMovementMode);
	}

	public void ServerMoveDualNoBase(float TimeStamp0, FVector_NetQuantize10 InAccel0, byte PendingFlags, uint View0, float TimeStamp, FVector_NetQuantize10 InAccel, FVector_NetQuantize100 ClientLoc, byte NewFlags, byte ClientRoll, uint View, byte ClientMovementMode)
	{
		__ServerMoveDualNoBase_Internal(NativePtr, TimeStamp0, InAccel0, PendingFlags, View0, TimeStamp, InAccel, ClientLoc, NewFlags, ClientRoll, View, ClientMovementMode);
	}

	public void ServerMoveDualHybridRootMotion(float TimeStamp0, FVector_NetQuantize10 InAccel0, byte PendingFlags, uint View0, float TimeStamp, FVector_NetQuantize10 InAccel, FVector_NetQuantize100 ClientLoc, byte NewFlags, byte ClientRoll, uint View, UPrimitiveComponent? ClientMovementBase, FName ClientBaseBoneName, byte ClientMovementMode)
	{
		__ServerMoveDualHybridRootMotion_Internal(NativePtr, TimeStamp0, InAccel0, PendingFlags, View0, TimeStamp, InAccel, ClientLoc, NewFlags, ClientRoll, View, ClientMovementBase?.NativePtr ?? IntPtr.Zero, ClientBaseBoneName, ClientMovementMode);
	}

	public void ServerMoveDual(float TimeStamp0, FVector_NetQuantize10 InAccel0, byte PendingFlags, uint View0, float TimeStamp, FVector_NetQuantize10 InAccel, FVector_NetQuantize100 ClientLoc, byte NewFlags, byte ClientRoll, uint View, UPrimitiveComponent? ClientMovementBase, FName ClientBaseBoneName, byte ClientMovementMode)
	{
		__ServerMoveDual_Internal(NativePtr, TimeStamp0, InAccel0, PendingFlags, View0, TimeStamp, InAccel, ClientLoc, NewFlags, ClientRoll, View, ClientMovementBase?.NativePtr ?? IntPtr.Zero, ClientBaseBoneName, ClientMovementMode);
	}

	public void ServerMove(float TimeStamp, FVector_NetQuantize10 InAccel, FVector_NetQuantize100 ClientLoc, byte CompressedMoveFlags, byte ClientRoll, uint View, UPrimitiveComponent? ClientMovementBase, FName ClientBaseBoneName, byte ClientMovementMode)
	{
		__ServerMove_Internal(NativePtr, TimeStamp, InAccel, ClientLoc, CompressedMoveFlags, ClientRoll, View, ClientMovementBase?.NativePtr ?? IntPtr.Zero, ClientBaseBoneName, ClientMovementMode);
	}

	public unsafe void RootMotionDebugClientPrintOnScreen(string InString)
	{
		FString InString2 = FString.AllocTemp(InString);
		__RootMotionDebugClientPrintOnScreen_Internal(NativePtr, in InString2);
		FString.NativeDestruct(&InString2);
	}

	public float PlayAnimMontage(UAnimMontage? AnimMontage, float InPlayRate = 1f, FName StartSectionName = default(FName))
	{
		return __PlayAnimMontage_Internal(NativePtr, AnimMontage?.NativePtr ?? IntPtr.Zero, InPlayRate, StartSectionName);
	}

	public virtual void OnWalkingOffLedge(in FVector PreviousFloorImpactNormal, in FVector PreviousFloorContactNormal, in FVector PreviousLocation, float TimeDelta)
	{
		__OnWalkingOffLedge_Internal(NativePtr, in PreviousFloorImpactNormal, in PreviousFloorContactNormal, in PreviousLocation, TimeDelta);
	}

	protected virtual void OnWalkingOffLedge_Implementation(in FVector PreviousFloorImpactNormal, in FVector PreviousFloorContactNormal, in FVector PreviousLocation, float TimeDelta)
	{
		__OnWalkingOffLedge_Implementation_Internal(NativePtr, in PreviousFloorImpactNormal, in PreviousFloorContactNormal, in PreviousLocation, TimeDelta);
	}

	public void OnRep_RootMotion()
	{
		__OnRep_RootMotion_Internal(NativePtr);
	}

	public void OnRep_ReplicatedBasedMovement()
	{
		__OnRep_ReplicatedBasedMovement_Internal(NativePtr);
	}

	public void OnRep_ReplayLastTransformUpdateTimeStamp()
	{
		__OnRep_ReplayLastTransformUpdateTimeStamp_Internal(NativePtr);
	}

	public void OnRep_KuroRootMotion()
	{
		__OnRep_KuroRootMotion_Internal(NativePtr);
	}

	public void OnRep_IsCrouched()
	{
		__OnRep_IsCrouched_Internal(NativePtr);
	}

	public virtual void OnLaunched(FVector LaunchVelocity, bool bXYOverride, bool bZOverride)
	{
		__OnLaunched_Internal(NativePtr, LaunchVelocity, bXYOverride, bZOverride);
	}

	public virtual void OnLanded(in FHitResult? Hit)
	{
		__OnLanded_Internal(NativePtr, (Hit ?? new FHitResult()).NativePtr);
	}

	public virtual void OnJumped()
	{
		__OnJumped_Internal(NativePtr);
	}

	protected virtual void OnJumped_Implementation()
	{
		__OnJumped_Implementation_Internal(NativePtr);
	}

	public void LaunchCharacter(FVector LaunchVelocity, bool bXYOverride, bool bZOverride)
	{
		__LaunchCharacter_Internal(NativePtr, LaunchVelocity, bXYOverride, bZOverride);
	}

	public void KuroPreNetReceive()
	{
		__KuroPreNetReceive_Internal(NativePtr);
	}

	public void KuroPostNetReceive()
	{
		__KuroPostNetReceive_Internal(NativePtr);
	}

	public void Kuro_OnRep_ReplicatedBasedMovement()
	{
		__Kuro_OnRep_ReplicatedBasedMovement_Internal(NativePtr);
	}

	public bool Kuro_IsJumpProvidingForce()
	{
		return __Kuro_IsJumpProvidingForce_Internal(NativePtr);
	}

	public virtual void K2_UpdateCustomMovement(float DeltaTime)
	{
		__K2_UpdateCustomMovement_Internal(NativePtr, DeltaTime);
	}

	public virtual void K2_OnStartCrouch(float HalfHeightAdjust, float ScaledHalfHeightAdjust)
	{
		__K2_OnStartCrouch_Internal(NativePtr, HalfHeightAdjust, ScaledHalfHeightAdjust);
	}

	public virtual void K2_OnMovementModeChanged(EMovementMode PrevMovementMode, EMovementMode NewMovementMode, byte PrevCustomMode, byte NewCustomMode)
	{
		__K2_OnMovementModeChanged_Internal(NativePtr, PrevMovementMode, NewMovementMode, PrevCustomMode, NewCustomMode);
	}

	public virtual void K2_OnEndCrouch(float HalfHeightAdjust, float ScaledHalfHeightAdjust)
	{
		__K2_OnEndCrouch_Internal(NativePtr, HalfHeightAdjust, ScaledHalfHeightAdjust);
	}

	public void Jump()
	{
		__Jump_Internal(NativePtr);
	}

	public bool IsPlayingRootMotion()
	{
		return __IsPlayingRootMotion_Internal(NativePtr);
	}

	public bool IsPlayingNetworkedRootMotionMontage()
	{
		return __IsPlayingNetworkedRootMotionMontage_Internal(NativePtr);
	}

	public bool IsKuroForceFlying()
	{
		return __IsKuroForceFlying_Internal(NativePtr);
	}

	public bool IsJumpProvidingForce()
	{
		return __IsJumpProvidingForce_Internal(NativePtr);
	}

	public bool HasAnyRootMotion()
	{
		return __HasAnyRootMotion_Internal(NativePtr);
	}

	public byte GetKuroReplicatedMovementMode()
	{
		return __GetKuroReplicatedMovementMode_Internal(NativePtr);
	}

	public UAnimMontage? GetCurrentMontage()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimMontage>(__GetCurrentMontage_Internal(NativePtr));
	}

	public FVector GetBaseTranslationOffset()
	{
		return __GetBaseTranslationOffset_Internal(NativePtr);
	}

	public FRotator GetBaseRotationOffsetRotator()
	{
		return __GetBaseRotationOffsetRotator_Internal(NativePtr);
	}

	public float GetAnimRootMotionTranslationScale()
	{
		return __GetAnimRootMotionTranslationScale_Internal(NativePtr);
	}

	public void Crouch(bool bClientSimulation = false)
	{
		__Crouch_Internal(NativePtr, bClientSimulation);
	}

	public void ClientVeryShortAdjustPosition(float TimeStamp, FVector NewLoc, UPrimitiveComponent? NewBase, FName NewBaseBoneName, bool bHasBase, bool bBaseRelativePosition, byte ServerMovementMode)
	{
		__ClientVeryShortAdjustPosition_Internal(NativePtr, TimeStamp, NewLoc, NewBase?.NativePtr ?? IntPtr.Zero, NewBaseBoneName, bHasBase, bBaseRelativePosition, ServerMovementMode);
	}

	public void ClientCheatWalk()
	{
		__ClientCheatWalk_Internal(NativePtr);
	}

	public void ClientCheatGhost()
	{
		__ClientCheatGhost_Internal(NativePtr);
	}

	public void ClientCheatFly()
	{
		__ClientCheatFly_Internal(NativePtr);
	}

	public void ClientAdjustRootMotionPosition(float TimeStamp, float ServerMontageTrackPosition, FVector ServerLoc, FVector_NetQuantizeNormal ServerRotation, float ServerVelZ, UPrimitiveComponent? ServerBase, FName ServerBoneName, bool bHasBase, bool bBaseRelativePosition, byte ServerMovementMode)
	{
		__ClientAdjustRootMotionPosition_Internal(NativePtr, TimeStamp, ServerMontageTrackPosition, ServerLoc, ServerRotation, ServerVelZ, ServerBase?.NativePtr ?? IntPtr.Zero, ServerBoneName, bHasBase, bBaseRelativePosition, ServerMovementMode);
	}

	public void ClientAdjustPosition(float TimeStamp, FVector NewLoc, FVector NewVel, UPrimitiveComponent? NewBase, FName NewBaseBoneName, bool bHasBase, bool bBaseRelativePosition, byte ServerMovementMode)
	{
		__ClientAdjustPosition_Internal(NativePtr, TimeStamp, NewLoc, NewVel, NewBase?.NativePtr ?? IntPtr.Zero, NewBaseBoneName, bHasBase, bBaseRelativePosition, ServerMovementMode);
	}

	public void ClientAckGoodMove(float TimeStamp)
	{
		__ClientAckGoodMove_Internal(NativePtr, TimeStamp);
	}

	public virtual bool CanJumpInternal()
	{
		return __CanJumpInternal_Internal(NativePtr);
	}

	protected virtual bool CanJumpInternal_Implementation()
	{
		return __CanJumpInternal_Implementation_Internal(NativePtr);
	}

	public bool CanJump()
	{
		return __CanJump_Internal(NativePtr);
	}

	public bool CanCrouch()
	{
		return __CanCrouch_Internal(NativePtr);
	}

	public void CacheInitialMeshOffset(FVector MeshRelativeLocation, FRotator MeshRelativeRotation)
	{
		__CacheInitialMeshOffset_Internal(NativePtr, MeshRelativeLocation, MeshRelativeRotation);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnCrouch_Internal(nint @this, bool bClientSimulation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopJumping_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAnimMontage_Internal(nint @this, nint AnimMontage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroReplicatedMovementMode_Internal(nint @this, byte Mode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimRootMotionTranslationScale_Internal(nint @this, float InAnimRootMotionTranslationScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerMoveOld_Internal(nint @this, float OldTimeStamp, FVector_NetQuantize10 OldAccel, byte OldMoveFlags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerMoveNoBase_Internal(nint @this, float TimeStamp, FVector_NetQuantize10 InAccel, FVector_NetQuantize100 ClientLoc, byte CompressedMoveFlags, byte ClientRoll, uint View, byte ClientMovementMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerMoveDualNoBase_Internal(nint @this, float TimeStamp0, FVector_NetQuantize10 InAccel0, byte PendingFlags, uint View0, float TimeStamp, FVector_NetQuantize10 InAccel, FVector_NetQuantize100 ClientLoc, byte NewFlags, byte ClientRoll, uint View, byte ClientMovementMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerMoveDualHybridRootMotion_Internal(nint @this, float TimeStamp0, FVector_NetQuantize10 InAccel0, byte PendingFlags, uint View0, float TimeStamp, FVector_NetQuantize10 InAccel, FVector_NetQuantize100 ClientLoc, byte NewFlags, byte ClientRoll, uint View, nint ClientMovementBase, FName ClientBaseBoneName, byte ClientMovementMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerMoveDual_Internal(nint @this, float TimeStamp0, FVector_NetQuantize10 InAccel0, byte PendingFlags, uint View0, float TimeStamp, FVector_NetQuantize10 InAccel, FVector_NetQuantize100 ClientLoc, byte NewFlags, byte ClientRoll, uint View, nint ClientMovementBase, FName ClientBaseBoneName, byte ClientMovementMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerMove_Internal(nint @this, float TimeStamp, FVector_NetQuantize10 InAccel, FVector_NetQuantize100 ClientLoc, byte CompressedMoveFlags, byte ClientRoll, uint View, nint ClientMovementBase, FName ClientBaseBoneName, byte ClientMovementMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RootMotionDebugClientPrintOnScreen_Internal(nint @this, in FString InString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __PlayAnimMontage_Internal(nint @this, nint AnimMontage, float InPlayRate, FName StartSectionName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnWalkingOffLedge_Internal(nint @this, in FVector PreviousFloorImpactNormal, in FVector PreviousFloorContactNormal, in FVector PreviousLocation, float TimeDelta);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnWalkingOffLedge_Implementation_Internal(nint @this, in FVector PreviousFloorImpactNormal, in FVector PreviousFloorContactNormal, in FVector PreviousLocation, float TimeDelta);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_RootMotion_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_ReplicatedBasedMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_ReplayLastTransformUpdateTimeStamp_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_KuroRootMotion_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_IsCrouched_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnLaunched_Internal(nint @this, FVector LaunchVelocity, bool bXYOverride, bool bZOverride);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnLanded_Internal(nint @this, nint Hit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnJumped_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnJumped_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LaunchCharacter_Internal(nint @this, FVector LaunchVelocity, bool bXYOverride, bool bZOverride);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroPreNetReceive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroPostNetReceive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Kuro_OnRep_ReplicatedBasedMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Kuro_IsJumpProvidingForce_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_UpdateCustomMovement_Internal(nint @this, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_OnStartCrouch_Internal(nint @this, float HalfHeightAdjust, float ScaledHalfHeightAdjust);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_OnMovementModeChanged_Internal(nint @this, TEnumAsByte<EMovementMode> PrevMovementMode, TEnumAsByte<EMovementMode> NewMovementMode, byte PrevCustomMode, byte NewCustomMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_OnEndCrouch_Internal(nint @this, float HalfHeightAdjust, float ScaledHalfHeightAdjust);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Jump_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPlayingRootMotion_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPlayingNetworkedRootMotionMontage_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsKuroForceFlying_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsJumpProvidingForce_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasAnyRootMotion_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern byte __GetKuroReplicatedMovementMode_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrentMontage_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetBaseTranslationOffset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetBaseRotationOffsetRotator_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAnimRootMotionTranslationScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Crouch_Internal(nint @this, bool bClientSimulation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientVeryShortAdjustPosition_Internal(nint @this, float TimeStamp, FVector NewLoc, nint NewBase, FName NewBaseBoneName, bool bHasBase, bool bBaseRelativePosition, byte ServerMovementMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientCheatWalk_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientCheatGhost_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientCheatFly_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientAdjustRootMotionPosition_Internal(nint @this, float TimeStamp, float ServerMontageTrackPosition, FVector ServerLoc, FVector_NetQuantizeNormal ServerRotation, float ServerVelZ, nint ServerBase, FName ServerBoneName, bool bHasBase, bool bBaseRelativePosition, byte ServerMovementMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientAdjustPosition_Internal(nint @this, float TimeStamp, FVector NewLoc, FVector NewVel, nint NewBase, FName NewBaseBoneName, bool bHasBase, bool bBaseRelativePosition, byte ServerMovementMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientAckGoodMove_Internal(nint @this, float TimeStamp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CanJumpInternal_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CanJumpInternal_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CanJump_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CanCrouch_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CacheInitialMeshOffset_Internal(nint @this, FVector MeshRelativeLocation, FRotator MeshRelativeRotation);

	static ACharacter()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Character");
	}

	protected ACharacter(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
