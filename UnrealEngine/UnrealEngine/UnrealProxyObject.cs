#define SHARPHEREAL_ASSERT_ENABLED
using System;
using System.Diagnostics;
using UnrealEngine.Utils;

namespace UnrealEngine;

public abstract class UnrealProxyObject : UnrealObject, IDisposable
{
	protected enum ENoInit
	{
		NoInit
	}

	internal UnrealObject? _MemoryOwner;

	public UnrealObject? MemoryOwner => _MemoryOwner;

	public bool IsNativePtrAllocated => _MemoryOwner == null;

	public abstract bool AllowMoveAssign { get; }

	public abstract bool AllowCopyAssign { get; }

	protected abstract nint AllocNativePtr();

	protected abstract void DeallocNativePtr();

	public virtual void MoveAssign(nint FromNativePtr)
	{
		throw new UnreachableException();
	}

	public virtual void CopyAssign(nint FromNativePtr)
	{
		throw new UnreachableException();
	}

	public abstract void CopyTo(nint DestPtr, UScriptStructStackOnlyPtr NativeUStructPtr = default(UScriptStructStackOnlyPtr));

	protected UnrealProxyObject()
	{
		_NativePtr = AllocNativePtr();
	}

	protected UnrealProxyObject(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr)
	{
		SharpherealAssert.Assert(NativePtr != IntPtr.Zero);
		SharpherealAssert.Assert((MemoryOwner == null || MemoryOwner is UnrealUObject || MemoryOwner is UnrealProxyObject { IsNativePtrAllocated: not false }) ? true : false);
		_MemoryOwner = MemoryOwner;
	}

	protected UnrealProxyObject(nint OtherNativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: this()
	{
		SharpherealAssert.Assert(OtherNativePtr != IntPtr.Zero);
		if (bWithMoveAssign && AllowMoveAssign)
		{
			MoveAssign(OtherNativePtr);
			return;
		}
		if (bWithCopyAssignIfCannotMove && AllowCopyAssign)
		{
			CopyAssign(OtherNativePtr);
			return;
		}
		throw new UnreachableException("At least one of move construction and copy construction needs to be implemented");
	}

	protected UnrealProxyObject(ENoInit Ctor)
	{
	}

	public void Dispose()
	{
		OnScriptObjectDestruct();
		GC.SuppressFinalize(this);
	}

	~UnrealProxyObject()
	{
		OnScriptObjectDestruct();
	}

	protected virtual void OnScriptObjectDestruct()
	{
		if (_NativePtr != IntPtr.Zero && IsNativePtrAllocated)
		{
			try
			{
				DeallocNativePtr();
			}
			catch (Exception ex)
			{
				UnrealLogger.ErrorNoTrace($"Fail to dispose {GetType()} {ex.Message}");
			}
			_NativePtr = IntPtr.Zero;
		}
	}

	public override bool IsValid()
	{
		if (_MemoryOwner != null)
		{
			if (_NativePtr != 0)
			{
				return _MemoryOwner.IsValid();
			}
			return false;
		}
		return _NativePtr != 0;
	}
}
