using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.WorldPartitionStreamingPortal")]
[UnrealStructLayout(1136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1136)]
public class AWorldPartitionStreamingPortal : ATriggerSphere, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SetTarget_FunctionParams
	{
		[FieldOffset(0)]
		public byte InTarget;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsStreamingAllowed_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetTarget_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.WorldPartitionStreamingPortal";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_StreamingSourceComponent;

	internal static int __PropertyOffset_Target;

	private static nint __SetTarget_NativeFunctionPtr;

	private static nint __GetTarget_NativeFunctionPtr;

	public unsafe UWorldPartitionStreamingSourceComponent? StreamingSourceComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UWorldPartitionStreamingSourceComponent>((void**)(NativePtr + __PropertyOffset_StreamingSourceComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StreamingSourceComponent), value);
		}
	}

	public TSoftObjectPtr<AActor> Target
	{
		get
		{
			return new TSoftObjectPtr<AActor>(NativePtr + __PropertyOffset_Target, this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_Target, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AWorldPartitionStreamingPortal()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AWorldPartitionStreamingPortal(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetTargetStreamingSourceComponent(UWorldPartitionStreamingSourceComponent? InComponent)
	{
		__SetTargetStreamingSourceComponent_Internal(NativePtr, InComponent?.NativePtr ?? IntPtr.Zero);
	}

	[SkipLocalsInit]
	public unsafe void SetTarget(TSoftObjectPtr<AActor> InTarget)
	{
		__SetTarget_FunctionParams* ptr = (__SetTarget_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTarget_NativeFunctionPtr, ptr);
		if (InTarget != null)
		{
			FSoftObjectPtr.NativeCopy((nint)(&ptr->InTarget), InTarget.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetTarget_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetTarget_NativeFunctionPtr, ptr);
	}

	public virtual void OnStateChanged()
	{
		__OnStateChanged_Internal(NativePtr);
	}

	protected virtual void OnStateChanged_Implementation()
	{
		__OnStateChanged_Implementation_Internal(NativePtr);
	}

	public virtual bool IsStreamingAllowed()
	{
		return __IsStreamingAllowed_Internal(NativePtr);
	}

	protected virtual bool IsStreamingAllowed_Implementation()
	{
		return __IsStreamingAllowed_Implementation_Internal(NativePtr);
	}

	public UWorldPartitionStreamingSourceComponent? GetTargetStreamingSourceComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UWorldPartitionStreamingSourceComponent>(__GetTargetStreamingSourceComponent_Internal(NativePtr));
	}

	[SkipLocalsInit]
	public unsafe TSoftObjectPtr<AActor> GetTarget()
	{
		__GetTarget_FunctionParams* ptr = (__GetTarget_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTarget_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetTarget_NativeFunctionPtr, ptr);
		TSoftObjectPtr<AActor> result = new TSoftObjectPtr<AActor>((nint)(&ptr->__Result));
		UnrealReflectionUtils.DestroyStruct(__GetTarget_NativeFunctionPtr, ptr);
		return result;
	}

	public UWorldPartitionStreamingSourceComponent? GetStreamingSourceComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UWorldPartitionStreamingSourceComponent>(__GetStreamingSourceComponent_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTargetStreamingSourceComponent_Internal(nint @this, nint InComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnStateChanged_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnStateChanged_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStreamingAllowed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStreamingAllowed_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTargetStreamingSourceComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetStreamingSourceComponent_Internal(nint @this);

	static AWorldPartitionStreamingPortal()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.WorldPartitionStreamingPortal");
	}

	protected AWorldPartitionStreamingPortal(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
