using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace UnrealEngine;

public abstract class FScriptDelegate : UnrealScriptDelegate
{
	internal struct FScriptDelegateLayout
	{
		public FWeakObjectPtr Object;

		public FName FunctionName;

		private nint __SharedPtr;

		private nint __SharedCountPtr;
	}

	public override bool AllowMoveAssign => false;

	public override bool AllowCopyAssign => true;

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint AllocScriptDelegate();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void DeallocScriptDelegate(nint NativePtr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NativeCopy(nint Dest, nint Src);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public extern bool IsBound();

	[MethodImpl(MethodImplOptions.InternalCall)]
	protected extern void BindInternal(nint Handle, int Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	protected extern void UnbindInternal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	protected unsafe extern bool ExecuteInternal(void* Parameters);

	[MethodImpl(MethodImplOptions.InternalCall)]
	protected extern bool FindExistDelegate(out nint Handle);

	protected void Bind(Delegate Delegate, int Callback)
	{
		if ((object)Delegate == null)
		{
			throw new NullReferenceException("Delegate is null or possibly fail to convert to acceptable type");
		}
		GCHandle value = GCHandle.Alloc(Delegate, GCHandleType.Normal);
		BindInternal(GCHandle.ToIntPtr(value), Callback);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public void Unbind()
	{
		UnbindInternal();
	}

	protected override nint AllocNativePtr()
	{
		return AllocScriptDelegate();
	}

	protected override void DeallocNativePtr()
	{
		DeallocScriptDelegate(_NativePtr);
	}

	public override void CopyAssign(nint FromNativePtr)
	{
		NativeCopy(_NativePtr, FromNativePtr);
	}

	protected FScriptDelegate()
	{
	}

	protected FScriptDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	protected FScriptDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void CopyTo(nint DestPtr, UScriptStructStackOnlyPtr NativeUStructPtr = default(UScriptStructStackOnlyPtr))
	{
		NativeCopy(DestPtr, _NativePtr);
	}
}
