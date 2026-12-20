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
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsStreamingAllowed_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.WorldPartitionStreamingPortal";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_StreamingSourceComponent;

	internal static int __PropertyOffset_Target;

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

	public void SetTarget(TSoftObjectPtr<AActor> InTarget)
	{
		__SetTarget_Internal(NativePtr, (InTarget ?? new TSoftObjectPtr<AActor>()).NativePtr);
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

	public TSoftObjectPtr<AActor> GetTarget()
	{
		return new TSoftObjectPtr<AActor>(__GetTarget_Internal(NativePtr), bWithMoveAssign: true);
	}

	public UWorldPartitionStreamingSourceComponent? GetStreamingSourceComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UWorldPartitionStreamingSourceComponent>(__GetStreamingSourceComponent_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTargetStreamingSourceComponent_Internal(nint @this, nint InComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTarget_Internal(nint @this, nint InTarget);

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
	private static extern nint __GetTarget_Internal(nint @this);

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
