#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.BTDecorator_BlueprintBase")]
[UnrealStructLayout(200, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 200)]
public abstract class UBTDecorator_BlueprintBase : UBTDecorator, IUnrealUObject, IUnrealObject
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
	protected ref struct __ReceiveObserverDeactivatedAI_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerController;

		[FieldOffset(8)]
		public nint ControlledPawn;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveObserverDeactivated_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerActor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ReceiveObserverActivatedAI_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerController;

		[FieldOffset(8)]
		public nint ControlledPawn;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveObserverActivated_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerActor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ReceiveExecutionStartAI_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerController;

		[FieldOffset(8)]
		public nint ControlledPawn;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveExecutionStart_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerActor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ReceiveExecutionFinishAI_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerController;

		[FieldOffset(8)]
		public nint ControlledPawn;

		[FieldOffset(16)]
		public TEnumAsByte<EBTNodeResult> NodeResult;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ReceiveExecutionFinish_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerActor;

		[FieldOffset(8)]
		public TEnumAsByte<EBTNodeResult> NodeResult;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __PerformConditionCheckAI_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerController;

		[FieldOffset(8)]
		public nint ControlledPawn;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __PerformConditionCheck_FunctionParams
	{
		[FieldOffset(0)]
		public nint OwnerActor;

		[FieldOffset(8)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/AIModule.BTDecorator_BlueprintBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AIOwner;

	internal static int __PropertyOffset_ActorOwner;

	internal static int __PropertyOffset_ObservedKeyNames;

	private TArray<FName>? _ObservedKeyNames;

	internal static int __PropertyOffset_bShowPropertyDetails;

	internal static byte __PropertyMask_bShowPropertyDetails;

	internal static int __PropertyOffset_bCheckConditionOnlyBlackBoardChanges;

	internal static byte __PropertyMask_bCheckConditionOnlyBlackBoardChanges;

	internal static int __PropertyOffset_bIsObservingBB;

	internal static byte __PropertyMask_bIsObservingBB;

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

	public TArray<FName> ObservedKeyNames
	{
		get
		{
			FastCheckIsValid();
			return _ObservedKeyNames ?? (_ObservedKeyNames = new TArray<FName>(NativePtr + __PropertyOffset_ObservedKeyNames, this));
		}
		set
		{
			ObservedKeyNames.CopyAssign(value);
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

	public unsafe bool bCheckConditionOnlyBlackBoardChanges
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCheckConditionOnlyBlackBoardChanges) & __PropertyMask_bCheckConditionOnlyBlackBoardChanges) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCheckConditionOnlyBlackBoardChanges) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCheckConditionOnlyBlackBoardChanges) & ~__PropertyMask_bCheckConditionOnlyBlackBoardChanges) | (value ? __PropertyMask_bCheckConditionOnlyBlackBoardChanges : 0));
		}
	}

	public unsafe bool bIsObservingBB
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsObservingBB) & __PropertyMask_bIsObservingBB) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsObservingBB) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsObservingBB) & ~__PropertyMask_bIsObservingBB) | (value ? __PropertyMask_bIsObservingBB : 0));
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

	public virtual void ReceiveObserverDeactivatedAI(AAIController? OwnerController, APawn? ControlledPawn)
	{
		__ReceiveObserverDeactivatedAI_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveObserverDeactivated(AActor? OwnerActor)
	{
		__ReceiveObserverDeactivated_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveObserverActivatedAI(AAIController? OwnerController, APawn? ControlledPawn)
	{
		__ReceiveObserverActivatedAI_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveObserverActivated(AActor? OwnerActor)
	{
		__ReceiveObserverActivated_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveExecutionStartAI(AAIController? OwnerController, APawn? ControlledPawn)
	{
		__ReceiveExecutionStartAI_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveExecutionStart(AActor? OwnerActor)
	{
		__ReceiveExecutionStart_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveExecutionFinishAI(AAIController? OwnerController, APawn? ControlledPawn, EBTNodeResult NodeResult)
	{
		__ReceiveExecutionFinishAI_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero, NodeResult);
	}

	public virtual void ReceiveExecutionFinish(AActor? OwnerActor, EBTNodeResult NodeResult)
	{
		__ReceiveExecutionFinish_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero, NodeResult);
	}

	public virtual bool PerformConditionCheckAI(AAIController? OwnerController, APawn? ControlledPawn)
	{
		return __PerformConditionCheckAI_Internal(NativePtr, OwnerController?.NativePtr ?? IntPtr.Zero, ControlledPawn?.NativePtr ?? IntPtr.Zero);
	}

	public virtual bool PerformConditionCheck(AActor? OwnerActor)
	{
		return __PerformConditionCheck_Internal(NativePtr, OwnerActor?.NativePtr ?? IntPtr.Zero);
	}

	public bool IsDecoratorObserverActive()
	{
		return __IsDecoratorObserverActive_Internal(NativePtr);
	}

	public bool IsDecoratorExecutionActive()
	{
		return __IsDecoratorExecutionActive_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveTickAI_Internal(nint @this, nint OwnerController, nint ControlledPawn, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveTick_Internal(nint @this, nint OwnerActor, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveObserverDeactivatedAI_Internal(nint @this, nint OwnerController, nint ControlledPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveObserverDeactivated_Internal(nint @this, nint OwnerActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveObserverActivatedAI_Internal(nint @this, nint OwnerController, nint ControlledPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveObserverActivated_Internal(nint @this, nint OwnerActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveExecutionStartAI_Internal(nint @this, nint OwnerController, nint ControlledPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveExecutionStart_Internal(nint @this, nint OwnerActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveExecutionFinishAI_Internal(nint @this, nint OwnerController, nint ControlledPawn, TEnumAsByte<EBTNodeResult> NodeResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveExecutionFinish_Internal(nint @this, nint OwnerActor, TEnumAsByte<EBTNodeResult> NodeResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PerformConditionCheckAI_Internal(nint @this, nint OwnerController, nint ControlledPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PerformConditionCheck_Internal(nint @this, nint OwnerActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsDecoratorObserverActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsDecoratorExecutionActive_Internal(nint @this);

	static UBTDecorator_BlueprintBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.BTDecorator_BlueprintBase");
	}

	protected UBTDecorator_BlueprintBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UBTDecorator_BlueprintBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
