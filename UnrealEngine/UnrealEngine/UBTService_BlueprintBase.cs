using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BTService_BlueprintBase")]
[UnrealStructLayout(192, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 192)]
public abstract class UBTService_BlueprintBase : UBTService, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ReceiveTickAI_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerController;

		[FieldOffset(8)]
		public nint ControlledPawn;

		[FieldOffset(16)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerActor;

		[FieldOffset(8)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ReceiveSearchStartAI_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerController;

		[FieldOffset(8)]
		public nint ControlledPawn;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveSearchStart_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerActor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ReceiveDeactivationAI_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerController;

		[FieldOffset(8)]
		public nint ControlledPawn;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveDeactivation_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerActor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ReceiveActivationAI_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerController;

		[FieldOffset(8)]
		public nint ControlledPawn;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveActivation_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerActor;
	}

	public new const string __ObjectPath = "/Script/AIModule.BTService_BlueprintBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AIOwner;

	internal static int __PropertyOffset_ActorOwner;

	internal static int __PropertyOffset_bShowPropertyDetails;

	internal static byte __PropertyMask_bShowPropertyDetails;

	internal static int __PropertyOffset_bShowEventDetails;

	internal static byte __PropertyMask_bShowEventDetails;

	public unsafe AAIController? AIOwner
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AAIController>((void**)(NativePtr + __PropertyOffset_AIOwner));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AIOwner), value);
		}
	}

	public unsafe AActor? ActorOwner
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_ActorOwner));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ActorOwner), value);
		}
	}

	public unsafe bool bShowPropertyDetails
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShowPropertyDetails) & __PropertyMask_bShowPropertyDetails) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShowPropertyDetails) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShowPropertyDetails) & ~__PropertyMask_bShowPropertyDetails) | (value ? __PropertyMask_bShowPropertyDetails : 0));
		}
	}

	public unsafe bool bShowEventDetails
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShowEventDetails) & __PropertyMask_bShowEventDetails) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShowEventDetails) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShowEventDetails) & ~__PropertyMask_bShowEventDetails) | (value ? __PropertyMask_bShowEventDetails : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public virtual void ReceiveTickAI(AAIController? OwnerController, APawn? ControlledPawn, float DeltaSeconds)
	{
		__ReceiveTickAI_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero, DeltaSeconds);
	}

	public virtual void ReceiveTick(AActor? OwnerActor, float DeltaSeconds)
	{
		__ReceiveTick_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero, DeltaSeconds);
	}

	public virtual void ReceiveSearchStartAI(AAIController? OwnerController, APawn? ControlledPawn)
	{
		__ReceiveSearchStartAI_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveSearchStart(AActor? OwnerActor)
	{
		__ReceiveSearchStart_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveDeactivationAI(AAIController? OwnerController, APawn? ControlledPawn)
	{
		__ReceiveDeactivationAI_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveDeactivation(AActor? OwnerActor)
	{
		__ReceiveDeactivation_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveActivationAI(AAIController? OwnerController, APawn? ControlledPawn)
	{
		__ReceiveActivationAI_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveActivation(AActor? OwnerActor)
	{
		__ReceiveActivation_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero);
	}

	public bool IsServiceActive()
	{
		return __IsServiceActive_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveTickAI_Internal(nint @this, nint OwnerController, nint ControlledPawn, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveTick_Internal(nint @this, nint OwnerActor, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveSearchStartAI_Internal(nint @this, nint OwnerController, nint ControlledPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveSearchStart_Internal(nint @this, nint OwnerActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveDeactivationAI_Internal(nint @this, nint OwnerController, nint ControlledPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveDeactivation_Internal(nint @this, nint OwnerActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveActivationAI_Internal(nint @this, nint OwnerController, nint ControlledPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveActivation_Internal(nint @this, nint OwnerActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsServiceActive_Internal(nint @this);

	static UBTService_BlueprintBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.BTService_BlueprintBase");
	}

	protected UBTService_BlueprintBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UBTService_BlueprintBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
