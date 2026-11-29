using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Controller")]
[UnrealStructLayout(1168, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1168)]
public abstract class AController : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveUnPossess_FunctionParams
	{
		[FieldOffset(0)]
		public nint UnpossessedPawn;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceivePossess_FunctionParams
	{
		[FieldOffset(0)]
		public nint PossessedPawn;
	}

	public new const string __ObjectPath = "/Script/Engine.Controller";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_StateName;

	internal static int __PropertyOffset_Pawn;

	internal static int __PropertyOffset_Character;

	internal static int __PropertyOffset_TransformComponent;

	internal static int __PropertyOffset_ControlRotation;

	internal static int __PropertyOffset_bAttachToPawn;

	internal static byte __PropertyMask_bAttachToPawn;

	public unsafe FName StateName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_StateName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_StateName) = value;
		}
	}

	public unsafe APawn? Pawn
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<APawn>((void**)(NativePtr + __PropertyOffset_Pawn));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Pawn), value);
		}
	}

	public unsafe ACharacter? Character
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ACharacter>((void**)(NativePtr + __PropertyOffset_Character));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Character), value);
		}
	}

	public unsafe USceneComponent? TransformComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_TransformComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TransformComponent), value);
		}
	}

	public unsafe FRotator ControlRotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_ControlRotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_ControlRotation) = value;
		}
	}

	public unsafe bool bAttachToPawn
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAttachToPawn) & __PropertyMask_bAttachToPawn) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAttachToPawn) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAttachToPawn) & ~__PropertyMask_bAttachToPawn) | (value ? __PropertyMask_bAttachToPawn : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void UnPossess()
	{
		__UnPossess_Internal(NativePtr);
	}

	public void StopMovement()
	{
		__StopMovement_Internal(NativePtr);
	}

	public void SetInitialLocationAndRotation(in FVector NewLocation, in FRotator NewRotation)
	{
		__SetInitialLocationAndRotation_Internal(NativePtr, in NewLocation, in NewRotation);
	}

	public void SetIgnoreMoveInput(bool bNewMoveInput)
	{
		__SetIgnoreMoveInput_Internal(NativePtr, bNewMoveInput);
	}

	public void SetIgnoreLookInput(bool bNewLookInput)
	{
		__SetIgnoreLookInput_Internal(NativePtr, bNewLookInput);
	}

	public void SetControlRotation(in FRotator NewRotation)
	{
		__SetControlRotation_Internal(NativePtr, in NewRotation);
	}

	public void ResetIgnoreMoveInput()
	{
		__ResetIgnoreMoveInput_Internal(NativePtr);
	}

	public void ResetIgnoreLookInput()
	{
		__ResetIgnoreLookInput_Internal(NativePtr);
	}

	public void ResetIgnoreInputFlags()
	{
		__ResetIgnoreInputFlags_Internal(NativePtr);
	}

	public virtual void ReceiveUnPossess(APawn? UnpossessedPawn)
	{
		__ReceiveUnPossess_Internal(NativePtr, UnpossessedPawn?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceivePossess(APawn? PossessedPawn)
	{
		__ReceivePossess_Internal(NativePtr, PossessedPawn?.NativePtr ?? IntPtr.Zero);
	}

	public void Possess(APawn? InPawn)
	{
		__Possess_Internal(NativePtr, InPawn?.NativePtr ?? IntPtr.Zero);
	}

	public void OnRep_PlayerState()
	{
		__OnRep_PlayerState_Internal(NativePtr);
	}

	public void OnRep_Pawn()
	{
		__OnRep_Pawn_Internal(NativePtr);
	}

	public bool LineOfSightTo(AActor? Other, FVector ViewPoint = default(FVector), bool bAlternateChecks = false)
	{
		return __LineOfSightTo_Internal(NativePtr, Other?.NativePtr ?? IntPtr.Zero, ViewPoint, bAlternateChecks);
	}

	public APawn? K2_GetPawn()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(__K2_GetPawn_Internal(NativePtr));
	}

	public bool IsPlayerController()
	{
		return __IsPlayerController_Internal(NativePtr);
	}

	public bool IsMoveInputIgnored()
	{
		return __IsMoveInputIgnored_Internal(NativePtr);
	}

	public bool IsLookInputIgnored()
	{
		return __IsLookInputIgnored_Internal(NativePtr);
	}

	public bool IsLocalPlayerController()
	{
		return __IsLocalPlayerController_Internal(NativePtr);
	}

	public bool IsLocalController()
	{
		return __IsLocalController_Internal(NativePtr);
	}

	public AActor? GetViewTarget()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetViewTarget_Internal(NativePtr));
	}

	public FRotator GetDesiredRotation()
	{
		return __GetDesiredRotation_Internal(NativePtr);
	}

	public FRotator GetControlRotation()
	{
		return __GetControlRotation_Internal(NativePtr);
	}

	public void ClientSetRotation(FRotator NewRotation, bool bResetCamera)
	{
		__ClientSetRotation_Internal(NativePtr, NewRotation, bResetCamera);
	}

	public void ClientSetLocation(FVector NewLocation, FRotator NewRotation)
	{
		__ClientSetLocation_Internal(NativePtr, NewLocation, NewRotation);
	}

	public APlayerController? CastToPlayerController()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APlayerController>(__CastToPlayerController_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnPossess_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInitialLocationAndRotation_Internal(nint @this, in FVector NewLocation, in FRotator NewRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIgnoreMoveInput_Internal(nint @this, bool bNewMoveInput);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIgnoreLookInput_Internal(nint @this, bool bNewLookInput);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetControlRotation_Internal(nint @this, in FRotator NewRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetIgnoreMoveInput_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetIgnoreLookInput_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetIgnoreInputFlags_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveUnPossess_Internal(nint @this, nint UnpossessedPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceivePossess_Internal(nint @this, nint PossessedPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Possess_Internal(nint @this, nint InPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_PlayerState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_Pawn_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LineOfSightTo_Internal(nint @this, nint Other, FVector ViewPoint, bool bAlternateChecks);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __K2_GetPawn_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPlayerController_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsMoveInputIgnored_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLookInputIgnored_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLocalPlayerController_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLocalController_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetViewTarget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetDesiredRotation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetControlRotation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientSetRotation_Internal(nint @this, FRotator NewRotation, bool bResetCamera);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientSetLocation_Internal(nint @this, FVector NewLocation, FRotator NewRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CastToPlayerController_Internal(nint @this);

	static AController()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Controller");
	}

	protected AController()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected AController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
