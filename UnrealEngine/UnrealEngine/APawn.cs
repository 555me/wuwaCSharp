using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Pawn")]
[UnrealStructLayout(1136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1136)]
public class APawn : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveUnpossessed_FunctionParams
	{
		[FieldOffset(0)]
		public nint OldController;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceivePossessed_FunctionParams
	{
		[FieldOffset(0)]
		public nint NewController;
	}

	public new const string __ObjectPath = "/Script/Engine.Pawn";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bUseControllerRotationPitch;

	internal static byte __PropertyMask_bUseControllerRotationPitch;

	internal static int __PropertyOffset_bUseControllerRotationYaw;

	internal static byte __PropertyMask_bUseControllerRotationYaw;

	internal static int __PropertyOffset_bUseControllerRotationRoll;

	internal static byte __PropertyMask_bUseControllerRotationRoll;

	internal static int __PropertyOffset_bCanAffectNavigationGeneration;

	internal static byte __PropertyMask_bCanAffectNavigationGeneration;

	internal static int __PropertyOffset_BaseEyeHeight;

	internal static int __PropertyOffset_AutoPossessAI;

	internal static int __PropertyOffset_RemoteViewPitch;

	internal static int __PropertyOffset_AIControllerClass;

	internal static int __PropertyOffset_LastHitBy;

	internal static int __PropertyOffset_Controller;

	internal static int __PropertyOffset_ControlInputVector;

	internal static int __PropertyOffset_LastControlInputVector;

	public unsafe bool bUseControllerRotationPitch
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseControllerRotationPitch) & __PropertyMask_bUseControllerRotationPitch) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseControllerRotationPitch) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseControllerRotationPitch) & ~__PropertyMask_bUseControllerRotationPitch) | (value ? __PropertyMask_bUseControllerRotationPitch : 0));
		}
	}

	public unsafe bool bUseControllerRotationYaw
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseControllerRotationYaw) & __PropertyMask_bUseControllerRotationYaw) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseControllerRotationYaw) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseControllerRotationYaw) & ~__PropertyMask_bUseControllerRotationYaw) | (value ? __PropertyMask_bUseControllerRotationYaw : 0));
		}
	}

	public unsafe bool bUseControllerRotationRoll
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseControllerRotationRoll) & __PropertyMask_bUseControllerRotationRoll) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseControllerRotationRoll) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseControllerRotationRoll) & ~__PropertyMask_bUseControllerRotationRoll) | (value ? __PropertyMask_bUseControllerRotationRoll : 0));
		}
	}

	public unsafe bool bCanAffectNavigationGeneration
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanAffectNavigationGeneration) & __PropertyMask_bCanAffectNavigationGeneration) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanAffectNavigationGeneration) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanAffectNavigationGeneration) & ~__PropertyMask_bCanAffectNavigationGeneration) | (value ? __PropertyMask_bCanAffectNavigationGeneration : 0));
		}
	}

	public unsafe float BaseEyeHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BaseEyeHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BaseEyeHeight) = value;
		}
	}

	public unsafe EAutoPossessAI AutoPossessAI
	{
		get
		{
			return *(EAutoPossessAI*)(NativePtr + __PropertyOffset_AutoPossessAI);
		}
		set
		{
			*(EAutoPossessAI*)(NativePtr + __PropertyOffset_AutoPossessAI) = value;
		}
	}

	public unsafe byte RemoteViewPitch
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_RemoteViewPitch);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_RemoteViewPitch) = value;
		}
	}

	public unsafe TSubclassOf<AController> AIControllerClass
	{
		get
		{
			return *(TSubclassOf<AController>*)(NativePtr + __PropertyOffset_AIControllerClass);
		}
		set
		{
			*(TSubclassOf<AController>*)(NativePtr + __PropertyOffset_AIControllerClass) = value;
		}
	}

	public unsafe AController? LastHitBy
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AController>((void**)(NativePtr + __PropertyOffset_LastHitBy));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LastHitBy), value);
		}
	}

	public unsafe AController? Controller
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AController>((void**)(NativePtr + __PropertyOffset_Controller));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Controller), value);
		}
	}

	public unsafe FVector ControlInputVector
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ControlInputVector);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ControlInputVector) = value;
		}
	}

	public unsafe FVector LastControlInputVector
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LastControlInputVector);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LastControlInputVector) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public APawn()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public APawn(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SpawnDefaultController()
	{
		__SpawnDefaultController_Internal(NativePtr);
	}

	public void SetCanAffectNavigationGeneration(bool bNewValue, bool bForceUpdate = false)
	{
		__SetCanAffectNavigationGeneration_Internal(NativePtr, bNewValue, bForceUpdate);
	}

	public virtual void ReceiveUnpossessed(AController? OldController)
	{
		__ReceiveUnpossessed_Internal(NativePtr, OldController?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceivePossessed(AController? NewController)
	{
		__ReceivePossessed_Internal(NativePtr, NewController?.NativePtr ?? IntPtr.Zero);
	}

	public void PawnMakeNoise(float Loudness, FVector NoiseLocation, bool bUseNoiseMakerLocation = true, AActor? NoiseMaker = null)
	{
		__PawnMakeNoise_Internal(NativePtr, Loudness, NoiseLocation, bUseNoiseMakerLocation, NoiseMaker?.NativePtr ?? IntPtr.Zero);
	}

	public void OnRep_PlayerState()
	{
		__OnRep_PlayerState_Internal(NativePtr);
	}

	public void OnRep_Controller()
	{
		__OnRep_Controller_Internal(NativePtr);
	}

	public void LaunchPawn(FVector LaunchVelocity, bool bXYOverride, bool bZOverride)
	{
		__LaunchPawn_Internal(NativePtr, LaunchVelocity, bXYOverride, bZOverride);
	}

	public FVector K2_GetMovementInputVector()
	{
		return __K2_GetMovementInputVector_Internal(NativePtr);
	}

	public bool IsPlayerControlled()
	{
		return __IsPlayerControlled_Internal(NativePtr);
	}

	public bool IsPawnControlled()
	{
		return __IsPawnControlled_Internal(NativePtr);
	}

	public bool IsMoveInputIgnored()
	{
		return __IsMoveInputIgnored_Internal(NativePtr);
	}

	public bool IsLocallyControlled()
	{
		return __IsLocallyControlled_Internal(NativePtr);
	}

	public bool IsControlled()
	{
		return __IsControlled_Internal(NativePtr);
	}

	public bool IsBotControlled()
	{
		return __IsBotControlled_Internal(NativePtr);
	}

	public FVector GetPendingMovementInputVector()
	{
		return __GetPendingMovementInputVector_Internal(NativePtr);
	}

	public FVector GetNavAgentLocation()
	{
		return __GetNavAgentLocation_Internal(NativePtr);
	}

	public UPawnMovementComponent? GetMovementComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UPawnMovementComponent>(__GetMovementComponent_Internal(NativePtr));
	}

	public static AActor? GetMovementBaseActor(APawn? Pawn)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetMovementBaseActor_Internal(Pawn?.NativePtr ?? IntPtr.Zero));
	}

	public FVector GetLastMovementInputVector()
	{
		return __GetLastMovementInputVector_Internal(NativePtr);
	}

	public FRotator GetControlRotation()
	{
		return __GetControlRotation_Internal(NativePtr);
	}

	public AController? GetController()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AController>(__GetController_Internal(NativePtr));
	}

	public FRotator GetBaseAimRotation()
	{
		return __GetBaseAimRotation_Internal(NativePtr);
	}

	public void DetachFromControllerPendingDestroy()
	{
		__DetachFromControllerPendingDestroy_Internal(NativePtr);
	}

	public void D_AddMovementInput(FVectorDouble WorldDirection, float ScaleValue = 1f, bool bForce = false)
	{
		__D_AddMovementInput_Internal(NativePtr, WorldDirection, ScaleValue, bForce);
	}

	public FVector ConsumeMovementInputVector()
	{
		return __ConsumeMovementInputVector_Internal(NativePtr);
	}

	public void AddMovementInput(FVector WorldDirection, float ScaleValue = 1f, bool bForce = false)
	{
		__AddMovementInput_Internal(NativePtr, WorldDirection, ScaleValue, bForce);
	}

	public void AddControllerYawInput(float Val)
	{
		__AddControllerYawInput_Internal(NativePtr, Val);
	}

	public void AddControllerRollInput(float Val)
	{
		__AddControllerRollInput_Internal(NativePtr, Val);
	}

	public void AddControllerPitchInput(float Val)
	{
		__AddControllerPitchInput_Internal(NativePtr, Val);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SpawnDefaultController_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCanAffectNavigationGeneration_Internal(nint @this, bool bNewValue, bool bForceUpdate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveUnpossessed_Internal(nint @this, nint OldController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceivePossessed_Internal(nint @this, nint NewController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PawnMakeNoise_Internal(nint @this, float Loudness, FVector NoiseLocation, bool bUseNoiseMakerLocation, nint NoiseMaker);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_PlayerState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_Controller_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LaunchPawn_Internal(nint @this, FVector LaunchVelocity, bool bXYOverride, bool bZOverride);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __K2_GetMovementInputVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPlayerControlled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPawnControlled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsMoveInputIgnored_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLocallyControlled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsControlled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsBotControlled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetPendingMovementInputVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetNavAgentLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMovementComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMovementBaseActor_Internal(nint Pawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLastMovementInputVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetControlRotation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetController_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetBaseAimRotation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DetachFromControllerPendingDestroy_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_AddMovementInput_Internal(nint @this, FVectorDouble WorldDirection, float ScaleValue, bool bForce);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __ConsumeMovementInputVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddMovementInput_Internal(nint @this, FVector WorldDirection, float ScaleValue, bool bForce);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddControllerYawInput_Internal(nint @this, float Val);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddControllerRollInput_Internal(nint @this, float Val);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddControllerPitchInput_Internal(nint @this, float Val);

	static APawn()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Pawn");
	}

	protected APawn(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
