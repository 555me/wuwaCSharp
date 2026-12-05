using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnrealEngine;

public abstract class FMulticastScriptDelegate : UnrealScriptDelegate
{
	public override bool AllowMoveAssign => true;

	public override bool AllowCopyAssign => true;

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint AllocMulticastScriptDelegate();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void DeallocMulticastScriptDelegate(nint NativePtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NativeCopy(nint Dest, nint Src);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NativeMove(nint Dest, nint Src);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public extern bool IsBound();

	[MethodImpl(MethodImplOptions.InternalCall)]
	protected extern void AddInternal(nint Handle, int Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	protected extern void RemoveInternal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	protected extern void ClearInternal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	protected unsafe extern void BroadcastInternal(void* Parameters);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern bool IterExistDelegate(nint MulticastDelegatePtr, ref int Iter, out nint Handle, out int IndexToRemove);

	[MethodImpl(MethodImplOptions.InternalCall)]
	internal static extern void RemoveAtIndexInternal(nint MulticastDelegatePtr, int Index);

	protected void Add(Delegate Delegate, int Callback)
	{
		if ((object)Delegate == null)
		{
			throw new NullReferenceException("Callback is null or possibly fail to convert to acceptable type");
		}
		if (!ExistDelegate(NativePtr, Delegate))
		{
			GCHandle value = GCHandle.Alloc(Delegate);
			AddInternal(GCHandle.ToIntPtr(value), Callback);
		}
	}

	protected void Remove(Delegate Delegate)
	{
		RemoveDelegate(NativePtr, Delegate);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public void Clear()
	{
		ClearInternal();
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public void ClearScript()
	{
		RemoveInternal();
	}

	internal static bool ExistDelegate(nint DelegatePtr, Delegate Delegate)
	{
		int Iter = 0;
		nint Handle;
		int IndexToRemove;
		while (IterExistDelegate(DelegatePtr, ref Iter, out Handle, out IndexToRemove))
		{
			Delegate obj = GCHandle.FromIntPtr(Handle).Target as Delegate;
			if (Delegate.Equals(obj))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool RemoveDelegate(nint DelegatePtr, Delegate Delegate)
	{
		int Iter = 0;
		nint Handle;
		int IndexToRemove;
		while (IterExistDelegate(DelegatePtr, ref Iter, out Handle, out IndexToRemove))
		{
			if ((object)System.Delegate.Remove(GCHandle.FromIntPtr(Handle).Target as Delegate, Delegate) == null)
			{
				RemoveAtIndexInternal(DelegatePtr, IndexToRemove);
				return true;
			}
		}
		return false;
	}

	protected override nint AllocNativePtr()
	{
		return AllocMulticastScriptDelegate();
	}

	protected override void DeallocNativePtr()
	{
		DeallocMulticastScriptDelegate(_NativePtr);
	}

	public override void MoveAssign(nint FromNativePtr)
	{
		NativeMove(_NativePtr, FromNativePtr);
	}

	public override void CopyAssign(nint FromNativePtr)
	{
		NativeCopy(_NativePtr, FromNativePtr);
	}

	protected FMulticastScriptDelegate()
	{
	}

	protected FMulticastScriptDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	protected FMulticastScriptDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void CopyTo(nint DestPtr, UScriptStructStackOnlyPtr NativeUStructPtr = default(UScriptStructStackOnlyPtr))
	{
		NativeCopy(DestPtr, _NativePtr);
	}
}
