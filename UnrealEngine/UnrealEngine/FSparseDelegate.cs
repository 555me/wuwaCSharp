#define SHARPHEREAL_ASSERT_ENABLED
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Utils;

namespace UnrealEngine;

public abstract class FSparseDelegate : UnrealScriptDelegate
{
	public abstract FName DelegateName { get; }

	public override bool AllowMoveAssign => false;

	public override bool AllowCopyAssign => false;

	[MethodImpl(MethodImplOptions.InternalCall)]
	protected unsafe static extern void BroadcastInternal(nint DelegateOwnerNativePtr, FName DelegateName, void* Parameters);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public extern bool IsBound();

	[MethodImpl(MethodImplOptions.InternalCall)]
	protected extern void AddInternal(nint DelegateOwnerNativePtr, FName DelegateName, nint Handle, int Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	protected extern void RemoveInternal(nint DelegateOwnerNativePtr, FName DelegateName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	protected extern void ClearInternal(nint DelegateOwnerNativePtr, FName DelegateName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	protected extern nint GetMulticastDelegate(nint DelegateOwnerNativePtr, FName DelegateName);

	protected void Add(in FName DelegateName, Delegate Delegate, int Callback)
	{
		if ((object)Delegate == null)
		{
			throw new NullReferenceException("Callback is null or possibly fail to convert to acceptable type");
		}
		nint nativePtr = GetOwner().NativePtr;
		nint multicastDelegate = GetMulticastDelegate(nativePtr, DelegateName);
		if (multicastDelegate == 0 || !FMulticastScriptDelegate.ExistDelegate(multicastDelegate, Delegate))
		{
			GCHandle value = GCHandle.Alloc(Delegate);
			AddInternal(nativePtr, DelegateName, GCHandle.ToIntPtr(value), Callback);
		}
	}

	protected void Remove(in FName DelegateName, Delegate Delegate)
	{
		nint nativePtr = GetOwner().NativePtr;
		nint multicastDelegate = GetMulticastDelegate(nativePtr, DelegateName);
		if (multicastDelegate != 0)
		{
			FMulticastScriptDelegate.RemoveDelegate(multicastDelegate, Delegate);
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public void Clear()
	{
		ClearInternal(GetOwner().NativePtr, DelegateName);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public void ClearScript()
	{
		RemoveInternal(GetOwner().NativePtr, DelegateName);
	}

	protected override nint AllocNativePtr()
	{
		throw new UnreachableException();
	}

	protected override void DeallocNativePtr()
	{
		throw new UnreachableException();
	}

	protected UObject GetOwner()
	{
		return (UObject)MemoryOwner;
	}

	protected FSparseDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
		SharpherealAssert.Assert(MemoryOwner is UObject);
	}

	public sealed override void CopyTo(nint DestPtr, UScriptStructStackOnlyPtr NativeUStructPtr = default(UScriptStructStackOnlyPtr))
	{
		throw new UnreachableException();
	}
}
