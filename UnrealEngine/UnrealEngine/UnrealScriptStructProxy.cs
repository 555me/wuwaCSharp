using System;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public abstract class UnrealScriptStructProxy : UnrealProxyObject, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public sealed override bool AllowMoveAssign => false;

	public sealed override bool AllowCopyAssign => true;

	protected UnrealScriptStructProxy()
	{
	}

	protected UnrealScriptStructProxy(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
		GetUStructPtr();
	}

	protected UnrealScriptStructProxy(nint NativePtr, bool bWithMoveConstruct, bool bWithCopyConstructIfCannotMove)
		: base(NativePtr, bWithMoveConstruct, bWithCopyConstructIfCannotMove)
	{
	}

	protected abstract nint GetUStructPtr();

	protected sealed override nint AllocNativePtr()
	{
		return UnrealReflectionUtils.AllocNativeStruct(GetUStructPtr());
	}

	protected sealed override void DeallocNativePtr()
	{
		UnrealReflectionUtils.DestroyAndDeallocNativeStruct(GetUStructPtr(), _NativePtr);
	}

	public sealed override void CopyAssign(nint FromNativePtr)
	{
		UnrealReflectionUtils.CopyNativeStruct(GetUStructPtr(), _NativePtr, FromNativePtr);
	}

	public sealed override void CopyTo(nint DestPtr)
	{
		UnrealReflectionUtils.CopyNativeStruct(GetUStructPtr(), DestPtr, _NativePtr);
	}

	public static bool operator ==(UnrealScriptStructProxy? Self, UnrealScriptStructProxy? Other)
	{
		if ((object)Self == Other)
		{
			return true;
		}
		if ((object)Self == null || (object)Other == null)
		{
			return false;
		}
		if (Self._NativePtr == Other._NativePtr)
		{
			return true;
		}
		if (Self._NativePtr == IntPtr.Zero || Other._NativePtr == IntPtr.Zero)
		{
			return false;
		}
		return UnrealReflectionUtils.CompareNativeStruct(Self.GetUStructPtr(), Self._NativePtr, Other._NativePtr);
	}

	public static bool operator !=(UnrealScriptStructProxy? Self, UnrealScriptStructProxy? Other)
	{
		return !(Self == Other);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		throw new NotImplementedException();
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		throw new NotImplementedException();
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		throw new NotImplementedException();
	}
}
