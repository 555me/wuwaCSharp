using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BTTask_BlueprintBase")]
[UnrealStructLayout(208, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 208)]
public abstract class UBTTask_BlueprintBase : UBTTaskNode, IUnrealUObject, IUnrealObject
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
	protected ref struct __ReceiveExecuteAI_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerController;

		[FieldOffset(8)]
		public nint ControlledPawn;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveExecute_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerActor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ReceiveAbortAI_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerController;

		[FieldOffset(8)]
		public nint ControlledPawn;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveAbort_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerActor;
	}

	public new const string __ObjectPath = "/Script/AIModule.BTTask_BlueprintBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AIOwner;

	internal static int __PropertyOffset_ActorOwner;

	internal static int __PropertyOffset_bShowPropertyDetails;

	internal static byte __PropertyMask_bShowPropertyDetails;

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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetFinishOnMessageWithId(FName MessageName, int RequestID = -1)
	{
		__SetFinishOnMessageWithId_Internal(NativePtr, MessageName, RequestID);
	}

	public void SetFinishOnMessage(FName MessageName)
	{
		__SetFinishOnMessage_Internal(NativePtr, MessageName);
	}

	public virtual void ReceiveTickAI(AAIController? OwnerController, APawn? ControlledPawn, float DeltaSeconds)
	{
		__ReceiveTickAI_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero, DeltaSeconds);
	}

	public virtual void ReceiveTick(AActor? OwnerActor, float DeltaSeconds)
	{
		__ReceiveTick_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero, DeltaSeconds);
	}

	public virtual void ReceiveExecuteAI(AAIController? OwnerController, APawn? ControlledPawn)
	{
		__ReceiveExecuteAI_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveExecute(AActor? OwnerActor)
	{
		__ReceiveExecute_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveAbortAI(AAIController? OwnerController, APawn? ControlledPawn)
	{
		__ReceiveAbortAI_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveAbort(AActor? OwnerActor)
	{
		__ReceiveAbort_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero);
	}

	public bool IsTaskExecuting()
	{
		return __IsTaskExecuting_Internal(NativePtr);
	}

	public bool IsTaskAborting()
	{
		return __IsTaskAborting_Internal(NativePtr);
	}

	public void FinishExecute(bool bSuccess)
	{
		__FinishExecute_Internal(NativePtr, bSuccess);
	}

	public void FinishAbort()
	{
		__FinishAbort_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFinishOnMessageWithId_Internal(nint @this, FName MessageName, int RequestID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFinishOnMessage_Internal(nint @this, FName MessageName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveTickAI_Internal(nint @this, nint OwnerController, nint ControlledPawn, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveTick_Internal(nint @this, nint OwnerActor, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveExecuteAI_Internal(nint @this, nint OwnerController, nint ControlledPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveExecute_Internal(nint @this, nint OwnerActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveAbortAI_Internal(nint @this, nint OwnerController, nint ControlledPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveAbort_Internal(nint @this, nint OwnerActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsTaskExecuting_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsTaskAborting_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FinishExecute_Internal(nint @this, bool bSuccess);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FinishAbort_Internal(nint @this);

	static UBTTask_BlueprintBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.BTTask_BlueprintBase");
	}

	protected UBTTask_BlueprintBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UBTTask_BlueprintBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
